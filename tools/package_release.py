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
    "description": "Turn the Company moon into a research base: robots research the scrap you bring home into new gear, weapons, specimen tools and upgrades for all vanilla gear.",
    "dependencies": ["BepInEx-BepInExPack-5.4.2305", "Evaisa-LethalLib-1.2.0"],
}
assert len(manifest["description"]) <= 250

# README for players: the repo README without the developer sections, links made absolute
readme = open(os.path.join(R, "README.md"), encoding="utf-8").read()
for dev in ["## Building", "### Adding to the mod's built-in colours (developers)"]:
    i = readme.find(dev)
    if i >= 0:
        j = readme.find("\n## ", i + len(dev))
        readme = readme[:i] + (readme[j + 1:] if j >= 0 else "")
gh = "https://github.com/9-7-8/company-rnd/blob/master/"
readme = re.sub(r"\]\((?!https?://)([^)#]+)\)", lambda m: f"]({gh}{m.group(1)})", readme)
readme = readme.replace("> **Status: early development.** It's playable and being tested. Expect rough edges.",
                        "> **Status: early release (0.x).** Playable and tested on the Company moon; please report bugs on GitHub.")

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
