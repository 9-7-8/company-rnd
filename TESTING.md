---
title: Company R&D version 0.1 test run
by: claude
reviewed: no
date: 2026-11-27
---

# Testing version 0.1 (Claude's draft)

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
- **Config:** `BepInEx\config\isabel.companyrnd.cfg` (created on first launch). It covers what survives a firing, who may use the bench, the cost curve, prices, spoilers and extra tags for modded scrap.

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
