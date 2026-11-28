"""python -I tools/add_mod.py <namespace> <name> <download dir>
Adds one Thunderstore mod (latest version) to the HomeBase-dev profile, laid out the way the mod manager does,
and lists it in the profile's mods.yml. Its dependencies must already be installed."""
import json, os, shutil, sys, time, urllib.request, zipfile

ns, name, dl = sys.argv[1], sys.argv[2], sys.argv[3]
# which profile: RND_PROFILE (default HomeBase-dev)
PROFILE = os.path.join(os.environ["APPDATA"], "Thunderstore Mod Manager", "DataFolder", "LethalCompany", "profiles", os.environ.get("RND_PROFILE", "HomeBase-dev"))
UA = {"User-Agent": "lc-dev-setup"}
key = f"{ns}-{name}"
with urllib.request.urlopen(urllib.request.Request(f"https://thunderstore.io/api/experimental/package/{ns}/{name}/", headers=UA)) as r:
    p = json.load(r)
v = p["latest"]
os.makedirs(dl, exist_ok=True)
zpath = os.path.join(dl, v["full_name"] + ".zip")
with urllib.request.urlopen(urllib.request.Request(v["download_url"], headers=UA)) as r, open(zpath, "wb") as f:
    shutil.copyfileobj(r, f)
ex = os.path.join(dl, v["full_name"])
with zipfile.ZipFile(zpath) as z:
    for m in z.namelist():
        if os.path.isabs(m) or ".." in m.replace("\\", "/").split("/"):
            sys.exit(f"bad path in zip: {m}")
    z.extractall(ex)

def into(src, dst):
    os.makedirs(dst, exist_ok=True); shutil.copytree(src, dst, dirs_exist_ok=True)

top = os.listdir(ex)
low = {t.lower(): t for t in top}
base = os.path.join(ex, low["bepinex"]) if "bepinex" in low else ex
sub = {t.lower(): t for t in os.listdir(base)}
for kind in ("plugins", "patchers", "core"):
    if kind in sub: into(os.path.join(base, sub[kind]), os.path.join(PROFILE, "BepInEx", kind, key))
if "config" in sub: into(os.path.join(base, sub["config"]), os.path.join(PROFILE, "BepInEx", "config"))
dst = os.path.join(PROFILE, "BepInEx", "plugins", key)
os.makedirs(dst, exist_ok=True)
for t in top:
    s = os.path.join(ex, t)
    if os.path.isfile(s): shutil.copy2(s, dst)
    elif t.lower() not in ("bepinex", "plugins", "patchers", "config", "core"): into(s, os.path.join(dst, t))

ma, mi, pa = (int(x) for x in v["version_number"].split("."))
y = json.dumps
entry = [f'- manifestVersion: 1', f'  name: {y(key)}', f'  authorName: {y(ns)}', f'  websiteUrl: {y(v.get("website_url") or "")}',
         f'  displayName: {y(name)}', f'  description: {y(v["description"])}', '  gameVersion: "0"', '  networkMode: "both"',
         '  packageType: "other"', '  installMode: "managed"', f'  installedAtTime: {int(time.time() * 1000)}', '  loaders: []',
         '  dependencies:' + ('' if v["dependencies"] else ' []')] + [f'    - {y(d)}' for d in v["dependencies"]] + \
        ['  incompatibilities: []', '  optionalDependencies: []', '  versionNumber:', f'    major: {ma}', f'    minor: {mi}', f'    patch: {pa}', '  enabled: true']
yml = os.path.join(PROFILE, "mods.yml")
text = open(yml, encoding="utf-8").read()
import re
already = re.search(rf'(?m)^  name: "?{re.escape(key)}"?\s*$', text)  # quoted (ours) or unquoted (the mod manager's)
if not already:
    open(yml, "a", encoding="utf-8", newline="\n").write("\n".join(entry) + "\n")
print("installed", v["full_name"], "->", dst)
