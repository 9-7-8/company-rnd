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
- **Research uses up its input.** That includes specimens, so there are no display tanks for them.
- **One scrap item can feed several projects.** When you hand it to the bench, you pick which project it goes to, and it's used up by that one.
- **Vanilla scrap is a good input.** It makes sense for things like the remote or the air horn. New scrap is added where nothing in vanilla fits, or to give a moon something unique.
- **Research time:** 1–3 in-game days. A first unlock takes longer than an improvement.
- **Unlocks are crew-wide.**

## Robots (research slots)
- You start with **one robot**, which runs **one research project** at a time. Its name is TBD.
- **Broken robots** are new scrap: worn or palette-swapped versions of the bench robot, found on moons. You bring one home and **repair it as a research project**, and it then gives you **one more research slot**.
- There will be a cap on the number of robots, maybe 4. To decide in playtesting.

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

**Improving an item.** The first research on an item unlocks it. **Each later research of a matching input** lets you choose one of two improvements:
- **Effect +1**, such as brighter night vision or a quieter walk, up to level III.
- **Duration +1**, the next step on the ladder.

This gives a lasting reason to hunt for the same scrap again.

*My reading, to confirm:* each duration you unlock becomes **its own store item at its own price**, and the old one stays on sale. You might then have Fog Vision (one moon) for 20 and Fog Vision (one quota) for 90. An effect improvement applies to every duration version of that item.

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

### Weapons
| Gear | Effect | Inputs |
|---|---|---|
| **Breaching Hammer** | A slower, heavier shovel that can break locked doors. | Large axle (v), Big bolt (v) |
| **Turret SMG** | The robot reprograms a turret you brought back into a carryable gun. Each shot does little damage, but it makes most enemies **flee**. | Turret (v, picked up from a moon) |
| **Portable Mine** | Mines you can pick up, carry and place. Enemies set them off too: the mod adds this unless a mod that already does it is installed. | Landmine (v, picked up from a moon) |
| **Company Shotgun** | A store-bought shotgun with a bigger tube. The store sells shells. | Nutcracker's shotgun (v) |
| **Arc Rifle** | A ranged electric weapon that stuns, and kills small enemies. | Apparatus (v) |

Weapons get effect improvements (damage, battery, ammo) rather than duration improvements.

### Specimens (all need the Specimen Jar)
- **Alive or dead both count** for most creatures. For a few, like the snare flea and the Bracken, a live catch is harder than a dead one, so a live specimen gives a better result. *My reading:* it unlocks the item or improves it by 2 instead of 1.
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

## Open points
- **Possible overlap with Lategame Upgrades:** it has its own night-vision and fall-damage upgrades. Ours are timed consumables, so having both installed would work, but the two would stack.
- The exact numbers, effect levels and prices are left for playtesting.
