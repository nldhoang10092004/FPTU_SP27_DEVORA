"""Parse and lint draw.io (.drawio / .xml) files for /doc-review.

Stdlib only. Handles both plain and compressed <diagram> payloads
(base64 -> raw deflate -> URL-encoded XML).

Lint is deterministic and deliberately conservative: it flags things a
script can be sure about (structure, notation, IDs). Semantic judgement
(naming quality, correct use of extend, BPMN meaning) is left to the model
using references/*.md.
"""
from __future__ import annotations

import base64
import html
import re
import urllib.parse
import xml.etree.ElementTree as ET
import zlib
from dataclasses import dataclass, field

UC_ID_RE = re.compile(r"\bUC[-_ ]?\d{1,4}\b", re.I)
EXT_MARK_RE = re.compile(r"\((?:ext|extension|mở rộng)\)", re.I)

# Common English verbs that start use case names. Unknown first word -> "check".
UC_VERBS = set("""
accept activate add agree analyse award analyze appeal apply approve archive ask assign attach authenticate
ban bid block book browse buy calculate cancel change chat check checkout choose close
comment compare complete configure confirm contact create deactivate decide decline delete
deliver deposit disable download draft edit enable escalate expire export filter flag follow fund
generate get give grant handle hide import index invite issue join leave like list lock log login
logout lower manage mark moderate monitor notify open order pay pause perform place post preview
process propose publish purchase rate receive reconcile record redeem refund register reject release
remove reopen reply report request reset resolve respond restore resubmit retry return revoke
review run save scan schedule search select sell send set share sign start stop submit
subscribe suspend switch sync tag take top track transfer unban unblock unlock unpublish
unsubscribe update upload use validate verify view vote withdraw write
""".split())


def clean_label(value: str | None) -> str:
    if not value:
        return ""
    v = value.replace("<<", "«").replace(">>", "»")  # <<include>> is a stereotype, not a tag
    v = re.sub(r"(?i)<br\s*/?>|</div>|</p>", " / ", v)
    v = re.sub(r"<[^>]+>", "", v)
    v = html.unescape(v).replace("<<", "«").replace(">>", "»")
    v = re.sub(r"\s+", " ", v).strip(" /")
    v = re.sub(r"(\s/\s)+", " / ", v)
    return v.strip()


def parse_style(style: str | None) -> dict[str, str]:
    out: dict[str, str] = {}
    for part in (style or "").split(";"):
        if not part:
            continue
        if "=" in part:
            k, v = part.split("=", 1)
            out[k.strip()] = v.strip()
        else:
            out[part.strip()] = "1"  # bare token, e.g. "ellipse", "text", "swimlane"
    return out


def _decode_diagram(diagram: ET.Element) -> ET.Element | None:
    model = diagram.find("mxGraphModel")
    if model is not None:
        return model
    payload = (diagram.text or "").strip()
    if not payload:
        return None
    try:
        raw = base64.b64decode(payload)
        try:
            xml = zlib.decompress(raw, -15).decode("utf-8")
        except zlib.error:
            xml = raw.decode("utf-8")
        xml = urllib.parse.unquote(xml)
        return ET.fromstring(xml)
    except Exception:
        return None


@dataclass
class Cell:
    id: str
    value: str
    style: dict
    raw_style: str
    vertex: bool
    edge: bool
    parent: str | None
    source: str | None
    target: str | None
    x: float = 0
    y: float = 0
    w: float = 0
    h: float = 0
    kind: str = "other"  # actor|usecase|boundary|title|text|lane|pool|bpmn_task|bpmn_event|gateway|...
    labels: list[str] = field(default_factory=list)  # edge child labels

    @property
    def text(self) -> str:
        return clean_label(self.value)

    def contains(self, o: "Cell") -> bool:
        cx, cy = o.x + o.w / 2, o.y + o.h / 2
        return self.x <= cx <= self.x + self.w and self.y <= cy <= self.y + self.h


@dataclass
class Page:
    name: str
    cells: dict[str, Cell]
    dtype: str = "unknown"
    findings: list[dict] = field(default_factory=list)

    def add(self, severity: str, rule: str, msg: str, cell: str | None = None):
        self.findings.append({"severity": severity, "rule": rule, "msg": msg,
                              "page": self.name, "cell": cell})


def load(path: str) -> list[Page]:
    tree = ET.parse(path).getroot()
    diagrams = tree.findall("diagram") if tree.tag == "mxfile" else []
    pages: list[Page] = []
    if not diagrams and tree.tag == "mxGraphModel":
        diagrams_models = [("Page-1", tree)]
    else:
        diagrams_models = [(d.get("name") or d.get("id") or f"Page-{i+1}", _decode_diagram(d))
                           for i, d in enumerate(diagrams)]
    for name, model in diagrams_models:
        page = Page(name=name, cells={})
        if model is None:
            page.add("error", "DRAWIO-PARSE", "Không giải mã được nội dung trang (nén/hỏng).")
            pages.append(page)
            continue
        for el in model.iter():
            if el.tag not in ("mxCell", "object", "UserObject"):
                continue
            mx = el if el.tag == "mxCell" else el.find("mxCell")
            if mx is None:
                continue
            cid = el.get("id") or mx.get("id")
            value = el.get("label") if el.tag != "mxCell" else mx.get("value")
            geo = mx.find("mxGeometry")
            c = Cell(id=cid, value=value or "", style=parse_style(mx.get("style")),
                     raw_style=mx.get("style") or "", vertex=mx.get("vertex") == "1",
                     edge=mx.get("edge") == "1", parent=mx.get("parent"),
                     source=mx.get("source"), target=mx.get("target"))
            if geo is not None and not c.edge:
                c.x = float(geo.get("x") or 0); c.y = float(geo.get("y") or 0)
                c.w = float(geo.get("width") or 0); c.h = float(geo.get("height") or 0)
            page.cells[cid] = c
        _absolutize(page)
        _classify(page)
        pages.append(page)
    return pages


def _absolutize(page: Page):
    """Child geometry is relative to parent vertex; convert to absolute."""
    def abs_xy(c: Cell, depth=0):
        p = page.cells.get(c.parent or "")
        if p is None or not p.vertex or depth > 20:
            return c.x, c.y
        px, py = abs_xy(p, depth + 1)
        return c.x + px, c.y + py
    coords = {cid: abs_xy(c) for cid, c in page.cells.items() if c.vertex}
    for cid, (x, y) in coords.items():
        page.cells[cid].x, page.cells[cid].y = x, y


def _classify(page: Page):
    cells = page.cells
    # edge labels stored as child vertices of an edge
    for c in list(cells.values()):
        p = cells.get(c.parent or "")
        if c.vertex and p is not None and p.edge:
            c.kind = "edge_label"
            if c.text:
                p.labels.append(c.text)
    n = {"actor": 0, "usecase": 0, "bpmn": 0, "lifeline": 0, "decision": 0,
         "initial": 0, "table": 0, "class": 0, "state": 0, "er_edge": 0}
    for c in cells.values():
        if not c.vertex or c.kind == "edge_label":
            continue
        s, rs = c.style, c.raw_style
        shape = s.get("shape", "")
        if "umlActor" in shape or "umlActor" in s:
            c.kind = "actor"; n["actor"] += 1
        elif "mxgraph.bpmn" in shape or "mxgraph.bpmn" in rs:
            sym = s.get("symbol", "") + s.get("gwType", "")
            if "gateway" in shape or "Gw" in sym or "rhombus" in s.get("perimeter", ""):
                c.kind = "gateway"
            elif "event" in shape or "outline" in s:
                c.kind = "bpmn_event"
            else:
                c.kind = "bpmn_task"
            n["bpmn"] += 1
        elif "swimlane" in s and (s.get("horizontal") == "0" or "childLayout" not in s):
            c.kind = "lane"  # BPMN pool/lane or activity partition (UML class uses horizontal=1 + stackLayout)
        elif "shape" in s and "pool" in shape:
            c.kind = "pool"
        elif "umlLifeline" in shape:
            c.kind = "lifeline"; n["lifeline"] += 1
        elif "umlFrame" in shape:
            c.kind = "fragment"
        elif "rhombus" in s or "rhombus" in shape:
            c.kind = "decision"; n["decision"] += 1
        elif ("ellipse" in s or shape == "ellipse") and c.w <= 45 and c.h <= 45 and not c.text:
            c.kind = "node"; n["initial"] += 1  # activity initial/final or BPMN event drawn as circle
        elif "ellipse" in s or shape == "ellipse":
            c.kind = "usecase"; n["usecase"] += 1
        elif shape == "table" or s.get("childLayout") == "tableLayout":
            c.kind = "table"; n["table"] += 1
        elif "swimlane" in s and s.get("childLayout") == "stackLayout":
            c.kind = "class"; n["class"] += 1
        elif "umlState" in shape or ("rounded" in s and s.get("arcSize") and False):
            c.kind = "state"; n["state"] += 1
        elif "text" in s:
            c.kind = "text"
        else:
            c.kind = "box"
    for c in cells.values():
        if c.edge and ("ER" in c.style.get("endArrow", "") or "ER" in c.style.get("startArrow", "")):
            n["er_edge"] += 1
    # decide diagram type
    if n["bpmn"] >= 2:
        page.dtype = "bpmn"
    elif n["actor"] and n["usecase"]:
        page.dtype = "usecase"
    elif n["actor"] and not n["usecase"] and not n["lifeline"]:
        page.dtype = "actor-hierarchy"
    elif n["lifeline"]:
        page.dtype = "sequence"
    elif n["table"] or n["er_edge"]:
        page.dtype = "erd"
    elif n["class"]:
        page.dtype = "class"
    elif n["decision"] or n["initial"]:
        page.dtype = "activity/flow"
    else:
        page.dtype = "other (screen flow / context / architecture?)"
    # boundary = box containing >=1 use case
    if page.dtype == "usecase":
        ucs = [c for c in cells.values() if c.kind == "usecase"]
        for c in cells.values():
            if c.kind in ("box", "lane") and c.w > 100 and any(c.contains(u) for u in ucs):
                c.kind = "boundary"
    # title = text at top or text starting with diagram code
    for c in cells.values():
        if c.kind == "text" and c.text and c.y < 60:
            c.kind = "title"


def edge_kind(page: Page, e: Cell) -> str:
    lab = " ".join([e.text] + e.labels).lower()
    s = e.style
    if "include" in lab:
        return "include"
    if "extend" in lab:
        return "extend"
    if s.get("endArrow") == "block" and s.get("endFill") == "0":
        return "generalization"
    if s.get("startArrow") == "block" and s.get("startFill") == "0":
        return "generalization(reversed)"
    if s.get("dashed") == "1":
        return "dashed"
    return "association"


def uc_id(text: str) -> str | None:
    m = UC_ID_RE.search(text)
    return "UC-%03d" % int(re.sub(r"\D", "", m.group(0))) if m else None


def uc_name(text: str) -> str:
    t = UC_ID_RE.sub("", text)
    t = EXT_MARK_RE.sub("", t)
    return t.strip(" /:-·").strip()


# ---------------------------------------------------------------- lint

def lint_usecase(page: Page):
    cells = page.cells
    actors = {k: c for k, c in cells.items() if c.kind == "actor"}
    ucs = {k: c for k, c in cells.items() if c.kind == "usecase"}
    bounds = [c for c in cells.values() if c.kind == "boundary"]
    edges = [c for c in cells.values() if c.edge]
    deg = {k: 0 for k in list(actors) + list(ucs)}
    if not bounds:
        page.add("major", "UC-BOUNDARY", "Không có system boundary (hình chữ nhật bao use case, ghi tên hệ thống).")
    for a in actors.values():
        if any(b.contains(a) for b in bounds):
            page.add("blocker", "UC-ACTOR-INSIDE", f"Actor '{a.text}' nằm TRONG system boundary — actor phải ở ngoài.", a.id)
    for u in ucs.values():
        if bounds and not any(b.contains(u) for b in bounds):
            page.add("major", "UC-OUTSIDE", f"Use case '{u.text}' nằm ngoài system boundary.", u.id)
        if not u.text:
            page.add("major", "UC-NONAME", "Use case không có tên.", u.id)
            continue
        if not uc_id(u.text):
            page.add("minor", "UC-NOID", f"Use case '{u.text}' không có mã UC-xxx (khó trace sang R3/R4/R5).", u.id)
        name = uc_name(u.text)
        first = re.sub(r"^(auto|re|un|pre)-", "", (name.split() or [""])[0].lower().strip(",."))
        if first and first not in UC_VERBS:
            page.add("check", "UC-VERB", f"Tên '{name}' có thể không bắt đầu bằng động từ (chuẩn: Verb + Object).", u.id)
        if re.search(r"\b(and|or|&|/)\b", name, re.I) and not re.search(r"sign[- ]?in|log ?in", name, re.I):
            page.add("check", "UC-TWO-GOALS", f"Tên '{name}' chứa and/or — có thể gộp 2 mục tiêu vào 1 UC.", u.id)
        if re.search(r"\b(button|click|screen|page|popup|tab|form|api|database|db)\b", name, re.I):
            page.add("major", "UC-UI-TRIGGER", f"Tên '{name}' mô tả UI/kỹ thuật thay vì mục tiêu nghiệp vụ.", u.id)
    for e in edges:
        s, t = cells.get(e.source or ""), cells.get(e.target or "")
        if s is None or t is None:
            continue  # reported by lint_generic (EDGE-DANGLING)
        k = edge_kind(page, e)
        for x in (s, t):
            if x.id in deg:
                deg[x.id] += 1
        pair = {s.kind, t.kind}
        if pair == {"actor"}:
            if not k.startswith("generalization"):
                page.add("blocker", "UC-ACTOR-ACTOR", f"Actor '{s.text}' nối trực tiếp actor '{t.text}' — actor không tương tác với nhau trong UC diagram (chỉ được generalization).", e.id)
            elif k == "generalization(reversed)":
                page.add("major", "UC-GEN-DIR", "Mũi tên generalization bị ngược (tam giác rỗng phải chỉ vào actor cha).", e.id)
        elif pair == {"actor", "usecase"}:
            if k in ("include", "extend"):
                page.add("blocker", "UC-STEREO-ACTOR", f"«{k}» nối actor với use case — include/extend chỉ dùng giữa 2 use case.", e.id)
            elif k.startswith("generalization"):
                page.add("blocker", "UC-GEN-MIXED", "Generalization giữa actor và use case là sai.", e.id)
            elif e.style.get("endArrow", "classic") not in ("none", "") or e.style.get("startArrow", "none") not in ("none", ""):
                page.add("minor", "UC-ASSOC-ARROW", f"Association actor–UC '{s.text}'–'{t.text}' có mũi tên; khuyến nghị đường thẳng không mũi tên (Ambler), trừ khi nhóm quy ước rõ.", e.id)
        elif pair == {"usecase"}:
            if k == "association":
                page.add("major", "UC-UC-ASSOC", f"Nối UC '{s.text}' ↔ '{t.text}' bằng association thường — giữa 2 UC chỉ dùng «include», «extend» hoặc generalization.", e.id)
            elif k == "dashed":
                page.add("major", "UC-UC-NOLABEL", "Đường nét đứt giữa 2 UC không ghi «include»/«extend».", e.id)
            elif k in ("include", "extend"):
                if e.style.get("dashed") != "1":
                    page.add("minor", "UC-DEP-SOLID", f"«{k}» phải là nét đứt (dependency).", e.id)
                if e.style.get("endArrow") in ("none",) and e.style.get("startArrow", "none") == "none":
                    page.add("major", "UC-DEP-NOARROW", f"«{k}» thiếu mũi tên hướng.", e.id)
                if e.style.get("startArrow", "none") not in ("none", "") and e.style.get("endArrow") == "none":
                    page.add("check", "UC-DEP-DIR", f"«{k}» vẽ mũi tên ở đầu source — kiểm tra hướng: include: base→included; extend: extending→base.", e.id)
    ext = [u for u in ucs.values() if EXT_MARK_RE.search(u.text) or u.style.get("dashed") == "1"]
    notes = " ".join(c.text for c in cells.values() if c.kind in ("text", "title", "box") and c.text).lower()
    if ext and not re.search(r"scope|extension|legend|ngoài phạm vi|future", notes):
        page.add("major", "UC-EXT-LEGEND",
                 f"{len(ext)} UC đánh dấu (ext)/nét đứt nhưng trang không có legend giải thích "
                 "(vd. 'dashed / (ext) = future extension, out of registered scope'). Kiểm docx có ghi chú không.",
                 ext[0].id)
    for k, d in deg.items():
        if d == 0:
            c = cells[k]
            page.add("major", "UC-ORPHAN", f"{c.kind} '{c.text}' không nối với gì.", k)


def lint_bpmn(page: Page):
    cells = page.cells
    elems = {k: c for k, c in cells.items() if c.kind in ("bpmn_task", "bpmn_event", "gateway", "node", "decision")}
    ins = {k: 0 for k in elems}; outs = {k: 0 for k in elems}; out_edges = {k: [] for k in elems}
    for e in (c for c in cells.values() if c.edge):
        if e.source in outs:
            outs[e.source] += 1; out_edges[e.source].append(e)
        if e.target in ins:
            ins[e.target] += 1
    events = [c for c in elems.values() if c.kind in ("bpmn_event", "node")]
    if not events:
        page.add("major", "BPMN-NO-EVENT", "Không thấy start/end event.")
    else:
        if not any(ins[c.id] == 0 for c in events):
            page.add("major", "BPMN-NO-START", "Không có start event (event không có luồng vào).")
        if not any(outs[c.id] == 0 and ins[c.id] > 0 for c in events):
            page.add("major", "BPMN-NO-END", "Không có end event (event có luồng vào, không có luồng ra).")
    lanes = [c for c in cells.values() if c.kind in ("lane", "pool")]
    if not lanes:
        page.add("major", "BPMN-NO-LANE", "Không có pool/lane — BPMN nghiệp vụ cần lane cho từng actor/hệ thống (LongNX).")
    for k, c in elems.items():
        name = c.text or c.kind
        if c.kind == "bpmn_task":
            if ins[k] == 0:
                page.add("major", "BPMN-MIRACLE", f"Task '{name}' không có luồng vào.", k)
            if outs[k] == 0:
                page.add("major", "BPMN-BLACKHOLE", f"Task '{name}' không có luồng ra.", k)
            if not c.text:
                page.add("major", "BPMN-NONAME", "Task không có tên.", k)
        if c.kind in ("gateway", "decision") and outs[k] >= 2:
            unl = [e for e in out_edges[k] if not (e.text or e.labels)]
            if unl and ins[k] <= 1:
                page.add("major", "BPMN-GW-GUARD", f"Gateway '{name}' rẽ nhánh nhưng {len(unl)} nhánh ra không ghi điều kiện.", k)
        if lanes and c.kind != "node" and not any(l.contains(c) for l in lanes):
            page.add("minor", "BPMN-OUT-LANE", f"'{name}' không nằm trong lane nào.", k)


def lint_activity(page: Page):
    cells = page.cells
    nodes = [c for c in cells.values() if c.kind == "node"]
    if not nodes:
        page.add("check", "ACT-NO-INITIAL", "Không thấy initial/final node (chấm tròn) — nếu là activity diagram thì cần có.")
    outs: dict[str, list] = {}
    for e in (c for c in cells.values() if c.edge):
        outs.setdefault(e.source or "", []).append(e)
    for c in cells.values():
        if c.kind == "decision" and len(outs.get(c.id, [])) >= 2:
            if any(not (e.text or e.labels) for e in outs[c.id]):
                page.add("major", "ACT-GUARD", f"Decision '{c.text or c.id}' có nhánh ra không ghi guard [điều kiện].", c.id)


def lint_actor_hierarchy(page: Page):
    cells = page.cells
    for e in (c for c in cells.values() if c.edge):
        s, t = cells.get(e.source or ""), cells.get(e.target or "")
        if not (s and t and s.kind == t.kind == "actor"):
            continue
        k = edge_kind(page, e)
        if k == "generalization(reversed)":
            page.add("major", "UC-GEN-DIR", f"Generalization '{s.text}'–'{t.text}' vẽ ngược: tam giác rỗng phải ở phía actor cha.", e.id)
        elif k != "generalization":
            page.add("blocker", "UC-ACTOR-ACTOR", f"Actor '{s.text}' nối '{t.text}' không phải generalization.", e.id)


def lint_generic(page: Page):
    cells = page.cells
    for e in (c for c in cells.values() if c.edge):
        if not e.source or not e.target or e.source not in cells or e.target not in cells:
            page.add("blocker", "EDGE-DANGLING",
                     "Đường nối không gắn vào phần tử ở một đầu (lỏng) — kéo lại cho dính.", e.id)
    titles = [c for c in cells.values() if c.kind == "title"]
    if not titles:
        page.add("minor", "DIAGRAM-TITLE", "Trang không có tiêu đề/mã sơ đồ (nên có để caption trong docx khớp).")


def lint(pages: list[Page]):
    for p in pages:
        lint_generic(p)
        if p.dtype == "usecase":
            lint_usecase(p)
        elif p.dtype == "bpmn":
            lint_bpmn(p)
        elif p.dtype == "activity/flow":
            lint_activity(p)
        elif p.dtype == "actor-hierarchy":
            lint_actor_hierarchy(p)
    # cross-page: same UC id with different names
    seen: dict[str, tuple[str, str]] = {}
    for p in pages:
        for c in p.cells.values():
            if c.kind != "usecase":
                continue
            i = uc_id(c.text)
            if not i:
                continue
            nm = uc_name(c.text).lower()
            if i in seen and seen[i][0] != nm:
                p.add("blocker", "UC-ID-CONFLICT", f"{i} tên '{uc_name(c.text)}' khác với trang '{seen[i][1]}' ('{seen[i][0]}').", c.id)
            seen.setdefault(i, (nm, p.name))


def uc_index(pages: list[Page]) -> dict:
    """UC id -> {name, pages, actors, includes, extends, ext}"""
    idx: dict[str, dict] = {}
    for p in pages:
        if p.dtype != "usecase":
            continue
        cells = p.cells
        for c in cells.values():
            if c.kind != "usecase":
                continue
            key = uc_id(c.text) or f"(no-id) {uc_name(c.text)}"
            ent = idx.setdefault(key, {"name": uc_name(c.text), "pages": [], "actors": set(),
                                       "include": set(), "extend": set(), "ext": False})
            ent["pages"].append(p.name)
            if EXT_MARK_RE.search(c.text) or c.style.get("dashed") == "1":
                ent["ext"] = True
        for e in (c for c in cells.values() if c.edge):
            s, t = cells.get(e.source or ""), cells.get(e.target or "")
            if not s or not t:
                continue
            k = edge_kind(p, e)
            if {s.kind, t.kind} == {"actor", "usecase"}:
                a, u = (s, t) if s.kind == "actor" else (t, s)
                key = uc_id(u.text) or f"(no-id) {uc_name(u.text)}"
                idx[key]["actors"].add(a.text.replace("«system» / ", "«system» "))
            elif s.kind == t.kind == "usecase" and k in ("include", "extend"):
                key = uc_id(s.text) or f"(no-id) {uc_name(s.text)}"
                idx[key][k].add(uc_id(t.text) or uc_name(t.text))
    return idx
