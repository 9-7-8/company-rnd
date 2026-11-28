---
title: Company R&D build-out report (version 0.3.0)
by: claude
reviewed: no
date: 2026-11-27
---

# Build-out report, 2026-11-27 (Claude's report)

Everything below builds, is installed in `HomeBase-dev`, and is pushed to github.com/9-7-8/company-rnd. **None of it has been tested in the game yet.** The quickest way in is `crd test` in orbit (see TESTING.md, "The big build-out").

## Built
- **Models:**
  - Small low-poly props from your SKYFALLER library (all CC0, credited in CREDITS.md and `unity-assets/Props/LICENSE.md`): teleporter core (glows), recall beacon, relay beacon, LIDAR device, trap jammer, stim bottle, jetpack thruster, specimen jar.
  - Each is one mesh of 120–700 triangles with one 128 px texture. The whole set is about 0.4 MB.
  - `tools/blender_bake_prop.py` turns any model into one of these.
- **New scrap:**
  - Cracked jetpack thruster (feeds Featherfall).
  - The teleporter core now has its own model.
- **Usable gear:** Relay Beacon and LIDAR Pulse are new, so all eight activated tools are now built.
- **Research tracks:**
  - **Yield** (more per purchase or production run) and **cooldown** (shorter wait, minimum 1 s) were added.
  - Which tracks a piece of gear offers depends on its kind (passive, usable, gun, ready-made item).
- **Weapons (all nine):**
  - Breaching Hammer: breaks locked doors.
  - Portable Mine: enemies set it off too.
  - Frag Grenade and Stun Grenade+.
  - Company Shotgun.
  - Battery guns: Turret SMG, Arc Rifle, Shrink Ray, Freeze Ray. They recharge on the ship's charger.
- **Specimens:**
  - The Specimen Jar catches small creatures that are dead, stunned or shrunk; at level 3 it catches them awake too.
  - It also takes tissue samples from living Forest Keepers, Eyeless dogs, Old Birds and Earth Leviathans.
  - Six specimen gear items: Spore Bomb, Slime Trap, Ceiling Hook, Shade Cloak, Stasis Mine and Music Box Decoy.
- **Terminal:**
  - `RND MOONS`: research scrap per moon, worked out from the game, so modded moons count.
  - `RND CODEX`: notes and lore for each gear item.
  - `RND COLLECTION`.
  - `RND ITEMS` now says where each scrap is found.
- **Your requests:**
  - `crd test` drops one of every gear item and weapon, with unlimited uses.
  - Picking up researchable scrap you've never researched shows a tip on the right.
- **Review fixes:** a second agent reviewed the new code without running it. It found 12 likely bugs, mostly multiplayer: stuns and slows only worked in the host's game, uses weren't saved properly, and guns started with empty batteries. All 12 are fixed.

## Not built, and why
| What | Why |
|---|---|
| Hoarder Satchel (hoarding bug specimen) | "Holds one extra item" means changing the inventory, which More Company, Lategame Upgrades and the HUD all depend on. It's worth a decision first. |
| Live specimen displays (terrariums, tanks, cages) | Running a real enemy AI inside a box is the hardest part of the design. The models exist (Kenney glass pipe and tanks in the zip), but the behaviour needs its own session. |
| Dead big specimens carried as bodies | Depends on the display decision. |
| Company Shotgun's bigger tube | The vanilla shotgun's two-shell limit is hard-coded. For now you get the shotgun plus two shells. |
| Guns' spare magazines (duration track) | Guns have damage and battery tracks only. |
| Flare Pack radar blip | Not done yet. |
| Gun and grenade models | The two gun models in the zip came out broken, so the guns are recoloured zap guns and the grenades recoloured stun grenades. |

## Where the design changed (my calls, easy to undo)
- Turret SMG is researched from the Shotgun or [electronic] scrap, because there's no turret item in vanilla.
- Portable Mine and Frag Grenade use the Easter egg or a new [explosive] tag, because landmines can't be picked up.
- Scare Horn stuns rather than making enemies run away.
- Spore Bomb hides everyone inside its cloud.
- Shade Cloak hides you from every enemy for a few seconds.

## Riskiest for the first test
1. **The hammer and grenades** are copies of vanilla items made as the game starts. The log should say "Made Breaching Hammer from the vanilla Shovel".
2. **How our own models sit in your hand:** they borrow the hold position of the vanilla item they stand in for.
3. **The Specimen Jar** on a stunned hoarding bug.
