"""python -I tools/build_profile.py <new profile name> <mods.txt> <download dir>
Builds a new Thunderstore Mod Manager profile on disk: the BepInExPack base copied from HomeBase-dev, then every mod in
mods.txt (one "Namespace-Name" per line) at its LATEST version, plus everything they depend on (also latest),
installed dependencies first. Uses tools/add_mod.py for each mod."""
import json, os, shutil, subprocess, sys, time, urllib.request

name, listfile, dl = sys.argv[1], sys.argv[2], sys.argv[3]
ROOT = os.path.join(os.environ["APPDATA"], "Thunderstore Mod Manager", "DataFolder", "LethalCompany", "profiles")
BASE, NEW = os.path.join(ROOT, "HomeBase-dev"), os.path.join(ROOT, name)
if os.path.exists(NEW): sys.exit(f"profile {name} already exists")
UA = {"User-Agent": "lc-dev-setup"}
HERE = os.path.dirname(os.path.abspath(__file__))

def latest(ident):
    ns, nm = ident.split("-", 1)
    for attempt in range(3):
        try:
            with urllib.request.urlopen(urllib.request.Request(f"https://thunderstore.io/api/experimental/package/{ns}/{nm}/", headers=UA), timeout=30) as r:
                return json.load(r)["latest"]
        except Exception as e:
            err = e; time.sleep(2)
    raise err

# resolve: the wanted mods and all their dependencies, by latest version
want = [l.strip() for l in open(listfile, encoding="utf-8") if l.strip() and not l.startswith("#")]
info, order, seen = {}, [], set()
def visit(ident):
    if ident in seen or ident == "BepInEx-BepInExPack": return
    seen.add(ident)
    v = latest(ident); info[ident] = v
    for d in v["dependencies"]:
        visit(d.rsplit("-", 1)[0])  # "Ns-Name-1.2.3" -> "Ns-Name"
    order.append(ident)                  # after its dependencies
for w in want: visit(w)
print("RESOLVED", len(order), "mods (", len(want), "wanted +", len(order) - len(want), "dependencies )")

# base: BepInExPack from HomeBase-dev (loader files and BepInEx/core), and its mods.yml entry
os.makedirs(os.path.join(NEW, "BepInEx", "config"), exist_ok=True)
for f in (".doorstop_version", "doorstop_config.ini", "winhttp.dll"):
    if os.path.exists(os.path.join(BASE, f)): shutil.copy2(os.path.join(BASE, f), NEW)
shutil.copytree(os.path.join(BASE, "BepInEx", "core"), os.path.join(NEW, "BepInEx", "core"))
cfg = os.path.join(BASE, "BepInEx", "config", "BepInEx.cfg")
if os.path.exists(cfg): shutil.copy2(cfg, os.path.join(NEW, "BepInEx", "config"))
yml = open(os.path.join(BASE, "mods.yml"), encoding="utf-8").read()
start = yml.index('- manifestVersion: 1\n  name: "BepInEx-BepInExPack"')
end = yml.find("\n- manifestVersion", start + 10)
open(os.path.join(NEW, "mods.yml"), "w", encoding="utf-8", newline="\n").write(yml[start:end if end > 0 else None].rstrip("\n") + "\n")

env = dict(os.environ, RND_PROFILE=name)
failed = []
for ident in order:
    ns, nm = ident.split("-", 1)
    r = subprocess.run([sys.executable, "-I", os.path.join(HERE, "add_mod.py"), ns, nm, dl], env=env, capture_output=True, text=True)
    print(("OK  " if r.returncode == 0 else "FAIL"), ident, info[ident]["version_number"], (r.stderr.strip().splitlines() or [""])[-1][:100])
    if r.returncode != 0: failed.append(ident)
print("DONE", len(order) - len(failed), "installed,", len(failed), "failed:", failed)
