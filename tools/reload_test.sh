#!/bin/sh
# Stored items after a real crash, and after really quitting: four launches, in pairs (see SelfTestReload.cs).
#   reload-crash, then reload-check; reload-quit, then reload-check
# It stops at the first failure, because the check only means something if the setup before it worked.
# Each launch makes or loads a throwaway save (RnDSelfTest), which the checks delete.
# Usage: sh tools/reload_test.sh [profile]
HERE="$(cd "$(dirname "$0")" && pwd)"
for step in reload-crash reload-check reload-quit reload-check; do
  echo "===== $step"
  sh "$HERE/selftest.sh" "$step" $1 </dev/null || { echo "STOPPED at $step"; exit 1; }
  sleep 20   # so Steam notices that the game has closed
done
echo "===== ALL FOUR LAUNCHES PASSED"
