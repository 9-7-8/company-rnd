#!/bin/sh
# Full build: copy the props into the Unity project, build the asset bundle, then build (and deploy) the mod.
# Usage (Git Bash, from anywhere): sh tools/build_all.sh
set -e
R="$(cd "$(dirname "$0")/.." && pwd)"
cd "$R"
python tools/scrub_fbx.py   # no PC folder paths in the models
rm -rf unity-project/Assets/CompanyRnD/Props
for d in unity-assets/Props/*/; do
  n=$(basename "$d")
  mkdir -p "unity-project/Assets/CompanyRnD/Props/$n"
  cp "$d/$n.fbx" "$d/$n.png" "unity-project/Assets/CompanyRnD/Props/$n/"
  [ -f "$d/glow.txt" ] && cp "$d/glow.txt" "unity-project/Assets/CompanyRnD/Props/$n/"
done
rm -rf unity-project/Assets/CompanyRnD/Generated unity-project/Assets/CompanyRnD/Generated.meta unity-project/Build
"/c/Program Files/Unity/Hub/Editor/2022.3.62f2/Editor/Unity.exe" -batchmode -projectPath "$(cygpath -w "$R/unity-project")" \
  -executeMethod BundleBuilder.Build -quit -logFile "$(cygpath -w "$R/unity-project/build.log")" || true
if ! grep -q "BUNDLE OK" unity-project/build.log; then grep -E "error|Exception" unity-project/build.log | head -20; echo "BUNDLE FAILED"; exit 1; fi
echo "BUNDLE OK"
export PATH="/c/Program Files/dotnet:$PATH"
# Debug: this build goes into the RnD-SelfTest profile for our own game checks, so it keeps the test code.
# The public release is built (as Release, with no test code) and checked by tools/package_release.py.
out=$(cd src/CompanyRnD && dotnet build -c Debug 2>&1)
echo "$out" | grep -E " error " | sort -u | head -20
echo "$out" | grep -q "Build succeeded" && echo "BUILD OK" || { echo "BUILD FAILED"; exit 1; }
