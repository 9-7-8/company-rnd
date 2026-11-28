"""python -I tools/add_to_profile.py <profile name> <mods.txt> <download dir>
Adds mods (one "Namespace-Name" per line) to an existing profile at their LATEST versions, with any dependencies the
profile doesn't have yet (also latest), dependencies first. Reports deprecated dependencies."""
import json, os, re, subprocess, sys, time, urllib.request

name, listfile, dl = sys.argv[1], sys.argv[2], sys.argv[3]
PROF = os.path.join(os.environ["APPDATA"], "Thunderstore Mod Manager", "DataFolder", "LethalCompany", "profiles", name)
UA = {"User-Agent": "lc-dev-setup"}
HERE = os.path.dirname(os.path.abspath(__file__))
have = set(re.findall(r'(?m)^  name: "?([^"\r\n]+?)"?\s*$', open(os.path.join(PROF, "mods.yml"), encoding="utf-8").read()))

def pkg(ident):
    ns, nm = ident.split("-", 1)
    for _ in range(3):
        try:
            with urllib.request.urlopen(urllib.request.Request(f"https://thunderstore.io/api/experimental/package/{ns}/{nm}/", headers=UA), timeout=30) as r:
                return json.load(r)
        except Exception as e:
            err = e; time.sleep(2)
    raise err

want = [l.strip() for l in open(listfile, encoding="utf-8") if l.strip()]
order, seen, notes = [], set(), []
def visit(ident, why):
    if ident in seen or ident in have or ident == "BepInEx-BepInExPack": return
    seen.add(ident)
    p = pkg(ident)
    if p.get("is_deprecated"): notes.append(f"{ident} is deprecated (needed by {why})")
    for d in p["latest"]["dependencies"]: visit(d.rsplit("-", 1)[0], ident)
    order.append(ident)
for w in want: visit(w, "your list")
print("TO ADD", len(order), "(", len([o for o in order if o in want]), "wanted +", len([o for o in order if o not in want]), "dependencies )")
for n in notes: print("NOTE", n)
env = dict(os.environ, RND_PROFILE=name)
failed = []
for ident in order:
    ns, nm = ident.split("-", 1)
    r = subprocess.run([sys.executable, "-I", os.path.join(HERE, "add_mod.py"), ns, nm, dl], env=env, capture_output=True, text=True)
    print(("OK  " if r.returncode == 0 else "FAIL"), ident, "(dependency)" if ident not in want else "", (r.stderr.strip().splitlines() or [""])[-1][:100])
    if r.returncode != 0: failed.append(ident)
print("DONE", len(order) - len(failed), "added,", len(failed), "failed:", failed)
