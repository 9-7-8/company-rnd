---
title: Company R&D test results
by: claude
reviewed: no
date: 2026-11-27
---

# Test results (what has been confirmed)
Moved out of TESTING.md on 2026-11-27 so that file only lists what still needs testing.

## Confirmed so far (2026-11-27)
- **Research:** start research, take back the same day, and `crd finish`.
- **The Company as a base:** items left at the Company stay; the drop ship opens by itself; ship furniture placed outside stays through takeoffs and landings and only exists at the Company.
- **Looks:** no pink textures. A broken robot keeps its colours on the bench, and the apparatus shows on the bench while it's researched.
- **Gear and weapons:** the Frag Grenade explodes (damage untested). The Portable Mine works, but its placement has changed since. The Spore Bomb works at Gordion. The Ceiling Hook pulls you up (it has a new model since).

## Confirmed from the log (2026-11-27, Gordion session)
Read from `[RNDTEST]` lines; no errors from the mod in that session.
- **Start-up:** bundle loaded, 42 game methods patched.
- **Research:** 13 projects started from scrap, specimens and vanilla gear (Boombox, Shovel, Walkie-talkie, Spray paint).
- **Holding:** every item held showed visible renderers and no pink.
- **Gear:**
  - Recall Beacon teleported you.
  - Relay Beacon marked a spot (its second use, the teleport back, wasn't tried).
  - LIDAR Pulse: 790 of 800 rays hit.
  - Stim Shot: speed boost.
  - Ceiling Hook pulled twice (it stops about 2 m below a ceiling anchor, as your body can't go into the ceiling).
  - Spore Bomb, Slime Trap and Music Box Decoy placed; the decoy's jester tune loaded.
  - Cooldown blocks work, and unlimited uses (`crd test`) held.
- **Weapons:**
  - Arc Rifle, Turret SMG, Shrink Ray and Freeze Ray fire and drain the battery by the right amounts (no enemy was hit).
  - Portable Mine: landed by you, so it was moved 2.5 m ahead, armed a second later, and later went off (set off by the frag grenade nearby).
  - Frag Grenade exploded.
- **Not reached yet:** anything needing an enemy (damage, stuns, freeze/shatter, shrink, jar catch), the Trap Jammer next to a turret or mine, Stasis Mine, Shade Cloak, the hammer on a door, and finishing a vanilla upgrade to see it applied.
- **One death:** "Blast" on a moon after leaving Gordion: a lightning strike (the user, 2026-11-27), vanilla behaviour, not the mod.

## Confirmed later (2026-11-27)
- **Ceiling Hook claw:** looks right (the claw leaves the gun on the rope and comes back).
- **Arc Rifle damage** (Gordion, `crd enemy`): 2 damage a shot; a hoarding bug (3 HP) died on the second shot.
- **Found by testing:** the Scare Horn reached the bug but the stun didn't take (`STUN … timer=-0.06`). Every stun from the mod was being ignored, because it reset the game's stun immunity to 0 and the game needs it below 0. Fixed; to retest.
- **Shrink Ray** (Gordion, hoarding bug): works.
- **Portable Mine set off by an enemy:** a hoarding bug walked onto one and it exploded (Gordion).

## Confirmed from the log (2026-11-27, second Gordion session, 17:4x)
- **Buying at a bench:** Hushed Steps, Featherfall, Plating, Low Profile and Headlamp; credits went down by the right amounts.
- **Robot menu:** Esc closes it (`MENU esc_closed_robot_menu`).
- **Shade Cloak:** use registers (`CLOAK … 7.5 s`). Its effect on a monster still needs a moon.
- **Recall Beacon:** twice.
- **LIDAR, Stim, Ceiling Hook:** work again.
- **Freeze Ray:** chill built up (speed 6.0 → 4.8 → 3.6) and froze the bug on the 4th hit. That build's freeze stun was still blocked by the stun bug, since fixed.
- **Stasis Mine:** places. Triggering needs a moving monster.
- **Spore Bomb:** places. A blob can't test it, because blobs don't look for players.
- **Found by testing:** monsters spawned on Gordion can't move. The log is full of "Agent not on nav mesh": the Company moon has no walkable map for them. Anything needing a monster to walk, chase or look around has to be tested on a moon.
- **Research from the utility belt:** the boombox goes onto the bench and leaves your hands (after the drop-then-delete fix).
- **Scare Horn stun** (after the stun fix): stunned a blob twice (`STUN … timer=2.25`).
- **Specimen Jar catch:** took a dead hoarding bug and created the specimen (it didn't land at the player's feet: fixed, to recheck).

## Confirmed from the log (2026-11-27, third Gordion session, 17:53)
- **Frag Grenade damage:** 6 damage; it killed a hoarding bug.
- **Specimen Jar:** caught a dead hoarding bug and created its specimen. The specimen didn't land at the player's feet; that's fixed and needs rechecking.
- **Scare Horn stun:** stunned a blob for 2.3 s, twice.
- **Research:** the Shotgun went onto a bench three times; the Boombox from the utility belt was consumed and despawned.
- **R before placing** (the old flow) cycled 5 Shotgun projects. In that build, R did nothing while looking at an already-placed item (logged with no options). That's what the new "pick after placing" flow fixes.
- **Portable Mine** thrown 10 m: armed where it landed.
- **Music Box Decoy, Slime Trap, Spore Bomb, LIDAR, Ceiling Hook, Shade Cloak and Trap Jammer** all used and logged. Their effects on monsters still need a moon.
- **Errors:** none from the mod. One game error came from a hoarding bug's AI on Gordion, which has no walkable map.
- **Terminal:** `RND`, `RND STATUS`, `RND UNLOCKED`, `RND ITEMS`, `RND MOONS`, `RND CODEX` and `RND COLLECTION` all open without errors.
- **Turret SMG:** its parts are not mirrored (no `mirrored_part` lines), so that wasn't why it looks see-through.
- **R after placing:** with a shovel on the bench, R switches the project.
- **Renaming:** a space in a robot's name types fine, and you don't jump.
- **Stim Shot feedback:** the hiss and the visual effects play.
- **Hoarding Exoskeleton:** works (level 1: real weight 1.15 felt as 1.13).
- **Cooldown on the battery bar:** empties and refills for various gear items.
