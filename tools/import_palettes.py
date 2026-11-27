"""python tools/import_palettes.py <new_robot_colors.txt> <extra palettes json>

Reads the user's colour lists (a name line, then CSS custom properties; or a `.palette-name { ... }` block)
and turns each into a robot palette. If the colours are labelled --panels, --trim and --metal, those are used
as given. Otherwise: trim = the most vivid colour, panels = the next strongest colour,
metal = the most neutral colour when there are 3 or more (otherwise the original silver).
Appends to the JSON list that tools/robot_palettes.py reads. Which colour goes where is a heuristic;
edit the JSON by hand to change any of them.
"""
import colorsys, json, os, re, sys

src, out = sys.argv[1], sys.argv[2]
text = open(src, encoding="utf-8").read()

palettes, name, cols = [], None, []
def flush():
    global name, cols
    if name and len(cols) >= 2:
        palettes.append((name, cols))
    name, cols = None, []

for raw in text.splitlines():
    line = raw.strip()
    if not line or line.startswith("/*") or line == "}" or line == ":root {":
        continue
    m = re.match(r"^\.palette-([\w-]+)\s*\{", line) or re.match(r"^\.([\w-]+)-palette\s*\{", line) or re.match(r"^\.([\w-]+)\s*\{", line)
    if m:
        flush(); name = m.group(1); continue
    m = re.match(r"^--([\w-]+):\s*(#[0-9a-fA-F]{6})", line)
    if m:
        cols.append((m.group(1).lower(), m.group(2).lower())); continue
    if not line.startswith("--") and "{" not in line:
        flush(); name = line
flush()

def hsv(h):
    r, g, b = (int(h[i:i + 2], 16) / 255 for i in (1, 3, 5))
    return colorsys.rgb_to_hsv(r, g, b)

def vivid(h):
    _, s, v = hsv(h); return s * v

def slug(n):
    return re.sub(r"[^a-z0-9]+", "-", n.lower()).strip("-")

existing = json.load(open(out)) if os.path.exists(out) else []
have = {p["name"] for p in existing}
added = []
for n, labelled in palettes:
    labels = dict(labelled)
    if "panels" in labels and "trim" in labels:
        # the colours say where they go (--panels / --trim / --metal): use that, no guessing
        body, trim, metal = labels["panels"], labels["trim"], labels.get("metal")
        s = slug(n)
        if s in have:
            continue
        have.add(s)
        entry = {"name": s, "body": body, "accent": trim, "metal": metal, "metallic": 0.6 if metal else None}
        existing.append(entry); added.append(entry)
        continue
    c = list(dict.fromkeys(v for _, v in labelled))
    trim = max(c, key=vivid)
    rest = [x for x in c if x != trim]
    metal = None
    if len(c) >= 3:
        metal = min(rest, key=lambda x: hsv(x)[1])  # least saturated = most metal-like
        rest = [x for x in rest if x != metal]
    body = max(rest, key=vivid) if rest else trim
    s = slug(n)
    if s in have:
        continue
    have.add(s)
    entry = {"name": s, "body": body, "accent": trim, "metal": metal, "metallic": 0.6 if metal else None}
    existing.append(entry); added.append(entry)

json.dump(existing, open(out, "w"), indent=2)
for e in added:
    print(f"{e['name']:40s} panels {e['body']}  trim {e['accent']}  metal {e['metal'] or 'silver'}")
print(f"added {len(added)} palettes -> {out}")
