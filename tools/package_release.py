"""python tools/package_release.py [--check] [--dll PATH]
Builds the mod as Release, then the Thunderstore package: release/CompanyRnD-<version>.zip with manifest.json, icon.png,
README.md (release/README.md), CHANGELOG.md, LICENSE, CREDITS.md and plugins/CompanyRnD/ (the DLL and the asset bundle).
It stops if the release DLL has any test code in it (Thunderstore's rule, 2026-12-02: no test code in release builds).
Test code is compiled only in the Debug configuration (see CompanyRnD.csproj and the #if DEBUG blocks); our own test
scripts (selftest.sh, build_all.sh) build Debug.
--check: only build Release and check the DLL; no package.
--dll PATH: only check that DLL (no build, no package). Pointing it at a Debug build must fail: that's how the check
            itself is tested."""
import json, os, re, subprocess, sys, zipfile

R = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ilspy = os.path.join(os.path.expanduser("~"), ".dotnet", "tools", "ilspycmd")

# What only test code has: its classes, and the names, switches and strings it uses
TEST_CLASSES = ("SelfTest", "TestLog", "DebugCommands", "DoorLog")
TEST_MARKERS = ("SelfTest", "TestLog", "DebugCommands", "DoorLog", "DebugUnlimited", "[RNDTEST]", "--rnd-selftest",
                "RnDSelfTest", "CompanyRnD-tests.log", "MpItemsTest", "--rnd-keep-parent-sync", "CompanyRnD-selftest", "crd help", "CRD debug", "Bind(\"Debug\"")


def test_code_in(dll):
    """Everything in the DLL that looks like test code (an empty list if none). Decompiles it with ilspycmd."""
    classes = subprocess.run([ilspy, "-l", "c", dll], capture_output=True, text=True)
    if classes.returncode != 0 or "CompanyRnD.Plugin" not in classes.stdout:
        print(classes.stdout, classes.stderr); sys.exit("couldn't list the DLL's classes with ilspycmd")
    found = [l.strip() for l in classes.stdout.splitlines() if any(t.lower() in l.lower() for t in TEST_CLASSES)]
    code = subprocess.run([ilspy, dll], capture_output=True, text=True, encoding="utf-8", errors="replace")
    if code.returncode != 0 or "class Plugin" not in code.stdout:
        print(code.stderr[-2000:]); sys.exit("couldn't decompile the DLL with ilspycmd")
    for n, line in enumerate(code.stdout.splitlines(), 1):
        hits = [m for m in TEST_MARKERS if m.lower() in line.lower()]
        if hits: found.append(f"line {n} ({', '.join(hits)}): {line.strip()[:160]}")
    return found


def check(dll):
    found = test_code_in(dll)
    if found:
        print("\n".join(found[:40]) + (f"\n... and {len(found) - 40} more" if len(found) > 40 else ""))
        sys.exit(f"TEST CODE IN {dll}: not packaging")
    print("no test code in", dll)


if "--dll" in sys.argv:
    check(os.path.abspath(sys.argv[sys.argv.index("--dll") + 1])); sys.exit(0)

# Release build (no test code: see CompanyRnD.csproj)
DOTNET = r"C:\Program Files\dotnet\dotnet.exe"
build = subprocess.run([DOTNET if os.path.exists(DOTNET) else "dotnet", "build", "-c", "Release"],
                       cwd=os.path.join(R, "src/CompanyRnD"), capture_output=True, text=True)
if "Build succeeded" not in build.stdout:
    print(build.stdout[-3000:]); sys.exit("RELEASE BUILD FAILED")
print("release build OK")
check(os.path.join(R, "src/CompanyRnD/bin/Release/netstandard2.1/CompanyRnD.dll"))
if "--check" in sys.argv: sys.exit(0)
plugin = open(os.path.join(R, "src/CompanyRnD/Core/Plugin.cs"), encoding="utf-8").read()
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
