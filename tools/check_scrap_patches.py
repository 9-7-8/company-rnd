"""python -I tools/check_scrap_patches.py [items.json]
Checks src/CompanyRnD/Resources/scrap_patches.json: every tag must be one the mod uses, and the same item can't have
different tags in two places. With items.json ({mod: {"items": {name: {"scrap": true}}}}, read from the scrap mods),
it also lists scrap without a patch and patches for items those mods don't have."""
import json, os, re, sys
sys.stdout.reconfigure(encoding="utf-8")
R = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
norm = lambda s: "".join(c for c in s.lower() if c.isalnum())
src = lambda f: open(os.path.join(R, "src", "CompanyRnD", f), encoding="utf-8").read()
catalog = src(os.path.join("Data", "Catalog.cs"))
tags = {t for m in re.findall(r"Tags = new\[\] \{([^}]*)\}", catalog) for t in re.findall(r'"([a-z]+)"', m)}
tags |= set(re.findall(r'(?m)^            V\("[^"]+", "[^"]+", "([a-z]+)"', catalog))
patches = json.loads(src(os.path.join("Resources", "scrap_patches.json")))
seen, bad = {}, 0
for mod, items in patches.items():
    for name, t in items.items():
        unknown = [x for x in t.split() if x not in tags]
        if unknown or not t.split(): print("BAD TAG", mod, name, unknown or "(none)"); bad += 1
        if seen.setdefault(norm(name), set(t.split())) != set(t.split()): print("DIFFERENT TAGS TWICE", name); bad += 1
print(f"{len(tags)} tags: {' '.join(sorted(tags))}\n{len(patches)} mods, {len(seen)} different items")
if len(sys.argv) > 1:
    data = json.load(open(sys.argv[1], encoding="utf-8"))
    soft = re.compile(r"fumo|suku|nesoberi|plush", re.I)
    scrap = {n for m in data.values() for n, i in m["items"].items() if i["scrap"]}
    print("scrap without a patch:", sorted(n for n in scrap if norm(n) not in seen and not soft.search(n)))
    print("plush rule covers:", sum(1 for n in scrap if norm(n) not in seen and soft.search(n)), "of", len(scrap))
    every = {norm(n) for m in data.values() for n in m["items"]}
    print("patches for items not in those mods:", sorted(k for k in seen if k not in every))
sys.exit(1 if bad else 0)
