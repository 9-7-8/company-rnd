---
title: Company R&D version 0.1 test run
by: claude
reviewed: no
date: 2026-11-27
---

# Testing (Claude's draft)

**Confirmed in game (2026-11-27):** items left at the Company stay and come back as you land; the drop ship opens by itself at the Company; ship furniture (sofa, toilet) placed outside at the Company stays there through takeoffs and landings, never shows on other moons, and can't be placed outside the ship anywhere else.

**Test profile mods (2026-11-27):** BepInExPack, Lategame Upgrades and its dependencies, and **More Company** 1.14.0 (almost everyone plays with it, so we test with it too).

## The big build-out (2026-11-27, untested)
The quickest start is **`crd test`** in orbit. It puts one of every research scrap and one of every gear item and weapon in the ship (usable gear with unlimited uses), then flies to the Company. `crd unlock` unlocks every recipe; `crd gear <id>` drops one item at your feet. The ids are: recall, relay, lidar, jammer, scare, stim, flare, mine, jar, sporebomb, slimetrap, hook, cloak, stasis, decoy, hammer, frag, stunplus, shotgun, smg, arc, shrink, freeze.

**Confirmed (2026-11-27):** no more pink textures; a broken robot keeps its colours on the bench while it's repaired; the Frag Grenade (pull the pin, throw, it explodes; damage not tested yet), Portable Mine (worked as a placed mine; now thrown), Spore Bomb (at Gordion), Ceiling Hook (works; model to replace).

**Likeliest to break** (new kinds of code):
1. **The game starts with the mod** and the log shows "Made Breaching Hammer from the vanilla Shovel" (and the same for the two grenades). If those lines are missing, the hammer and grenades won't exist.
2. **Held gear looks right:** the new models (phone, radio, camera, MP3 player, green bottle, jar) sit sensibly in your hand and on the floor. Our own models use the hold position of the vanilla item they stand in for, so some may be rotated oddly.
3. **Battery guns:** the SMG, Arc Rifle, Shrink Ray and Freeze Ray show a battery bar, fire on LMB, run down, and recharge on the ship's charger.
4. **Specimen Jar:** stun or kill a small creature (a hoarding bug is easiest), hold the jar up close and press LMB. The creature should vanish and a specimen should appear at your feet.
5. **Multiplayer:** a second player uses gear and the host sees the effect (mine placed, slime puddle, enemy shrunk, and so on).

**Each item, briefly:**
- [ ] Recall Beacon: back to the ship. Relay Beacon: first use marks a spot, the second teleports you back to it
- [ ] LIDAR Pulse: cyan dots on every surface around you for a few seconds
- [ ] Trap Jammer, Scare Horn, Stim Shot, Flare Pack (as before)
- [ ] Portable Mine: places a landmine in front of you; an enemy walking onto it sets it off
- [ ] Breaching Hammer: hits harder than a shovel; hitting a locked door unlocks it
- [ ] Frag Grenade explodes (no flash); Stun Grenade+ stuns everything nearby for longer
- [ ] Company Shotgun: a shotgun and two shells appear
- [ ] Spore Bomb (green dot cloud; enemies lose sight of you inside), Slime Trap (slows enemies), Ceiling Hook (pulls you to where you look), Shade Cloak (enemies ignore you briefly), Stasis Mine (freezes the first enemy on it), Music Box Decoy (plays the jester tune, enemies come to it)
- [ ] Tissue sample from a living Forest Keeper, Eyeless dog, Old Bird or Earth Leviathan
- [ ] Research tracks at a bench: usable gear offers effect, uses, yield and cooldown; guns offer damage and battery
- [ ] Picking up research scrap you've never researched shows a tip on the right
- [ ] Terminal: RND MOONS, RND CODEX, RND CODEX recall, RND COLLECTION

## Before building the rest of the recipes (2026-11-27)
These are the core systems every new recipe will reuse. If any of them is broken, every recipe built on top inherits the bug. Tick them off in game.

**Must work** (each new recipe depends on these):
- [x] **Start research:** *(confirmed by the user, 2026-11-27)* hold a Hairdryer at an idle bench and press E. The scrap leaves your hand, appears in the tray, and the robot starts its Working animation.
- [x] **Take it back, same day:** *(confirmed 2026-11-27)* E on the scrap puts it back in your hand; with full hands you get `[Hands full]`.
- [ ] **Locked after leaving:** start a project, fly away and come back. The scrap is still on the bench and the prompt says it's locked.
- [ ] **Finishing:** *(`crd finish` on the same day confirmed 2026-11-27; a real deadline day still to test)* `crd finish`, and once **for real** on a deadline (100% buying) day. You get the notice, the robot celebrates, and the gear shows in the bench menu and in `RND UNLOCKED`.
- [ ] **Buying:** the credits go down, `[owned]` shows, and the effect works. Featherfall means less fall damage and Plating less damage from anything. Both run out after the next moon.
- [ ] **Improving:** research a second Hairdryer (effect +1, needs 1 copy), then duration (needs 1 copy, then 2). The levels and prices in the menu change, and **R** cycles between effect and duration at the bench.
- [ ] **Save and reload:** quit to the menu and load again. Research in progress, unlocks, owned gear, robot names, colours and positions all survive.

**Should work:**
- [ ] **Multiplayer with a friend:** they see the same stations, colours and research; their buying only affects them; robots look at whoever is nearest; and `crd` commands refuse to run for them.
- [ ] **Moving:** B moves a station, it snaps beside others, and the new spot survives a reload.
- [ ] **Terminal pages:** `RND`, `RND STATUS`, `RND UNLOCKED` and `RND ITEMS` (scrap you haven't used at a bench stays hidden).
- [ ] **New save in a used slot:** starts fresh with a new robot name.
- [ ] **Getting fired:** with default settings, research and unlocks are kept.


## Changed after the first 0.2 test (2026-11-27)
- **Placing scrap:** hold researchable scrap, look at an idle bench and press **E**. **R** cycles which project it goes to; the prompt shows the current choice.
- **Bench menu:** E on the bench without scrap opens it. It's terminal-styled now: **W/S** or the arrow keys to move, **E** or Enter to choose, **Tab** or Esc to close. The mouse works too, and the camera no longer moves while it's open.
- **Robot:** now faces the right way (chest plate and feet forward, head turned round), stands about 2 m tall, and sits on the walkable ground outside the ship door, backed up to the wall.
- **Table:** turned 90° so its open side faces the robot, and enlarged to 0.55 × 1.1 m.

## New in 0.2 (2026-11-27)
- The **robot and bench models** replace the grey box and capsule. Loading them is new, so the first thing to check is that they appear and look right (not pink, not facing away, not floating).
- The robot **sleeps** when it has no job, **waves** when you open its menu, works at the bench while researching, and **celebrates** when it finishes.
- While researching, the **scrap sits on the bench**. Look at it and press **E** to take it back (this cancels), on the same day only.
- **Move this station** (in the menu): it follows where you look. **R** rotates, **E** or a click places it, **Tab** cancels. The position is saved.
- If the bundle file is missing, the mod falls back to the grey placeholders.

**Debug shortcuts** (host only; switched on in the HomeBase-dev config under `[Debug] Commands = true`). Press **/** to open chat and type one of these:
| Command | Does |
|---|---|
| `crd test` | Puts a Hairdryer, Stop sign, Metal sheet and Yield sign in the ship, then flies to the Company and lands (start from orbit) |
| `crd scrap` | Only the test scrap |
| `crd company` | Only fly to the Company and land |
| `crd finish` | Finishes all research in progress right now |
| `crd credits 1000` | Sets ship credits |
| `crd robot` | Adds another robot, in a random colour |
| `crd help` | Lists these |

Quick 0.2 checks:
1. Land at the Company. Is the robot standing behind a narrow metal cart, facing it, with the right textures?
2. Open the menu: does it wave? Close it: does it go back to sleep?
3. Start a project with scrap: does the scrap appear on the cart and the robot start working? Look at the scrap and press E: does the real scrap reappear and the research cancel?
4. Move the station, leave, come back: is it where you put it?

# Version 0.1 notes

**Built:** 2026-11-27. It's installed in the `HomeBase-dev` profile at `BepInEx\plugins\CompanyRnD\CompanyRnD.dll`. Rebuild with `dotnet build -c Release` in `src\CompanyRnD`; each build copies itself into the profile.

## What 0.1 has
- A **placeholder bench** (grey box) and a **placeholder robot** (capsule), placed a few metres from the Company's selling desk. They only appear while you're landed at the Company.
- **Look at the bench and press E** to open the menu. **Tab** or the Close button closes it.
- **Research:** hold scrap and pick a project. The scrap is used up. It finishes on the deadline (100% buying) day, either this quota's or the next one if you start on a deadline day. You can cancel until you leave the Company that day, and the scrap drops back at the bench.
- **Two pieces of gear:**
  - **Featherfall:** less fall damage. Input: Hairdryer, or anything tagged [air].
  - **Plating:** less damage taken. Inputs: Metal sheet, Stop sign, Yield sign, or anything tagged [metal].
  - Once researched, you buy them for yourself at the bench with ship credits. Each one lasts one moon at first.
  - Researching the same thing again improves the effect or the duration, with copies needed going 1, 2, 4….
- **Robot name:** random (like `DOG-523`) and can be renamed.
- **Saving:** one file per save slot. **Multiplayer:** the host decides; the host and clients both need the mod.
- **Config:** `BepInEx\config\user.companyrnd.cfg` (created on first launch). It covers what survives a firing, who may use the bench, the cost curve, prices, spoilers and extra tags for modded scrap.

## Not in 0.1 yet
- Robot and bench models (they need Unity)
- More robots and production
- The other gear, specimens, storage and shelves
- The bench screen (it uses a plain pop-up menu for now)
- Spawn tables and the codex

## Test steps
1. Start the `HomeBase-dev` profile. Host a **new** save.
2. Route to the Company (Gordion) and land. Is a grey box with a capsule near the selling desk? Can you reach it?
3. Look at it and press **E**. Does the menu open, with the mouse free and you unable to walk?
4. Rename the robot, then try **Random**.
5. Get a **Hairdryer**, **Metal sheet**, **Stop sign** or **Yield sign** (this may take a few moons). Hold it at the bench and start a project. Does the scrap vanish from your hand and a message pop up? Then press **Cancel**. Does the scrap fall back out at the bench?
6. Start the project again and play until the next deadline day. When you land at the Company on the deadline day, it should say the robot finished and the gear unlocked.
7. Buy the gear and take fall damage on the next moon. Is it lower?
8. Quit to the menu and reload the save. Is the progress still there?
9. If you can, have a friend join to check multiplayer.

## If something goes wrong
Send me `BepInEx\LogOutput.log` from the profile folder:
`%APPDATA%\Thunderstore Mod Manager\DataFolder\LethalCompany\profiles\HomeBase-dev\BepInEx\LogOutput.log`

It also lists every scrap item name in your game (search for "Scrap items in this game"), which lets me check the input names.
