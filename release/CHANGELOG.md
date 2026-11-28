# Changelog

## 0.4.0 (not released yet)
- **Per-item settings for modpack makers.** The defaults play exactly as before.
  - Turn off any item the mod adds (gear, weapons, scrap, specimens, robot repair), or any vanilla item's upgrades. Research is kept in case you turn it back on.
  - For every upgrade path of every item, set how much each level gives (`Gain`, where 0 turns the path off) and how fast its scrap cost grows (`CostCurve`).
  - The host's settings apply to everyone in the lobby.
- **Fix:** switching projects with R could pick an upgrade that was already at its maximum.
- **Bench text:** if a step won't change anything by itself, the bench says how many steps the next change takes.

## 0.3.2 (2026-11-27)
- **Fix:** the Portable Mine had no scan node, so the game logged an error every time one appeared.
- **Tested by machine:** an automated in-game self-test now checks research, buying and making gear, robot repair, every weapon on a real enemy, the Specimen Jar, every gadget inside and outside the facility, the Relay and Recall Beacons, and that one-moon effects run out (47 checks, all passing).

## 0.3.1 (2026-11-27)
- **Store page:** rewritten for players. It says what the mod is (late-game progression: upgrade everything by hunting the right scrap), how it plays, and how it works with other mods.
- **Fix:** finishing a broken-robot repair could stop research from finishing that day (an error while the new robot was added). Found by the new automated self-test.
- **Settings file renamed** to `nine78.companyrnd.cfg`; your old settings are carried over automatically.

## 0.3.0 (2026-11-27): first public release
- **Research robots** at benches on the Company moon. Bring scrap home, put it on a bench, and research finishes on the next deadline day. You pick the project after placing the item, with R.
- **Research tracks:** stronger, lasts longer or more uses, more at a time, recharges faster. There's no cap; each step costs more copies of the item.
- **Passive gear:** Featherfall, Plating, Hushed Steps, Low Profile, Headlamp (H toggles it), Wayfinder, Fog Vision, Float Vest and Hoarding Exoskeleton.
- **Usable gear:** Recall Beacon, Relay Beacon, LIDAR Pulse, Trap Jammer, Scare Horn, Stim Shot and Flare Pack.
- **Weapons:** Breaching Hammer, Portable Mine (thrown), Frag Grenade, Company Shotgun, and the Turret SMG, Arc Rifle, Shrink Ray and Freeze Ray (the Freeze Ray chills, then freezes; frozen enemies take double damage).
- **Specimens:** the Specimen Jar, tissue samples from big creatures, and Spore Bomb, Slime Trap, Ceiling Hook, Shade Cloak, Stasis Mine and Music Box Decoy.
- **Upgrade paths for every piece of vanilla gear**, including the shovel, knife, flashlights, shotgun (more shells, more damage, faster reloads), zap gun, stun grenade and lockpicker.
- **The Company as a base:** items left there stay, ship furniture can be placed outside, the drop ship opens by itself, and broken robots found as scrap can be repaired into more robots.
- **164 robot colours**, plus your own.
- **Terminal pages:** `RND` (status, unlocked, items, moons, codex, collection).
- **Known rough edges:** the Turret SMG model may look see-through or sit at an odd angle. Most monster interactions were tested on the Company moon only.
