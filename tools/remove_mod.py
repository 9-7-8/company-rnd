"""python -I tools/remove_mod.py <profile name> <Namespace-Name> [...]
Removes mods from a Thunderstore Mod Manager profile: their plugin, patcher and core folders and their mods.yml
entries. Config files are left alone (the mod manager leaves them too)."""
import os, re, shutil, sys

prof = os.path.join(os.environ["APPDATA"], "Thunderstore Mod Manager", "DataFolder", "LethalCompany", "profiles", sys.argv[1])
yml = os.path.join(prof, "mods.yml")
text = open(yml, encoding="utf-8").read()
for ident in sys.argv[2:]:
    for kind in ("plugins", "patchers", "core"):
        d = os.path.join(prof, "BepInEx", kind, ident)
        if os.path.isdir(d): shutil.rmtree(d); print("removed", d)
    # one entry runs from its "- manifestVersion" line to the next one
    entries = re.split(r"(?m)^(?=- manifestVersion)", text)
    kept = [e for e in entries if f'  name: "{ident}"\n' not in e]
    if len(kept) == len(entries): print("not in mods.yml:", ident)
    text = "".join(kept)
open(yml, "w", encoding="utf-8", newline="\n").write(text)
print("done")
