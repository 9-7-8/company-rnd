"""python -I tools/check_noai.py
Looks up every Sketchfab model named in this repo's credits and source notes with Sketchfab's public API (read-only), and
prints its licence, author and any AI-related tag or wording. Other sites have to be checked by hand, and are listed.
It can't see anything that's only on the model's page. Exits 1 if a model has AI limits or couldn't be checked."""
import json, os, re, subprocess, sys, time, urllib.request
sys.stdout.reconfigure(encoding="utf-8")
R = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
files = subprocess.run(["git", "ls-files", "--cached", "--others", "--exclude-standard", "*.md", "*source.txt"], cwd=R, capture_output=True, text=True, encoding="utf-8").stdout.split("\n")
found, other = {}, set()
for f in files:
    # MODEL-SHORTLIST.md lists models that aren't necessarily used
    if not f or f.startswith(("wiki", "docs/")) or os.path.basename(f) == "MODEL-SHORTLIST.md" or not os.path.exists(os.path.join(R, f)): continue
    s = open(os.path.join(R, f), encoding="utf-8").read()
    for m in re.finditer(r"https?://(?:www\.)?sketchfab\.com/3d-models/[\w%.-]*?([0-9a-f]{32})", s): found.setdefault(m.group(1), set()).add(f)
    for m in re.finditer(r"https?://(?:www\.)?(?:poly\.pizza|opengameart\.org|quaternius\.com|kenney\.nl|[\w-]+\.itch\.io)/[^\s)>\"',]*", s): other.add(m.group(0))
AI = re.compile(r"no[\s_-]?ai\b|\bai[\s_-]|artificial intelligence|machine learning|generative", re.I)
bad = 0
for uid, where in sorted(found.items()):
    try:
        req = urllib.request.Request("https://api.sketchfab.com/v3/models/" + uid, headers={"User-Agent": "Mozilla/5.0"})
        d = json.load(urllib.request.urlopen(req, timeout=30))
    except Exception as e:
        bad += 1; print("COULDN'T CHECK", uid, e, sorted(where)[:2]); continue
    tags = [t["slug"] for t in d.get("tags", [])]
    hits = [t for t in tags if "noai" in t.replace("-", "") or t in ("ai", "no-ai")]
    text = AI.findall(d.get("description") or "")
    if hits or text: bad += 1
    print(("AI LIMIT?  " if hits or text else "ok         ") + f"{d['name']} | {d['user']['username']} | {(d.get('license') or {}).get('label')} | {'tags ' + str(hits) if hits else ''}{' text ' + str(text) if text else ''} | {sorted(where)[0]}")
    time.sleep(0.4)
print(f"{len(found)} Sketchfab models, {bad} to look at. From other sites, not checked here: {len(other)}")
for o in sorted(other): print("  ", o)
sys.exit(1 if bad or not found else 0)
