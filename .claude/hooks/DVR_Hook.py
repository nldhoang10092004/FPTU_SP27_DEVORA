#!/usr/bin/env python3
"""DVR_Hook.py — PreToolUse guard for the DEVORA (DVR) project, Claude Code only.

Blocks agents from:
  1. Any write action on GitHub (add / edit / delete): git push, gh create/edit/delete/close/
     comment/review/release/secret..., gh api with a non-GET method, curl to api.github.com
     with a write method, and GitHub MCP tools that are not read-only.
  2. Merging: git merge, git pull (unless --ff-only), gh pr merge.
  3. Staging or committing env / secret files (.env*, *.pem, *.key, credentials...).

Read-only actions stay allowed (git status/log/diff/fetch/clone, gh pr view/list, gh api GET...).

Wired in .claude/settings.json as a PreToolUse hook for Bash, PowerShell and GitHub MCP tools.
Exit code 2 = block (the reason on stderr is shown to the agent). Fail closed: if the hook
input cannot be parsed, the call is blocked.
"""
import fnmatch
import json
import os
import re
import shlex
import subprocess
import sys

# ---------------------------------------------------------------- config

SECRET_PATTERNS = [
    ".env", ".env.*", "*.env",
    "*.pem", "*.key", "*.pfx", "*.p12", "*.jks", "*.keystore",
    "id_rsa*", "id_ed25519*", "id_ecdsa*",
    "secrets.json", "*.secrets.json", "secret.*", "*.secret",
    "credentials*", "*credentials*.json", "service-account*.json",
    "appsettings.production.json", "appsettings.*.local.json",
    ".npmrc", ".pypirc", ".netrc",
]
SECRET_ALLOW = [".env.example", ".env.sample", ".env.template", "*.example", "*.sample"]

# gh CLI: (command, subcommand) pairs that only read. Anything else under `gh` is blocked.
GH_READ_ONLY = {
    "pr": {"view", "list", "diff", "checks", "status"},
    "issue": {"view", "list", "status"},
    "repo": {"view", "list", "clone"},
    "run": {"view", "list", "watch", "download"},
    "workflow": {"view", "list"},
    "release": {"view", "list", "download"},
    "auth": {"status"},
    "search": None,  # None = every subcommand is read-only
    "browse": None,
    "status": None,
    "help": None,
    "version": None,
}
GH_MCP_READ_VERBS = ("get", "list", "search", "read", "view", "fetch")

WRITE_HTTP_METHODS = {"POST", "PUT", "PATCH", "DELETE"}


def block(reason: str) -> None:
    print(f"[DVR_Hook] BLOCKED: {reason}\n"
          "Agents may not change GitHub, merge, or commit secrets in this project. "
          "Ask the user to do it themselves.", file=sys.stderr)
    sys.exit(2)


# ---------------------------------------------------------------- helpers

def is_secret(path: str) -> bool:
    name = os.path.basename(path.strip().strip("\"'").rstrip("/\\")).lower()
    if not name:
        return False
    if any(fnmatch.fnmatch(name, p) for p in SECRET_ALLOW):
        return False
    return any(fnmatch.fnmatch(name, p) for p in SECRET_PATTERNS)


def split_segments(command: str):
    """Split a shell line into simple commands on ; && || | and newlines."""
    return [s.strip() for s in re.split(r"\|\||&&|[;\n|&]", command) if s.strip()]


def tokens_of(segment: str):
    try:
        return shlex.split(segment, posix=True)
    except ValueError:  # unbalanced quotes, e.g. a segment cut out of bash -c "a && b"
        return [t.strip("\"'") for t in segment.split() if t.strip("\"'")]


def exe_name(token: str) -> str:
    name = os.path.basename(token.replace("\\", "/")).lower()
    return name[:-4] if name.endswith(".exe") else name


def git_subcommand(toks):
    """Return (subcommand, args) for a git token list, skipping global options."""
    i = 1
    while i < len(toks):
        t = toks[i]
        if t in ("-C", "-c", "--git-dir", "--work-tree", "--namespace"):
            i += 2
            continue
        if t.startswith("-"):
            i += 1
            continue
        return t.lower(), toks[i + 1:]
    return "", []


def git_lines(args, cwd):
    try:
        out = subprocess.run(["git", *args], cwd=cwd, capture_output=True, text=True, timeout=8)
        return [l for l in out.stdout.splitlines() if l.strip()] if out.returncode == 0 else []
    except Exception:
        return []


def changed_paths(cwd):
    # porcelain: "XY path" or "XY old -> new"
    paths = []
    for line in git_lines(["status", "--porcelain", "-uall"], cwd):
        p = line[3:]
        paths.append(p.split(" -> ")[-1])
    return paths


# ---------------------------------------------------------------- checks

def check_git(toks, cwd):
    sub, args = git_subcommand(toks)
    if sub == "push":
        block("git push (no writes to GitHub).")
    if sub == "merge":
        block("git merge (no merging).")
    if sub == "pull" and "--ff-only" not in args:
        block("git pull can merge; use `git fetch` or `git pull --ff-only`.")
    if sub == "add":
        explicit = [a for a in args if not a.startswith("-")]
        broad = any(a in ("-A", "--all", "-u", "--update") for a in args) or any(a in (".", "*", ":/") for a in explicit)
        bad = [a for a in explicit if is_secret(a)]
        if broad:
            bad += [p for p in changed_paths(cwd) if is_secret(p)]
        if bad:
            block(f"staging secret/env file(s): {', '.join(sorted(set(bad)))}")
    if sub == "commit":
        staged = git_lines(["diff", "--cached", "--name-only"], cwd)
        commit_all = any(a == "--all" or re.fullmatch(r"-[a-zA-Z]*a[a-zA-Z]*", a) for a in args)
        if commit_all:
            staged += changed_paths(cwd)
        bad = [p for p in staged if is_secret(p)]
        if bad:
            block(f"committing secret/env file(s): {', '.join(sorted(set(bad)))}")


def check_gh(toks):
    rest = [t for t in toks[1:] if not t.startswith("-")]
    if not rest:
        return
    group = rest[0].lower()
    if group == "api":
        explicit = None
        for i, t in enumerate(toks):
            if t in ("-X", "--method") and i + 1 < len(toks):
                explicit = toks[i + 1].upper()
            elif t.startswith("--method="):
                explicit = t.split("=", 1)[1].upper()
            elif t.startswith("-X") and len(t) > 2:
                explicit = t[2:].upper()
        has_fields = any(t in ("-f", "-F", "--field", "--raw-field", "--input")
                         or t.startswith(("--field=", "--raw-field=", "--input=")) for t in toks)
        method = explicit or ("POST" if has_fields else "GET")  # gh api defaults to POST when fields are given
        if method != "GET":
            block(f"gh api {method} call (writes to GitHub).")
        return
    allowed = GH_READ_ONLY.get(group, "missing")
    if allowed == "missing":
        block(f"gh {group} is not a read-only command.")
    if allowed is None:
        return
    sub = rest[1].lower() if len(rest) > 1 else ""
    if sub not in allowed:
        block(f"gh {group} {sub or '(no subcommand)'} changes GitHub or is not allowed.")


def check_http(segment, toks):
    if "github.com" not in segment.lower():
        return
    method = "GET"
    for i, t in enumerate(toks):
        if t in ("-X", "--request", "-Method") and i + 1 < len(toks):
            method = toks[i + 1].upper()
        elif t.upper().startswith("-X") and len(t) > 2:
            method = t[2:].upper()
        elif t.startswith("--request="):
            method = t.split("=", 1)[1].upper()
    if any(t in ("-d", "--data", "--data-raw", "--data-binary", "-F", "--form", "-Body", "-T", "--upload-file") for t in toks):
        method = "POST" if method == "GET" else method
    if method in WRITE_HTTP_METHODS:
        block(f"HTTP {method} to GitHub.")


def check_shell(command, cwd):
    for seg in split_segments(command):
        toks = tokens_of(seg)
        # skip leading env assignments / wrappers like `sudo`, `&`, `call`
        while toks and (re.match(r"^\w+=", toks[0]) or toks[0].lower() in ("sudo", "call", "&", "env", "command")):
            toks = toks[1:]
        if not toks:
            continue
        exe = exe_name(toks[0])
        if exe == "git":
            check_git(toks, cwd)
        elif exe == "gh":
            check_gh(toks)
        elif exe in ("curl", "wget", "invoke-restmethod", "invoke-webrequest", "irm", "iwr", "http", "httpie"):
            check_http(seg, toks)
        elif exe in ("bash", "sh", "zsh", "cmd", "powershell", "pwsh"):
            # nested shell, e.g. bash -c "git push" / powershell -Command "..."
            for i, t in enumerate(toks[1:], start=1):
                if t.lower() in ("-c", "/c", "/k", "-command", "-cmd") and i + 1 < len(toks):
                    check_shell(" ".join(toks[i + 1:]), cwd)
                    break


def check_mcp(tool_name):
    name = tool_name.lower()
    if "github" not in name:
        return
    action = name.split("__")[-1]
    if not action.startswith(GH_MCP_READ_VERBS):
        block(f"GitHub MCP tool `{tool_name}` is not read-only.")


# ---------------------------------------------------------------- main

def main():
    try:
        data = json.load(sys.stdin)
    except Exception as e:  # fail closed
        block(f"hook could not read its input ({e}).")
    tool = data.get("tool_name", "") or ""
    tin = data.get("tool_input", {}) or {}
    cwd = data.get("cwd") or os.getcwd()
    if tool.startswith("mcp__"):
        check_mcp(tool)
    command = tin.get("command")
    if isinstance(command, str) and command.strip():
        check_shell(command, cwd)
    sys.exit(0)


if __name__ == "__main__":
    try:
        main()
    except SystemExit:
        raise
    except Exception as e:  # fail closed on any bug
        block(f"hook error ({type(e).__name__}: {e}).")
