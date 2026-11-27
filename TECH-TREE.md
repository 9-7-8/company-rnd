---
title: Company Home Base: tech tree draft
by: claude
reviewed: no
date: 2026-11-27
---

# Tech tree: first draft (Claude's draft, for the user to cut and change)

All names, numbers and effects here are placeholders.

**How the tree works**
- Each node needs one **research input**, a scrap item or a captured specimen. The research **uses up** the input.
- Each node also has a **research fee** in credits and **research time** in days. Tier 1 takes 1 day, tier 2 takes 2 and tier 3 takes 3.
- Finishing research unlocks the gear in the terminal store at its **store price**. One-use items have to be bought again each time.
- Unlocks are crew-wide.
- Inputs marked **new** are custom scrap that the mod adds to the moons. The rest are vanilla scrap or vanilla enemies.

For scale, vanilla store prices: shovel 30, stun grenade 30, extension ladder 60, TZP 120, ship teleporter 375, zap gun 400, jetpack 900.

## Tier 0: built in
| Node | Effect |
|---|---|
| **Research Bench** at the Company, run by a small robot (name TBD, something like "Pip") | Takes one input at a time. It shows its queue and days left on the terminal (`research` command) and on a screen at the bench. |
THE USER NOTE: you should be able to find more broken-down versions of the robot (maybe just palette swaps) to bring home and fix up to be able to get more robots, who can research more things.

## Tier 1: utility and first weapons (1 day each)
| Input | Unlocks | Kind | Fee | Store price | Effect |
|---|---|---|---|---|---|
| **Broken teleporter core** (new, uncommon) | **Recall Beacon** | One-use | 80 | 70 | Teleports you back to the ship once. Has a short channel time, so it can't be used mid-hit. |
THE USER NOTE: one version at tier 1 which doesn't bring you back with your items, a second version which does bring you back with your versions but at a higher tier
| Jar of pickles | **Specimen Jar** | Reusable tool | 60 | 50 | Unlocks capturing: use on a stunned small creature to bottle it. Required for tier 2. |
| Flask or Chemical jug | **Stim Shot** | One-use | 60 | 25 | Instant full stamina and a 10-second sprint boost. |
| Large axle or Big bolt | **Breaching Hammer** | Weapon | 100 | 60 | A slower, heavier shovel that can break locked doors. |
| Old phone | **Flare Pack** (3 uses) | One-use | 50 | 20 | Throwable light that also shows on the ship's radar map. |
THE USER NOTE: maybe also something that temporarily negates fall damage?
THE USER NOTE: Also we should have tiers of consumable: 1 use, limited uses, 1 moon (affects one moon for the entire duration of the moon but doesn't need to be activated), 1 quota (lasts from the time you activate it until you next visit the company moon), x quota (the highest tier, can last multiple quotas)
THE USER NOTE: I'm thinking, each item has these qualities: name, effect, duration. So we can have several versions of the "fog vision" with different durations, and maybe each time you research an item, you get the ability to either improve its effect (like seeing even brighter in the dark) or its duration? So there's a reason to keep hunting for particular items of scrap.
THE USER NOTE: we definitely need upgrades for: decreasing "heard" detection distance by mobs, decreasing "seen" detection distance by mobs, decreasing fall damage, improving fog vision, improving night vision (maybe a LIDAR option as well as a sort of headlamp that's permanent?), decreasing fall damage, making them float better in water, decreasing overall damage taken, maybe a compass that points towards the enterance + fire exits (works along the top of your screen like skyrim)

## Tier 2: specimens (2 days each; needs the Specimen Jar)
| Input | Unlocks | Kind | Fee | Store price | Effect |
|---|---|---|---|---|---|
| Hoarding bug specimen | **Hoarder Satchel** | One-use | 150 | 60 | Holds one extra item until you return to the ship. |
| Spore lizard specimen | **Spore Bomb** | One-use | 150 | 40 | A spore cloud; enemies inside lose track of you. |
| Hygrodere sample | **Slime Trap** | One-use | 150 | 40 | A sticky puddle that slows enemies that walk through it. |
| Snare flea specimen | **Ceiling Hook** | Reusable | 200 | 120 | A short-range grapple up to ledges and ceilings. |
| Bracken specimen (hard: you have to stun it first) | **Shade Cloak** | One-use | 250 | 90 | 15 seconds in which enemies can't see you, or until you pick something up. |
| **Broken teleporter core** ×2, plus Recall Beacon researched | **Relay Beacon** | One-use | 200 | 120 | Drop it, then teleport back *to it* once. Good for deep runs. |
THE USER NOTE: I think that specimens for most should also work either alive OR dead, you don't HAVE to grab a live specimen. For some though, like the snare flea, catching them live might be harder than dead. Same with bracken. We need to interact with mods which are "kill anything" to allow the user to grab specimens from dead creatures, even if they're not usually killable.

## Tier 3: late game (3 days each)
| Input | Unlocks | Kind | Fee | Store price | Effect |
|---|---|---|---|---|---|
| Apparatus | **Arc Rifle** | Weapon | 400 | 450 | A ranged electric weapon that stuns, and kills small enemies. Battery powered. |
| Nutcracker's shotgun | **Company Shotgun** | Weapon | 350 | 300 | A store-bought shotgun with a 4-shell tube. The store sells shells. |
| **Coil-head spring** (new, drops when a coil-head is "defeated" by a stun or shutdown) | **Stasis Mine** | One-use | 400 | 150 | Freezes the first enemy that steps on it for 10 seconds. |
| Jester specimen (very hard: only while it's wound up) | **Music Box Decoy** | One-use | 450 | 120 | Plays a tune that draws enemies to it for 20 seconds. |
| **Cracked jetpack thruster** (new, rare) | **Emergency Lift** | One-use | 300 | 100 | One burst straight up, then a slow fall. |

## Not capturable (planned)
Earth Leviathan, Forest Keeper, Old Bird and Eyeless dog are too big, and turrets and mines aren't creatures. Big enemies could drop **trophy scrap** later for display at the base (Phase 5), not for research.
THE USER NOTE: you should be able to bring back a turret, and the robot can re-program it and it becomes a sub-machine gun you can carry, which does small damage per-shot but drives off (as in, they flee from shots) most enemies. Same with mines, you should be able to pick them up and bring them back with you. Mines likely will need the mod which causes mobs to set them off (or maybe we just add that functionality?) to really have use though.

## Questions for the user's review (my reading)
- Is a tier fee of about 1–2 quota-days' worth of profit right? It's meant to sting, but not too much.
THE USER NOTE: There should be no inherent credit fee for any of the research. Losing the scrap itself is degenerate to having a credit cost.
- Should vanilla items like the Jar of pickles be research inputs, or should every input be new scrap the mod adds? Vanilla inputs are faster to build. New ones feel more special.
THE USER NOTE: Vanilla items can be research inputs, and in fact stuff like the remote or air horn will make MORE sense being a research input.
- Should specimens from the research bench also go into display tanks, or are they all used up?
THE USER NOTE: All used up.

THE USER NOTE: We should also add a new cosmetic purchasable that's just stackable shelves that can be placed around the company area, where you can put items / display stuff in them.
THE USER NOTE: The goal here is to make finding individual kinds of scrap more exciting than just making all scrap degenerate to its credit amount. And to provide more of a reason to go to some moons over others.
THE USER NOTE: Also, scrap can be used for more than one kind of research project (as in, one scrap can have multiple uses). Each scrap can only be used for one of its possible uses though, as its consumed by the research.
