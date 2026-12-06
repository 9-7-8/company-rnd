# 2026-12-06: 0.6.0 build with the Core essentials

Profile: Company R&D (Debug build of 0.6.0) with Modpack Builder's Core essentials (BepInExPack, More Company, LethalLib,
ReservedItemSlotCore, InputUtils, ReservedFlashlightSlot, LethalLevelLoader, Lategame Upgrades, HookGenPatcher, LethalConfig,
FixPluginTypesSerialization, Coroner, MonoDetour, CSync, Interactive Terminal API, Modpack Harmonizer 0.1.11) and Blame Finder.
The installed plugin folders are in `selftest-run1/plugins.txt`. One Windows PC, Lethal Company v81.

- **selftest-run1:** 173 of 174. The broken robot moved near the main entrance came from a scrap spot 18 m above the floor
  (the same spot failed on 2026-12-05, run 1). Fixed: a spot with no walkable floor within 2 m is skipped.
- **selftest-run2** (with the fix): 174 of 174.
- Blame Finder, both runs: three errors, none from Company R&D's own code. LethalLevelLoader's transpiler couldn't match a
  field at startup; `DiscardHeldObject` called with nothing held came from the self-test's own looks check (test code, not
  in release builds); one `NullReferenceException` in the game's `PlayerControllerB.GrabObject` with no mod in the stack.
- **Two-copy LAN run (`--rnd-mp`, `lan/`):** the first try was stopped about a minute in because the PC ran low on memory.
  The rerun passed: host 12 of 12, client 10 of 10, 0 differences in `compare.txt`. Blame Finder on both sides: two errors,
  neither from Company R&D (LethalLevelLoader's transpiler at startup; a `NullReferenceException` in the game's
  `IngamePlayerSettings.waitToLoadSettings` with no mod in the stack).
