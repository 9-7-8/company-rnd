"""python -I tools/find_models.py <out.md>
Searches Sketchfab's public API for free, downloadable, CC0 / CC-BY models for each model the mod still needs,
and writes a shortlist (low-poly first). Downloads still need the user's Sketchfab login."""
import json, sys, urllib.parse, urllib.request

WANTED = [
    ("broken-teleporter-core", "Broken teleporter core (scrap)", ["sci-fi core", "energy core", "power core", "reactor core"]),
    ("recall-beacon", "Recall beacon", ["beacon", "handheld beacon", "transmitter"]),
    ("stim-shot", "Stim shot", ["syringe", "auto injector", "stimpack"]),
    ("cracked-jetpack-thruster", "Cracked jetpack thruster (scrap)", ["thruster", "jet engine nozzle", "rocket thruster"]),
    ("lidar-device", "LIDAR device", ["handheld scanner", "scanner device", "geiger counter"]),
    ("breaching-hammer", "Breaching hammer", ["sledgehammer", "sledge hammer"]),
    ("arc-rifle", "Arc rifle", ["sci-fi rifle", "tesla gun", "plasma rifle"]),
    ("ray-gun", "Shrink ray / freeze ray", ["ray gun", "retro ray gun", "raygun"]),
    ("frag-grenade", "Frag grenade", ["grenade", "frag grenade"]),
    ("turret-smg", "Turret SMG", ["smg", "submachine gun"]),
    ("terrarium", "Specimen display: terrarium", ["terrarium", "glass tank", "aquarium"]),
    ("tank-tall", "Specimen display: tall tank", ["specimen tank", "containment tube", "stasis pod"]),
    ("cage-giant", "Specimen display: giant cage", ["cage", "animal cage", "metal cage"]),
    ("restraint-frame", "Specimen display: restraint frame", ["restraint", "containment frame", "operating table restraints"]),
]
UA = {"User-Agent": "lc-dev-setup"}

def search(q, lic):
    url = "https://api.sketchfab.com/v3/search?" + urllib.parse.urlencode(
        {"type": "models", "q": q, "downloadable": "true", "license": lic, "sort_by": "-likeCount", "count": 12})
    try:
        with urllib.request.urlopen(urllib.request.Request(url, headers=UA), timeout=30) as r:
            return json.load(r).get("results", [])
    except Exception as e:
        print("search failed", q, e); return []

out = ["# Model shortlist (Claude's search, " + "2026-11-27" + ")", "",
       "Free, downloadable, licence CC0 or CC Attribution, from Sketchfab's search, low-poly first. "
       "I checked licence and size only, not looks: open the links to judge. Download with your login and save as "
       "`assets-source\\<folder>\\model.zip` plus `source.txt` (see MODELS.md).", ""]
for folder, label, queries in WANTED:
    seen, rows = set(), []
    for q in queries:
        for lic in ("cc0", "by"):
            for m in search(q, lic):
                uid = m.get("uid")
                if not uid or uid in seen: continue
                seen.add(uid)
                tris = m.get("faceCount") or 0
                if tris == 0 or tris > 20000: continue
                rows.append((tris, m.get("name", "")[:50], (m.get("license") or {}).get("label", lic), f"https://sketchfab.com/models/{uid}"))
    rows.sort()
    out += [f"## {label} (`{folder}`)", ""]
    if not rows:
        out += ["Nothing suitable found.", ""]; continue
    out += ["| Triangles | Model | Licence | Link |", "|---|---|---|---|"]
    out += [f"| {t:,} | {n} | {l} | {u} |" for t, n, l, u in rows[:6]]
    out.append("")
open(sys.argv[1], "w", encoding="utf-8", newline="\n").write("\n".join(out))
print("wrote", sys.argv[1])
