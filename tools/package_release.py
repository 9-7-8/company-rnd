"""python tools/package_release.py
Builds the Thunderstore package: release/CompanyRnD-<version>.zip with manifest.json, icon.png, README.md (the player
parts of the repo README), CHANGELOG.md, LICENSE, CREDITS.md and plugins/CompanyRnD/ (the DLL and the asset bundle)."""
import json, os, re, zipfile

R = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
plugin = open(os.path.join(R, "src/CompanyRnD/Plugin.cs"), encoding="utf-8").read()
version = re.search(r'Version = "([0-9.]+)"', plugin).group(1)

manifest = {
    "name": "CompanyRnD",
    "version_number": version,
    "website_url": "https://github.com/9-7-8/company-rnd",
    "description": "Late-game progression: upgrade every item in the game by hunting the right scrap. Research robots at the Company turn it into upgrades, new gear and weapons. Works with modded scrap and moons.",
    "dependencies": ["BepInEx-BepInExPack-5.4.2305", "Evaisa-LethalLib-1.2.0"],
}
assert len(manifest["description"]) <= 250

# README for players: release/README.md (the repo README is the developer one)
readme = open(os.path.join(R, "release/README.md"), encoding="utf-8").read()

dll = os.path.join(R, "src/CompanyRnD/bin/Release/netstandard2.1/CompanyRnD.dll")
bundle = os.path.join(R, "unity-project/Build/companyrnd")
for f in (dll, bundle, os.path.join(R, "release/icon.png"), os.path.join(R, "release/CHANGELOG.md")):
    assert os.path.exists(f), f

out = os.path.join(R, "release", f"CompanyRnD-{version}.zip")
with zipfile.ZipFile(out, "w", zipfile.ZIP_DEFLATED) as z:
    z.writestr("manifest.json", json.dumps(manifest, indent=2))
    z.write(os.path.join(R, "release/icon.png"), "icon.png")
    z.writestr("README.md", readme)
    z.write(os.path.join(R, "release/CHANGELOG.md"), "CHANGELOG.md")
    z.write(os.path.join(R, "LICENSE"), "LICENSE")
    z.write(os.path.join(R, "CREDITS.md"), "CREDITS.md")
    z.write(dll, "plugins/CompanyRnD/CompanyRnD.dll")
    z.write(bundle, "plugins/CompanyRnD/companyrnd")
print("PACKAGE", out, os.path.getsize(out) // 1024, "KB")
for i in zipfile.ZipFile(out).infolist(): print("  ", i.filename, i.file_size)
with zipfile.ZipFile(out) as z:
    for i in z.infolist():
        data = z.read(i).lower()
        for word in (b"is" + b"abe", b"ix" + b"ora", b"herr" + b"ick"):
            assert word not in data and word.decode().encode("utf-16-le") not in data, (i.filename, "contains a private name")
print("no private names in the package")
