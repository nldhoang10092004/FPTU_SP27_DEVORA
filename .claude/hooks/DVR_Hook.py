#!/usr/bin/env python3
"""DVR_Hook.py — PreToolUse guard for the DEVORA (DVR) project, Claude Code only.

Blocks only the broad / destructive forms of common commands:
  1. Push all / force push / delete remote branches:
     git push --all | --mirror | --force | -f | --force-with-lease | --delete | -d | :branch
  2. Remove all: recursive delete of ".", "*", "..", "~", "/", a drive root or $HOME
     (rm -r, Remove-Item -Recurse, rmdir /s, del /s) and `git clean` with -x or -d.
  3. Commit all: git add -A | --all | . | * | :/ and git commit -a | --all.
     Agents must stage files explicitly by path.
  4. Env / secret files: staging or committing .env*, *.pem, *.key, credentials... (.env.example allowed).

Everything else is allowed (normal push of a branch, gh pr create, merge, gh api...).
Wired in .claude/settings.json as a PreToolUse hook. Exit code 2 = block; the reason on
stderr is shown to the agent. Fail closed: unreadable input or a hook bug blocks the call.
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

PUSH_ALL_FLAGS = {"--all", "--mirror", "--force", "-f", "--delete", "-d", "--prune"}
PUSH_FLAG_PREFIXES = ("--force-with-lease", "--force-if-includes")
ADD_ALL_ARGS = {"-A", "--all", ".", "*", ":/", "./", "./*", "-u", "--update"}
RM_ALL_TARGETS = {".", "./", "*", "./*", "..", "../", "../*", "~", "~/", "~/*", "/", "/*",
                  "$home", "${home}", "%userprofile%", "$env:userprofile", "\\", ".\\", ".\\*"}


def block(reason: str) -> None:
    print(f"[DVR_Hook] BLOCKED: {reason}\n"
          "Use a narrower command (explicit branch / explicit file paths), or ask the user "
          "to run it themselves.", file=sys.stderr)
    sys.exit(2)


# ---------------------------------------------------------------- helpers

def is_secret(path: str) -> bool:
    name = os.path.basename(path.strip().strip("\"'").rstrip("/\\")).lower()
    if not name:
        return False
    if any(fnmatch.fnmatch(name, p) for p in SECRET_ALLOW):
        return False
    return any(fnmatch.fnmatch(name, p) for p in SECRET_PATTERNS)


def is_rm_all_target(t: str) -> bool:
    x = t.strip().strip("\"'").lower()
    return x in RM_ALL_TARGETS or bool(re.fullmatch(r"[a-z]:[\\/]?\*?", x))  # C:, C:\, C:/*


def split_segments(command: str):
    return [s.strip() for s in re.split(r"\|\||&&|[;\n|&]", command) if s.strip()]


def tokens_of(segment: str):
    try:
        return shlex.split(segment, posix=True)
    except ValueError:  # unbalanced quotes, e.g. a piece of bash -c "a && b"
        return [t.strip("\"'") for t in segment.split() if t.strip("\"'")]


def exe_name(token: str) -> str:
    name = os.path.basename(token.replace("\\", "/")).lower()
    return name[:-4] if name.endswith(".exe") else name


def git_subcommand(toks):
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


def staged_paths(cwd):
    try:
        out = subprocess.run(["git", "diff", "--cached", "--name-only"], cwd=cwd,
                             capture_output=True, text=True, timeout=8)
        return [l for l in out.stdout.splitlines() if l.strip()] if out.returncode == 0 else []
    except Exception:
        return []


# ---------------------------------------------------------------- checks

def check_git(toks, cwd):
    sub, args = git_subcommand(toks)
    if sub == "push":
        bad = [a for a in args if a in PUSH_ALL_FLAGS or a.startswith(PUSH_FLAG_PREFIXES)]
        bad += [a for a in args if a.startswith(":") or a.startswith("+")]  # delete / force refspec
        if bad:
            block(f"git push with {' '.join(bad)} (push all / force / delete). Push one branch normally.")
    elif sub == "add":
        if any(a in ADD_ALL_ARGS for a in args):
            block("git add of everything (-A / . / *). Stage files explicitly by path.")
        secrets = [a for a in args if not a.startswith("-") and is_secret(a)]
        if secrets:
            block(f"staging secret/env file(s): {', '.join(secrets)}")
    elif sub == "commit":
        if any(a == "--all" or re.fullmatch(r"-[a-zA-Z]*a[a-zA-Z]*", a) for a in args):
            block("git commit -a / --all. Stage files explicitly, then commit.")
        secrets = [p for p in staged_paths(cwd) if is_secret(p)]
        if secrets:
            block(f"committing secret/env file(s): {', '.join(secrets)}")
    elif sub == "clean":
        flags = "".join(a[1:] for a in args if a.startswith("-") and not a.startswith("--"))
        if "x" in flags.lower() or "d" in flags or "-x" in args:
            block("git clean -d/-x (deletes untracked/ignored files, e.g. .env).")


def check_rm(exe, toks):
    args = toks[1:]
    low = [a.lower() for a in args]
    recursive = False
    if exe == "rm":
        recursive = any(a in ("-r", "-R", "--recursive") or re.fullmatch(r"-[a-zA-Z]*[rR][a-zA-Z]*", a) for a in args)
    elif exe in ("remove-item", "ri", "del", "erase", "rmdir", "rd"):
        recursive = any(a.startswith("-r") for a in low) or "/s" in low  # -Recurse / -r / /s
    if recursive:
        targets = [a for a in args if not a.startswith("-") and a.lower() not in ("/s", "/q")]
        bad = [t for t in targets if is_rm_all_target(t)]
        if bad:
            block(f"recursive delete of {', '.join(bad)} (remove all).")


def check_shell(command, cwd):
    for seg in split_segments(command):
        toks = tokens_of(seg)
        while toks and (re.match(r"^\w+=", toks[0]) or toks[0].lower() in ("sudo", "call", "&", "env", "command")):
            toks = toks[1:]
        if not toks:
            continue
        exe = exe_name(toks[0])
        if exe == "git":
            check_git(toks, cwd)
        elif exe in ("rm", "remove-item", "ri", "del", "erase", "rmdir", "rd"):
            check_rm(exe, toks)
        elif exe in ("bash", "sh", "zsh", "cmd", "powershell", "pwsh"):
            for i, t in enumerate(toks[1:], start=1):
                if t.lower() in ("-c", "/c", "/k", "-command", "-cmd") and i + 1 < len(toks):
                    check_shell(" ".join(toks[i + 1:]), cwd)
                    break


# ---------------------------------------------------------------- main

def main():
    try:
        data = json.load(sys.stdin)
    except Exception as e:  # fail closed
        block(f"hook could not read its input ({e}).")
    tin = data.get("tool_input", {}) or {}
    cwd = data.get("cwd") or os.getcwd()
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
