"""Extract and lint a .docx report (FPTU SEP490 template) for /doc-review.

Needs python-docx (pip install python-docx).
Output: ordered blocks (headings, paragraphs, tables, images with captions),
embedded images saved to disk so the model can open them, and findings.
"""
from __future__ import annotations

import os
import re

import docx
from docx.oxml.ns import qn
from docx.table import Table
from docx.text.paragraph import Paragraph

NS = {
    "a": "http://schemas.openxmlformats.org/drawingml/2006/main",
    "r": "http://schemas.openxmlformats.org/officeDocument/2006/relationships",
    "v": "urn:schemas-microsoft-com:vml",
}

# Text left over from the official template / its Cafeteria sample.
PLACEHOLDER_PATTERNS = [
    (r"Hanoi,\s*August\s*2019", "Ngày/địa điểm trang bìa vẫn là của template (Hanoi, August 2019)."),
    (r"<<(?!\s*(?:include|extend|actor|system|timer|use ?case|interface|entity|boundary|control|stereotype)\s*>>)[^>]{2,80}>>", "Placeholder <<...>> của template chưa thay."),
    (r"^\s*\[(Provide|This part|Gives|A use case|An actor|List all|Fill|This section|Requirements for|The system|The content|A function)", "Đoạn hướng dẫn [...] của template chưa xoá."),
    (r"Cafeteria|Process Impact|Patron|Menu Manager|meal", "Nội dung mẫu Cafeteria Ordering System của template còn sót."),
    (r"Delivery time windows|payroll deduction", "Business rule mẫu của template còn sót."),
    (r"Role-Name\d|Screen Name\d|Feature Name|Function Name\d", "Tên mẫu trong bảng template chưa thay."),
]

ID_PATTERNS = {
    "UC": r"\bUC[-_ ]?\d{1,4}\b",
    "BR": r"\bBR[-_ ]?\d{1,4}\b",
    "FR": r"\bFR[-_ ]?\d{1,4}(?:\.\d+)?\b",
    "NFR": r"\bNFR[-_ ]?\d{1,4}\b",
    "MSG": r"\bMSG[-_ ]?\d{1,4}\b",
    "SCR": r"\bSC[R]?[-_ ]?\d{1,4}\b",
    "TC": r"\bTC[-_][A-Z]{2,5}[-_]\d{1,4}\b",
}

CAPTION_RE = re.compile(r"^\s*(Figure|Fig\.|Hình|Table|Bảng)\s*\d", re.I)

# R3 template structure. stage "review1" = Student Guide week-3 milestone (I, II.1, II.2, II.3.1).
# (code, heading pattern, pattern one of its ancestor headings must match, stage)
R3_SECTIONS = [
    ("I", r"record of changes", None, "review1"),
    ("II.1", r"product overview", None, "review1"),
    ("II.2", r"user requirements", None, "review1"),
    ("II.2.1", r"^actors?\b", r"user requirements", "review1"),
    ("II.2.2", r"use cases?$", r"user requirements", "review1"),
    ("II.2.2.1", r"diagram", r"use cases?$", "review1"),
    ("II.2.2.2", r"descriptions?|specifications?", r"use cases?$", "review1"),
    ("II.3", r"^functional requirements", None, "review1"),
    ("II.3.1", r"system functional overview", None, "review1"),
    ("II.3.1.1", r"screens? flow", None, "review1"),
    ("II.3.1.2", r"screen descriptions?", None, "review1"),
    ("II.3.1.3", r"screen authori[sz]ation", None, "review1"),
    ("II.3.1.4", r"non-?screen functions?", None, "review1"),
    ("II.3.1.5", r"entity relationship|\berd\b", None, "review1"),
    ("II.4", r"non-?functional requirements", None, "final"),
    ("II.4.1", r"external interfaces?", None, "final"),
    ("II.4.2", r"quality attributes?", None, "final"),
    ("II.5", r"requirement appendix", None, "final"),
    ("II.5.1", r"business rules?", None, "final"),
    ("II.5.2", r"common requirements?", None, "final"),
    ("II.5.3", r"application messages?", None, "final"),
]


def _iter_blocks(doc):
    for child in doc.element.body.iterchildren():
        tag = child.tag.split("}")[1]
        if tag == "p":
            yield Paragraph(child, doc)
        elif tag == "tbl":
            yield Table(child, doc)


def _heading_level(p: Paragraph) -> int | None:
    name = (p.style.name if p.style is not None else "") or ""
    m = re.match(r"(?i)heading\s*(\d)", name)
    if m:
        return int(m.group(1))
    if name.lower() == "title":
        return 0
    ol = p._p.xpath("./w:pPr/w:outlineLvl/@w:val")
    if ol:
        return int(ol[0]) + 1
    return None


def _images_in(p: Paragraph, doc) -> list[tuple[str, bytes]]:
    out = []
    rids = p._p.xpath(".//*[local-name()='blip']/@*[local-name()='embed']") + \
        p._p.xpath(".//*[local-name()='imagedata']/@*[local-name()='id']")
    for rid in dict.fromkeys(rids):  # AlternateContent may reference one picture twice
        part = doc.part.related_parts.get(rid)
        if part is not None:
            out.append((os.path.basename(part.partname), part.blob))
    return out


def _table_rows(t: Table) -> list[list[str]]:
    rows = []
    for r in t.rows:
        cells, prev = [], None
        for c in r.cells:
            if c._tc is prev:
                continue
            prev = c._tc
            cells.append(re.sub(r"\s+", " ", c.text).strip())
        rows.append(cells)
    return rows


def extract(path: str, img_dir: str) -> dict:
    d = docx.Document(path)
    os.makedirs(img_dir, exist_ok=True)
    blocks: list[dict] = []
    heading_path: list[str] = []
    img_n = 0
    def save(name, blob, **extra):
        nonlocal img_n
        img_n += 1
        ext = os.path.splitext(name)[1] or ".bin"
        fn = os.path.join(img_dir, f"img-{img_n:03d}{ext}")
        with open(fn, "wb") as f:
            f.write(blob)
        blk = {"type": "image", "file": fn, "ext": ext.lower(),
               "section": " > ".join(heading_path), "caption": None}
        blk.update(extra)
        blocks.append(blk)

    for b in _iter_blocks(d):
        if isinstance(b, Paragraph):
            text = b.text.strip()
            lvl = _heading_level(b)
            for name, blob in _images_in(b, d):
                save(name, blob)
            if not text:
                continue
            if lvl is not None and lvl >= 1:
                heading_path = heading_path[: lvl - 1] + [text]
                blocks.append({"type": "heading", "level": lvl, "text": text, "path": list(heading_path)})
            else:
                blocks.append({"type": "para", "text": text, "style": b.style.name if b.style else "",
                               "section": " > ".join(heading_path)})
        else:
            rows = _table_rows(b)
            has_text = any(c for r in rows for c in r)
            paras = [Paragraph(p_el, b._parent) for p_el in b._tbl.iter(qn("w:p"))]
            if has_text:
                blocks.append({"type": "table", "rows": rows, "section": " > ".join(heading_path),
                               "caption": None})
            for i, p in enumerate(paras):
                imgs = _images_in(p, d)
                if not imgs:
                    continue
                cap, pos = None, None
                if has_text:  # image inside a content table: caption must be in the table itself
                    if i + 1 < len(paras) and CAPTION_RE.match(paras[i + 1].text.strip()):
                        cap, pos = paras[i + 1].text.strip(), "below"
                    elif i > 0 and CAPTION_RE.match(paras[i - 1].text.strip()):
                        cap, pos = paras[i - 1].text.strip(), "above"
                for name, blob in imgs:
                    if has_text:
                        save(name, blob, in_table=True, caption=cap, caption_pos=pos)
                    else:  # 1x1 layout table holding a figure: treat like a normal figure
                        save(name, blob)
    _attach_captions(blocks)
    return {"path": path, "blocks": blocks}


def _attach_captions(blocks):
    """Figure caption expected BELOW image, table caption ABOVE table (CLAUDE.md §4.4)."""
    for i, b in enumerate(blocks):
        if b["type"] == "image" and not b.get("in_table"):
            nxt = blocks[i + 1] if i + 1 < len(blocks) else None
            if nxt and nxt["type"] == "para" and CAPTION_RE.match(nxt["text"]):
                b["caption"] = nxt["text"]; b["caption_pos"] = "below"
            else:
                if i > 0 and blocks[i - 1]["type"] == "para" and CAPTION_RE.match(blocks[i - 1]["text"]):
                    b["caption"] = blocks[i - 1]["text"]; b["caption_pos"] = "above"
        elif b["type"] == "table":
            if i > 0 and blocks[i - 1]["type"] == "para" and CAPTION_RE.match(blocks[i - 1]["text"]):
                b["caption"] = blocks[i - 1]["text"]; b["caption_pos"] = "above"
            elif i + 1 < len(blocks) and blocks[i + 1]["type"] == "para" and CAPTION_RE.match(blocks[i + 1]["text"]):
                b["caption"] = blocks[i + 1]["text"]; b["caption_pos"] = "below"


def all_text(doc: dict) -> str:
    parts = []
    for b in doc["blocks"]:
        if b["type"] in ("heading", "para"):
            parts.append(b["text"])
        elif b["type"] == "table":
            parts.extend(" | ".join(r) for r in b["rows"])
    return "\n".join(parts)


def ids(doc: dict) -> dict[str, list[str]]:
    txt = all_text(doc)
    out = {}
    for k, pat in ID_PATTERNS.items():
        found = sorted({re.sub(r"[_ ]", "-", m.upper()) for m in re.findall(pat, txt, re.I)},
                       key=lambda s: [int(x) if x.isdigit() else x for x in re.split(r"(\d+)", s)])
        if found:
            out[k] = found
    return out


def _norm_heading(t: str) -> str:
    t = re.sub(r"^[IVX]+\.\s*", "", t.strip())
    t = re.sub(r"^[\d.]+\s*", "", t)
    return t.strip().lower()


def lint(doc: dict, report: str = "r3", stage: str = "final") -> list[dict]:
    f: list[dict] = []
    add = lambda sev, rule, msg, loc=None: f.append({"severity": sev, "rule": rule, "msg": msg, "loc": loc})
    blocks = doc["blocks"]
    # placeholders
    for b in blocks:
        texts = [b["text"]] if b["type"] in ("para", "heading") else (
            [" | ".join(r) for r in b["rows"]] if b["type"] == "table" else [])
        for t in texts:
            for pat, msg in PLACEHOLDER_PATTERNS:
                if re.search(pat, t, re.I | re.M):
                    add("major", "TPL-LEFTOVER", f"{msg} → “{t[:90]}”", b.get("section"))
                    break
    # required sections
    if report == "r3":
        heads = [([_norm_heading(x) for x in b["path"]]) for b in blocks if b["type"] == "heading"]
        for code, pat, parent, need in R3_SECTIONS:
            if stage == "review1" and need != "review1":
                continue
            ok = any(re.search(pat, hp[-1]) and (parent is None or any(re.search(parent, x) for x in hp[:-1]))
                     for hp in heads)
            if not ok:
                add("blocker" if need == "review1" else "major", "R3-SECTION-MISSING",
                    f"Thiếu mục {code} (heading khớp “{pat}”) theo template R3.", None)
        # 3.2+ feature specs = siblings of "System Functional Overview" under "Functional Requirements"
        if stage == "final":
            feat = [hp for hp in heads if len(hp) >= 2 and re.match(r"^functional requirements", hp[-2])
                    and not re.search(r"system functional overview", hp[-1])]
            if not feat:
                add("major", "R3-NO-FEATURE-SPEC",
                    "Chưa có mục 3.2+ <Feature>/<Function> (trigger, description, screen layout, function details).", None)
    # empty sections: heading immediately followed by heading of same/higher level
    for i, b in enumerate(blocks):
        if b["type"] != "heading":
            continue
        nxt = blocks[i + 1] if i + 1 < len(blocks) else None
        if nxt is None or (nxt["type"] == "heading" and nxt["level"] <= b["level"]):
            add("major", "SECTION-EMPTY", f"Mục '{b['text']}' trống.", b["text"])
    # record of changes empty
    for i, b in enumerate(blocks):
        if b["type"] == "table" and b["rows"] and re.search(r"in charge", " ".join(b["rows"][0]), re.I):
            filled = [r for r in b["rows"][1:] if any(c for c in r)]
            if not filled:
                add("minor", "ROC-EMPTY", "Bảng Record of Changes chưa có dòng nào.", "I. Record of Changes")
            break
    # captions
    for b in blocks:
        if b["type"] == "image" and not b["section"]:
            continue  # cover page logo
        if b["type"] == "image":
            if not b.get("caption"):
                add("minor", "FIG-NO-CAPTION", f"Hình {os.path.basename(b['file'])} không có caption (Figure n: ...).", b["section"])
            elif b.get("caption_pos") == "above":
                add("minor", "FIG-CAPTION-POS", f"Caption hình nằm TRÊN hình — quy ước: caption hình ở DƯỚI. “{b['caption'][:60]}”", b["section"])
            if b["ext"] in (".emf", ".wmf"):
                add("check", "FIG-VECTOR", f"{os.path.basename(b['file'])} là EMF/WMF — model không mở được, cần xem tay hoặc xuất PNG.", b["section"])
        if b["type"] == "table" and len(b["rows"]) > 1:
            if b.get("caption_pos") == "below":
                add("minor", "TBL-CAPTION-POS", f"Caption bảng nằm DƯỚI bảng — quy ước: caption bảng ở TRÊN. “{b['caption'][:60]}”", b["section"])
    return f
