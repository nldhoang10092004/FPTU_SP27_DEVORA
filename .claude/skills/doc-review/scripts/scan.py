"""/doc-review scanner: extract + lint .docx and .drawio files, cross-check IDs.

Usage:
  python -X utf8 scan.py --report r3 [--stage review1|final] --out <dir> <file-or-folder> [...]

Writes into <dir>:
  scan.md               summary, deterministic findings, UC index, cross-check
  <docx-name>.md        full text dump of each docx (headings, paragraphs, tables, image refs)
  <docx-name>_img/      embedded images (open them to review the diagrams)
Prints the path of scan.md and a one-line summary.
"""
from __future__ import annotations

import argparse
import os
import re
import sys
from collections import Counter

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import drawio_lib as dl  # noqa: E402

try:
    import docx_lib as xl  # noqa: E402
except ImportError as e:  # python-docx missing
    xl = None
    DOCX_ERR = str(e)

SEV_ORDER = ["blocker", "major", "minor", "check"]


def collect(paths: list[str]) -> tuple[list[str], list[str]]:
    docs, draws = [], []
    for p in paths:
        if os.path.isdir(p):
            for root, _, files in os.walk(p):
                for fn in files:
                    full = os.path.join(root, fn)
                    if fn.startswith("~$"):
                        continue
                    if fn.lower().endswith(".docx"):
                        docs.append(full)
                    elif fn.lower().endswith((".drawio", ".dio")) or (fn.lower().endswith(".xml") and _is_drawio(full)):
                        draws.append(full)
        elif p.lower().endswith(".docx"):
            docs.append(p)
        elif p.lower().endswith((".drawio", ".dio", ".xml")):
            draws.append(p)
        else:
            print(f"[skip] không hỗ trợ: {p}", file=sys.stderr)
    return docs, draws


def _is_drawio(path: str) -> bool:
    with open(path, "rb") as f:
        head = f.read(300)
    return b"<mxfile" in head or b"<mxGraphModel" in head


def slug(path: str) -> str:
    return re.sub(r"[^\w.-]+", "_", os.path.splitext(os.path.basename(path))[0])


def fmt_findings(items: list[dict], loc_key: str) -> list[str]:
    lines = []
    items = sorted(items, key=lambda x: SEV_ORDER.index(x["severity"]))
    for x in items:
        loc = x.get(loc_key) or ""
        if loc_key == "page":
            loc = f"{x['page']}" + (f" · cell `{x['cell']}`" if x.get("cell") else "")
        lines.append(f"- **{x['severity'].upper()}** `{x['rule']}` — {x['msg']}" + (f"  _(@ {loc})_" if loc else ""))
    return lines


def docx_dump(doc: dict) -> str:
    out = [f"# {os.path.basename(doc['path'])}\n"]
    for b in doc["blocks"]:
        if b["type"] == "heading":
            out.append("\n" + "#" * min(b["level"] + 1, 6) + " " + b["text"])
        elif b["type"] == "para":
            out.append(b["text"])
        elif b["type"] == "image":
            out.append(f"![{b.get('caption') or 'NO CAPTION'}]({b['file']})")
        elif b["type"] == "table":
            if b.get("caption"):
                out.append(f"_{b['caption']}_")
            rows = b["rows"]
            if not rows:
                continue
            width = max(len(r) for r in rows)
            for i, r in enumerate(rows):
                r = r + [""] * (width - len(r))
                out.append("| " + " | ".join(c.replace("|", "\\|") for c in r) + " |")
                if i == 0:
                    out.append("|" + "---|" * width)
            out.append("")
    return "\n".join(out)


def docx_uc_table(doc: dict) -> dict[str, str]:
    """Find the UC description table(s): header has ID + Use Case."""
    res = {}
    for b in doc["blocks"]:
        if b["type"] != "table" or not b["rows"]:
            continue
        hdr = [h.lower() for h in b["rows"][0]]
        if any("use case" in h for h in hdr) and any(h in ("id", "#", "uc id") for h in hdr):
            i_id = next(i for i, h in enumerate(hdr) if h in ("id", "#", "uc id"))
            i_nm = next(i for i, h in enumerate(hdr) if "use case" in h and "description" not in h)
            for r in b["rows"][1:]:
                if len(r) > max(i_id, i_nm) and r[i_id]:
                    k = dl.uc_id(r[i_id]) or dl.uc_id(r[i_nm]) or (
                        f"UC-{int(r[i_id]):03d}" if r[i_id].strip().isdigit() else r[i_id])
                    res[k] = dl.uc_name(r[i_nm])
    return res


def docx_uc_kv_tables(doc: dict) -> dict[str, str]:
    """Per-UC spec tables written as key/value rows: 'Use Case ID | UC-001', 'Use Case Name | ...'."""
    res = {}
    for b in doc["blocks"]:
        if b["type"] != "table":
            continue
        uid = name = None
        for r in b["rows"]:
            cells = [c for c in r if c]
            for j in range(len(cells) - 1):  # key may be followed by value in the same row (2 or 4 columns)
                k, v = cells[j].lower().strip(" :"), cells[j + 1]
                if re.fullmatch(r"(use ?case|uc) ?(id|code|no\.?)|id", k) and dl.uc_id(v):
                    uid = dl.uc_id(v)
                elif re.fullmatch(r"(use ?case|uc) ?(name|title)?|name", k) and not dl.uc_id(v):
                    name = dl.uc_name(v)
                elif re.fullmatch(r"(use ?case|uc)", k) and dl.uc_id(v):  # "Use case | UC-001 Register Account"
                    uid, name = dl.uc_id(v), dl.uc_name(v) or name
        if uid:
            res[uid] = name or ""
    return res


def docx_actor_table(doc: dict) -> list[str]:
    for b in doc["blocks"]:
        if b["type"] == "table" and b["rows"]:
            hdr = [h.lower() for h in b["rows"][0]]
            i = next((i for i, h in enumerate(hdr) if h.startswith("actor")), None)
            if i is not None and any("description" in h for h in hdr):
                return [r[i] for r in b["rows"][1:] if len(r) > i and r[i]]
    return []


def norm_actor(a: str) -> str:
    return re.sub(r"\s+", " ", re.sub(r"«[^»]*»|<<[^>]*>>|\(system\)|/", "", a, flags=re.I)).strip().lower()


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--report", default="r3")
    ap.add_argument("--stage", default="final", choices=["review1", "final"])
    ap.add_argument("--out", required=True)
    ap.add_argument("paths", nargs="+")
    a = ap.parse_args()
    os.makedirs(a.out, exist_ok=True)
    docs, draws = collect(a.paths)
    md: list[str] = [f"# /doc-review scan — {a.report.upper()} (stage: {a.stage})\n",
                     "Files: " + ", ".join(os.path.basename(x) for x in docs + draws) + "\n"]
    sev = Counter()

    # ---------------- drawio
    all_pages: list[dl.Page] = []
    for path in draws:
        pages = dl.load(path)
        dl.lint(pages)
        all_pages.extend(pages)
        md.append(f"\n## DRAWIO: {os.path.basename(path)}\n")
        md.append("| Page | Detected type | Actors | Use cases | Edges | Findings |")
        md.append("|---|---|---|---|---|---|")
        for p in pages:
            k = Counter(c.kind for c in p.cells.values())
            ne = sum(1 for c in p.cells.values() if c.edge)
            md.append(f"| {p.name} | {p.dtype} | {k['actor']} | {k['usecase']} | {ne} | {len(p.findings)} |")
        for p in pages:
            md.append(f"\n### Page: {p.name}  _(type: {p.dtype})_")
            acts = [c.text for c in p.cells.values() if c.kind == "actor"]
            if acts:
                md.append("Actors: " + "; ".join(acts))
            if p.dtype == "usecase":
                for e in (c for c in p.cells.values() if c.edge):
                    s, t = p.cells.get(e.source or ""), p.cells.get(e.target or "")
                    if s and t and s.kind == t.kind == "usecase":
                        md.append(f"- `{e.id}` {dl.edge_kind(p, e)}: {s.text}  →  {t.text}")
            elif p.dtype not in ("actor-hierarchy",):
                labels = [c.text for c in p.cells.values() if c.vertex and c.text and c.kind not in ("edge_label",)]
                md.append("Labels: " + " · ".join(labels[:80]) + (" …" if len(labels) > 80 else ""))
            for line in fmt_findings(p.findings, "page"):
                md.append(line)
            sev.update(x["severity"] for x in p.findings)

    idx = dl.uc_index(all_pages)
    if idx:
        md.append("\n## UC index (from drawio)\n")
        md.append("| UC | Name | Actors | include → | extend → | Pages | ext? |")
        md.append("|---|---|---|---|---|---|---|")
        for k in sorted(idx, key=lambda s: [int(x) if x.isdigit() else x for x in re.split(r"(\d+)", s)]):
            v = idx[k]
            md.append(f"| {k} | {v['name']} | {', '.join(sorted(v['actors']))} | {', '.join(sorted(v['include']))} | "
                      f"{', '.join(sorted(v['extend']))} | {', '.join(dict.fromkeys(v['pages']))} | {'ext' if v['ext'] else ''} |")

    # ---------------- docx
    docx_results = []
    if docs and xl is None:
        md.append(f"\n> ⚠ python-docx chưa cài ({DOCX_ERR}). Chạy: `pip install python-docx`.\n")
    for path in docs if xl else []:
        s = slug(path)
        d = xl.extract(path, os.path.join(a.out, f"{s}_img"))
        f = xl.lint(d, a.report, a.stage)
        dump = os.path.join(a.out, f"{s}.md")
        with open(dump, "w", encoding="utf-8") as fh:
            fh.write(docx_dump(d))
        docx_results.append(d)
        imgs = [b for b in d["blocks"] if b["type"] == "image"]
        md.append(f"\n## DOCX: {os.path.basename(path)}\n")
        md.append(f"Full text dump: `{dump}`  ·  headings: {sum(b['type']=='heading' for b in d['blocks'])}"
                  f"  ·  tables: {sum(b['type']=='table' for b in d['blocks'])}  ·  images: {len(imgs)}\n")
        md.append("### Outline")
        for b in d["blocks"]:
            if b["type"] == "heading":
                md.append("  " * (b["level"] - 1) + f"- {b['text']}")
        if imgs:
            md.append("\n### Images (open each diagram image to review it)")
            for b in imgs:
                md.append(f"- `{b['file']}` — section: {b['section'] or '-'} — caption: {b.get('caption') or 'NONE'}")
        ids = xl.ids(d)
        if ids:
            md.append("\n### IDs found")
            for k, v in ids.items():
                md.append(f"- {k} ({len(v)}): {', '.join(v[:60])}{' …' if len(v) > 60 else ''}")
        md.append("\n### Findings")
        md.extend(fmt_findings(f, "loc") or ["- (none)"])
        sev.update(x["severity"] for x in f)

    # ---------------- cross-check
    if idx and docx_results:
        md.append("\n## Cross-check drawio ↔ docx\n")
        doc_uc: dict[str, str] = {}
        doc_actors: list[str] = []
        for d in docx_results:
            for k, v in docx_uc_kv_tables(d).items():
                doc_uc.setdefault(k, v)
            doc_uc.update(docx_uc_table(d))
            doc_actors += docx_actor_table(d)
        dia_ids = {k for k in idx if k.startswith("UC")}
        if not doc_uc:
            md.append("- **MAJOR** `XC-NO-UC-TABLE` — Không tìm thấy bảng Use Case (cột ID + Use Case) trong docx.")
            sev["major"] += 1
        else:
            miss_doc = sorted(dia_ids - set(doc_uc))
            miss_dia = sorted(set(doc_uc) - dia_ids)
            if miss_doc:
                md.append(f"- **MAJOR** `XC-UC-NOT-IN-DOC` — UC có trong diagram nhưng thiếu trong bảng mô tả: {', '.join(miss_doc)}")
                sev["major"] += 1
            if miss_dia:
                md.append(f"- **MAJOR** `XC-UC-NOT-IN-DIAGRAM` — UC có trong bảng nhưng không có trên diagram: {', '.join(miss_dia)}")
                sev["major"] += 1
            for k in sorted(dia_ids & set(doc_uc)):
                if doc_uc[k] and idx[k]["name"].lower() != doc_uc[k].lower():
                    md.append(f"- **MINOR** `XC-UC-NAME` — {k}: diagram “{idx[k]['name']}” ≠ docx “{doc_uc[k]}”")
                    sev["minor"] += 1
        if doc_actors:
            dia_actors = {norm_actor(x) for v in idx.values() for x in v["actors"]} | {
                norm_actor(c.text) for p in all_pages for c in p.cells.values() if c.kind == "actor"}
            da = {norm_actor(x) for x in doc_actors}
            if da - dia_actors:
                md.append(f"- **MINOR** `XC-ACTOR` — Actor trong bảng 2.1 không có trên diagram: {', '.join(sorted(da - dia_actors))}")
                sev["minor"] += 1
            if dia_actors - da:
                md.append(f"- **MINOR** `XC-ACTOR` — Actor trên diagram không có trong bảng 2.1: {', '.join(sorted(dia_actors - da))}")
                sev["minor"] += 1

    md.insert(2, "Deterministic findings: " + ", ".join(f"{k}={sev[k]}" for k in SEV_ORDER) + "\n")
    out = os.path.join(a.out, "scan.md")
    with open(out, "w", encoding="utf-8") as fh:
        fh.write("\n".join(md) + "\n")
    print(out)
    print("findings:", dict(sev), "| docx:", len(docs), "| drawio:", len(draws), "| pages:", len(all_pages))


if __name__ == "__main__":
    sys.stdout.reconfigure(encoding="utf-8")
    main()
