---
title: Company Home Base: tech tree
by: claude
reviewed: no
date: 2026-11-27
---

# Tech tree: second draft (Claude's draft, rebuilt from the user's notes)

the user's review notes on the first draft are kept word for word in `notes/2026-11-27-user-tech-tree-notes.md`. Names and numbers here are still placeholders.

## Design goals (the user, 2026-11-27)
- **Finding a particular kind of scrap should be exciting.** Scrap shouldn't all come down to its credit value.
- **Some moons should be worth more than others** because of the research inputs they hold.

## How research works
- **No credit fee for research.** Giving up the scrap is the cost.
- Unlocked gear is bought from the terminal store with ship credits, as before.
THE USER NOTE: as opportunity cost, you should also be able to have the Research Robot produce researched items for free (just takes time, and occupies that robot instead of it being able to research something)
- **Research uses up its input.** That includes specimens, so there are no display tanks for them.
THE USER NOTE: There are display tanks for specimens, if you choose to display them INSTEAD of using them for research. Stuff like a giant cage for the bracken, or a tank for the flea, that sort of thing.
- **One scrap item can feed several projects.** When you hand it to the bench, you pick which project it goes to, and it's used up by that one.
THE USER NOTE: Also, two different items of scrap can feed the same project. This will make integrating modded scrap easier, so that modded runs don't have 99% useless scrap.
- **Vanilla scrap is a good input.** It makes sense for things like the remote or the air horn. New scrap is added where nothing in vanilla fits, or to give a moon something unique.
- **Research time:** 1–3 in-game days. A first unlock takes longer than an improvement.
THE USER NOTE: It should follow the cadence of time the users return to the company planet, so once at the end of each quota. Research projects should be measured in how many quotas they take: MOST only take one, but some huge late-game ones may take 2 or 3 (this is easier and makes sense once you have multiple research robots). Because you can only start new research projects when you're physically at the company moon, there's no point in having them end earlier.
- **Unlocks are crew-wide.**

## Robots (research slots)
- You start with **one robot**, which runs **one research project** at a time. Its name is TBD.
THE USER NOTE: Let the user define the name of their robot or pick from a random pool of names. Alpha-numeric plus grammar symbols, limited to 36 characters.
- **Broken robots** are new scrap: worn or palette-swapped versions of the bench robot, found on moons. You bring one home and **repair it as a research project**, and it then gives you **one more research slot**.
- There will be a cap on the number of robots, maybe 4. To decide in playtesting.
THE USER NOTE: No cap on the number of robots. It's okay if this mod ends up unbalanced in VERY late game.

## Items: name, effect, duration
Every piece of gear has a **name**, an **effect** and a **duration**.

**Duration ladder** (the user's tiers):
| Duration | Meaning |
|---|---|
| One use | Used once. |
| Limited uses | A few charges, for example 3. |
| One moon | Passive for the whole of one moon visit; it doesn't need activating. |
| One quota | From when you turn it on until your next visit to the Company moon. |
| Multi-quota | The top tier; lasts several quotas. |
THE USER NOTE: One moon and up can still apply to activated items, it just means the item has some kind of cooldown but can be activated as often as you like while off cooldown.

**Improving an item.** The first research on an item unlocks it. **Each later research of a matching input** lets you choose one of two improvements:
- **Effect +1**, such as brighter night vision or a quieter walk, up to level III.
THE USER NOTE: The maximum level depends per-effect. There's no universal cap, and some may have no cap at all. (Again, going back to the philosophy that it's okay for very-late game to be unbalanced.)
- **Duration +1**, the next step on the ladder.
THE USER NOTE: Multi-quota can be improved as many times as you like, but we should make it take exponentially increasing amounts of scrap each time. So one scrap doesn't always move you up on the effect/duration ladder, sometimes you might need two or four or even more copies of the same scrap.

This gives a lasting reason to hunt for the same scrap again.

**Decided (the user, 2026-11-27):** a longer duration **replaces** the old version in the store, so only the best duration you've unlocked is sold.

Not every item fits every duration. Each item below lists the range it can reach.

## Gear list
Inputs: (v) = vanilla scrap or enemy, (new) = new scrap the mod adds. Where an item lists more than one input, any of them works.

### Senses and survival
These are timed effects, so they belong in this mod even though plain permanent stat upgrades don't.
| Gear | Effect | Durations | Inputs |
|---|---|---|---|
| **Hushed Steps** | Enemies hear you from less far away. | One moon → multi-quota | Whoopie cushion (v), Toilet paper (v) |
| **Low Profile** | Enemies see you from less far away. | One moon → multi-quota | Comedy mask (v), Tragedy mask (v) |
| **Featherfall** | Less fall damage; at level III, none. | One use → multi-quota | Hairdryer (v), Cracked jetpack thruster (new) |
| **Fog Vision** | See further in fog. | One moon → multi-quota | Magnifying glass (v) |
| **Headlamp** | A hands-free light that's always on. Doesn't use an inventory slot. | One moon → multi-quota | Fancy lamp (v) |
| **LIDAR Pulse** | Press to briefly outline the walls and rooms around you. | Limited uses → multi-quota | Laser pointer (v) |
| **Float Vest** | Better buoyancy and swimming in water. | One moon → multi-quota | Rubber ducky (v) |
| **Plating** | Less damage taken from everything. | One moon → multi-quota | Metal sheet (v), Stop sign (v), Yield sign (v) |
| **Wayfinder** | A Skyrim-style compass bar at the top of the screen, pointing to the main entrance and fire exits. | One moon → multi-quota | Steering wheel (v) |

### Getting out
| Gear | Effect | Durations | Inputs |
|---|---|---|---|
| **Recall Beacon** | Teleports you back to the ship, but you **drop everything you're carrying**. Takes a short moment to activate. | One use → limited uses | Broken teleporter core (new) |
| **Recall Beacon II** | The same, but you **keep your items**. Needs Recall Beacon researched first. | One use → limited uses | Broken teleporter core (new) ×2 |
| **Relay Beacon** | Drop it, then teleport back *to it* once. | One use → limited uses | Broken teleporter core (new) + Recall Beacon researched |

### Tools and tricks
| Gear | Effect | Durations | Inputs |
|---|---|---|---|
| **Scare Horn** | A loud blast that makes nearby enemies flee. | One use → limited uses | Air horn (v), Clown horn (v) |
| **Trap Jammer** | Shuts off nearby turrets and mines for a few seconds. | Limited uses | Remote (v) |
| **Stim Shot** | Full stamina and a short sprint boost. | One use → limited uses | Flask (v), Chemical jug (v) |
| **Flare Pack** | A throwable light that also shows on the ship's radar map. | Limited uses | Old phone (v) |
| **Specimen Jar** | Collects specimens; needed for every specimen project. | Reusable | Jar of pickles (v) |
THE USER NOTE: Redo the duration-- stuff like the trap jammer should be able to be multi-quota, it just has a cooldown. Maybe the cooldown is a third category which can also be improved with further research?

### Weapons
| Gear | Effect | Inputs |
|---|---|---|
| **Breaching Hammer** | A slower, heavier shovel that can break locked doors. | Large axle (v), Big bolt (v) |
| **Turret SMG** | The robot reprograms a turret you brought back into a carryable gun. Each shot does little damage, but it makes most enemies **flee**. | Turret (v, picked up from a moon) |
| **Portable Mine** | Mines you can pick up, carry and place. Enemies set them off too: the mod adds this unless a mod that already does it is installed. | Landmine (v, picked up from a moon) |
| **Company Shotgun** | A store-bought shotgun with a bigger tube. The store sells shells. | Nutcracker's shotgun (v) |
| **Arc Rifle** | A ranged electric weapon that stuns, and kills small enemies. | Apparatus (v) |
THE USER NOTE: also add a grenade research project based off the mine.

Weapons get effect improvements (damage, battery, ammo) rather than duration improvements.

### Specimens (all need the Specimen Jar)
- **Alive or dead both count, with the same value** (decided by the user, 2026-11-27). For a few creatures, like the snare flea and the Bracken, a live catch is harder; it's simply a different way to get the specimen.
- **Compatibility:** with mods that make every enemy killable, any enemy that dies can leave a body you can collect.

| Specimen | Unlocks |
|---|---|
| Hoarding bug | **Hoarder Satchel**: holds one extra item until you're back at the ship |
| Spore lizard | **Spore Bomb**: a cloud in which enemies lose track of you |
| Hygrodere | **Slime Trap**: a sticky puddle that slows enemies |
| Snare flea | **Ceiling Hook**: a short grapple up to ledges and ceilings |
| Bracken | **Shade Cloak**: enemies can't see you for a short time |
| Coil-head | **Stasis Mine**: freezes the first enemy that steps on it |
| Jester | **Music Box Decoy**: plays a tune that draws enemies to it |

Earth Leviathan, Forest Keeper, Old Bird and Eyeless dog are too big to collect. They could drop trophy scrap for display later.

## Base cosmetics
- **Stackable shelves**: bought from the store and placed around the Company moon, to store and display items.
- **Ship decorations** can be stored and placed at the Company too (see PLAN.md, phase 5).

## Moon identity
- Vanilla scrap already spawns differently on each moon, so some inputs are naturally commoner on some moons.
- Each new scrap item (teleporter core, jetpack thruster, broken robots) gets a **home moon** or two where it's commonest.
- To do: build a moon-by-input table from the game's actual spawn tables once the project can read them.
THE USER NOTE: The spawn tables should also be readable in-game somewhere.

## Open points
- **Possible overlap with Lategame Upgrades:** it has its own night-vision and fall-damage upgrades. Ours are timed consumables, so having both installed would work, but the two would stack.
THE USER NOTE: That's fine. It's inevitable that there will be some overlap, and that's okay.
- The exact numbers, effect levels and prices are left for playtesting.
