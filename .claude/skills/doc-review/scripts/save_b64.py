"""Decode a base64 payload (e.g. from the Google Drive connector's download_file_content,
saved to a file) into a binary file.

Usage: python -X utf8 save_b64.py <payload-file> <out-path>
The payload file may be raw base64, or JSON containing the base64 in some string field
(the longest base64-looking string is used).
"""
import base64
import json
import re
import sys


def find_b64(obj):
    best = ""
    if isinstance(obj, dict):
        for v in obj.values():
            c = find_b64(v)
            best = c if len(c) > len(best) else best
    elif isinstance(obj, list):
        for v in obj:
            c = find_b64(v)
            best = c if len(c) > len(best) else best
    elif isinstance(obj, str) and re.fullmatch(r"[A-Za-z0-9+/=_\-\s]{200,}", obj):
        best = obj
    return best


def main():
    src, dst = sys.argv[1], sys.argv[2]
    text = open(src, encoding="utf-8", errors="ignore").read().strip()
    try:
        payload = find_b64(json.loads(text))
    except json.JSONDecodeError:
        payload = text
    payload = re.sub(r"\s+", "", payload)
    data = base64.urlsafe_b64decode(payload + "=" * (-len(payload) % 4)) if ("-" in payload or "_" in payload) \
        else base64.b64decode(payload + "=" * (-len(payload) % 4))
    with open(dst, "wb") as f:
        f.write(data)
    kind = "docx/zip" if data[:2] == b"PK" else ("xml/drawio" if b"<mxfile" in data[:500] else "unknown")
    print(f"{dst} ({len(data)} bytes, looks like {kind})")


if __name__ == "__main__":
    main()
