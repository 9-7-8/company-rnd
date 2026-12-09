#!/bin/sh
# Runs Company R&D's in-game self-test: starts Lethal Company through Steam with a test profile and
# --rnd-selftest, waits for the mod to write its results and quit, then prints them.
# Never runs while the game is already open (someone may be playing). It builds and tests the Debug configuration:
# release builds have no test code.
# With wiki, it only takes the wiki's pictures and numbers (BepInEx/CompanyRnD-wiki); see tools/wiki_game_check.py.
# With wikiplay, it takes pictures of gear in use and terminal pages, and counts scrap on seven landings (CompanyRnD-wiki-play).
# Usage: sh tools/selftest.sh wiki|wikiplay|menushot [profile], or sh tools/selftest.sh [profile]   (default RnD-SelfTest: only Company R&D and LethalLib, so other mods can't skew it)
EXTRA=""; if [ "$1" = "wiki" ]; then EXTRA="--rnd-wiki"; shift; elif [ "$1" = "wikiplay" ]; then EXTRA="--rnd-wiki-play"; shift
elif [ "$1" = "menushot" ]; then EXTRA="--rnd-menushot"; shift   # one screenshot of a bench menu (BepInEx/CompanyRnD-menushot.png)
elif [ "$1" = "arrivals" ]; then EXTRA="--rnd-arrivals"; shift
elif [ "$1" = "mines" ]; then EXTRA="--rnd-mines"; shift   # three landings in the mines: no broken robot in the first room (5ho)
elif [ "$1" = "weapons" ]; then EXTRA="--rnd-weapons"; shift   # weapons research: prices, projects, CRD STORE, the items (5he)   # how items rest when they arrive, and battery guns' real shots
else case "$1" in reload-crash|reload-quit|reload-check|reload-fired|reload-fired-deadline) EXTRA="--rnd-$1"; shift;; esac; fi
PROFILE="${1:-RnD-SelfTest}"
BASE="$APPDATA/Thunderstore Mod Manager/DataFolder/LethalCompany/profiles/$PROFILE"
RESULTS="$BASE/BepInEx/CompanyRnD-selftest.txt"
STEAM="/c/Program Files (x86)/Steam/steam.exe"
running() { tasklist //FI "IMAGENAME eq Lethal Company.exe" //NH | grep -qi "lethal company"; }

if running; then echo "Lethal Company is already running: not starting a self-test."; exit 2; fi
# Her settings and saves are shared by every profile: snapshot them now, put them back when this script exits (guard.sh, 2026-12-07).
GUARD="$(dirname "$0")/../../modpack-builder/tools/smoketest/guard.sh"
if [ -f "$GUARD" ]; then . "$GUARD"; guard_begin || exit 4; else echo "WARNING: $GUARD not found, so her settings file is NOT protected"; fi
[ -d "$BASE" ] || { echo "No profile $PROFILE"; exit 2; }
FREE=$(powershell -NoProfile -Command "[int]((Get-CimInstance Win32_OperatingSystem).FreePhysicalMemory/1024)" | tr -d '\r')
echo "Memory available: $FREE MB"
[ "$FREE" -ge "${RND_MIN_FREE:-5500}" ] || { echo "Not enough memory: not starting."; exit 3; }
rm -f "$RESULTS"
# build the repo's code as Debug (the self-test and the test log are only in Debug builds), then copy it into the profile
REPO="$(cd "$(dirname "$0")/.." && pwd)"
export PATH="/c/Program Files/dotnet:$PATH"
out=$(cd "$REPO/src/CompanyRnD" && dotnet build -c Debug -p:TestProfile="$(cygpath -w "$BASE")" 2>&1)
echo "$out" | grep -q "Build succeeded" || { echo "$out" | grep -E " error " | sort -u | head -20; echo "Debug build failed: not starting."; exit 1; }
mkdir -p "$BASE/BepInEx/plugins/CompanyRnD"
cp "$REPO/src/CompanyRnD/bin/Debug/netstandard2.1/CompanyRnD.dll" "$BASE/BepInEx/plugins/CompanyRnD/"
[ -f "$REPO/unity-project/Build/companyrnd" ] && cp "$REPO/unity-project/Build/companyrnd" "$BASE/BepInEx/plugins/CompanyRnD/"
PRELOADER="$(cygpath -w "$BASE/BepInEx/core/BepInEx.Preloader.dll")"
# Blame Finder in every mod test (her rule, 2026-12-05); skipped with MB_NO_BLAME=1
[ -f "$(dirname "$0")/../../blame-finder/tools/add-to-profile.sh" ] && sh "$(dirname "$0")/../../blame-finder/tools/add-to-profile.sh" "$BASE"
# Core essentials in every mod test (her rule, 2026-12-05): adds whatever the profile is missing; MB_NO_CORE=1 skips (bare control runs only)
CORE="$(dirname "$0")/../../modpack-builder/tools/smoketest/core.py"
if [ -f "$CORE" ]; then python -I "$CORE" ensure "$PROFILE" || { echo "Core essentials missing: not starting."; exit 2; }; else echo "WARNING: $CORE not found, so the Core essentials were not checked"; fi
echo "Starting Lethal Company ($PROFILE) for the self-test..."
"$STEAM" -applaunch 1966720 --doorstop-enabled true --doorstop-target-assembly "$PRELOADER" --rnd-selftest $EXTRA >/dev/null 2>&1 </dev/null &   # if this starts Steam itself, Steam must not hold our output open

# wait for the game to start, then for the results (the mod gives up and quits by itself after 15 minutes, 20 for the wiki test, or 30 for wikiplay)
for i in $(seq 1 60); do running && break; sleep 2; done
running || { echo "The game didn't start."; exit 1; }
for i in $(seq 1 960); do
  if [ -f "$RESULTS" ] && head -1 "$RESULTS" | grep -qE '^(ALL PASSED|[0-9]+ FAILED)'; then break; fi   # the file can be empty while it's being rewritten
  running || break
  sleep 2
done
for i in $(seq 1 30); do running || break; sleep 2; done
if [ -f "$RESULTS" ]; then cat "$RESULTS"; else echo "No results file: the game closed before the self-test finished. See $BASE/BepInEx/LogOutput.log"; exit 1; fi
head -1 "$RESULTS" | grep -q '^ALL PASSED'
