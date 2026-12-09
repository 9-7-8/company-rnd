# Research

> **Spoilers:** this page explains how everything works.

**Item pages:** [Broken robot](Item-Broken-robot.md), [Broken teleporter core](Item-Broken-teleporter-core.md), [Cracked jetpack thruster](Item-Cracked-jetpack-thruster.md).

## The rules
![A research bench from above](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/bench-above.jpg)

*Bench: [Metal Table](https://sketchfab.com/3d-models/metal-table-fbx-1k-10mb-f14cee677b8449dabb1b3cdd887afed1) by Combinators. Robot: [Robot M.A.N.U.L.](https://sketchfab.com/3d-models/robot-manul-9e95bc80bfa643d8b890cfa4f83e8b3d) by Andrei Milin. Both are [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), and were changed for this mod.*

- Each robot does one job at a time: researching **or** making gear.
- A bench takes one item for each project. Each finished project counts as **one piece**.
- As well as scrap, you can use any other item a recipe accepts, such as vanilla gear or Ammo.
- You can't research players' bodies, kits, usable gear or battery guns. You can't research Breaching Hammers, Frag Grenades or Portable Mines either.
- A (stock) item doesn't count as the normal item. Its name can still give it a tag, though.
- The host's game decides whether each project is allowed.

## When it finishes
Research finishes on the **deadline day**. That's the day the Company pays 100%.

| When you start | When it finishes |
|---|---|
| Before the deadline day | This quota's deadline day |
| On the deadline day | The **next** quota's deadline day |

The host's game checks every 2 seconds, so research finishes when the deadline day starts. You don't have to be at the Company.

**Finished research waits at its robot.** Walk up to the robot at the Company and press **E** to confirm it (`Confirm research : [E]`). Anyone can confirm it. The result is applied then, the robot celebrates, and it's free for a new job. Until then, the robot waves now and then, and it can't start anything else. When the ship lands at the Company with a finished research waiting, a tip says which robot has it. Robots making gear don't wait: their gear goes straight onto the bench. On the terminal, the robot's research line says *finished, waiting for you at the Company to confirm it*.

If the crew is fired before a finished research is confirmed, it counts as research in progress, and `ResearchInProgress` decides what happens. See [What you keep and lose](What-You-Keep-and-Lose.md).

You can switch project or take the item back until the ship leaves **that day**. After that, it's locked in. An item you take back is a new copy with the same scrap value. Its battery charge and anything else it had saved aren't kept.

## What you can improve
| Path | What the bench calls it | What it does |
|---|---|---|
| Unlock | Unlock | Makes new gear available. It always takes one piece. |
| Effect | Stronger | Makes it more powerful. Battery guns say *more damage*, but only the Arc Rifle gains damage. |
| Duration | Lasts longer, more uses or holds more shells | Depends on the item |
| Yield | More at a time | Each level gives one more per purchase and one more per production run |
| Cooldown | Recharges faster, faster or more shots per charge | Depends on the item |

Vanilla items don't need unlocking. Robot repair has no levels, so you can do it with every Broken robot you find.

## How costs grow
Each path keeps its own count. Step *n* takes **2^(n-1)** pieces by default:

| Step | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 | 11 |
|---|---|---|---|---|---|---|---|---|---|---|---|
| Pieces for this step | 1 | 2 | 4 | 8 | 16 | 32 | 64 | 128 | 256 | 512 | 1024 |
| Total so far | 1 | 3 | 7 | 15 | 31 | 63 | 127 | 255 | 511 | 1023 | 2047 |

- Step 1 of **effect** takes you from level 1 to level 2. On the other paths, it takes you from level 0 to level 1.
- **Any item that feeds the gear counts.** The pieces don't have to match. You can spread them over several benches and quotas.
- The host can change the 2. Costs are rounded to whole pieces, from 1 to 1,000,000 per step. See [Settings](Settings.md).

### Limits
Most effect paths have no limit. These do:

| Path | Limit |
|---|---|
| Featherfall effect | Level 5 |
| Wayfinder effect | Level 3 |
| Recall Beacon and Relay Beacon effect | Level 2 |
| Breaching Hammer, Portable Mine, Company Shotgun and Turret SMG effect | There's nothing to improve |
| Usable gear duration | Unlimited uses after 11 steps |
| Usable gear cooldown | Stops when the wait reaches 1 second |

Yield, vanilla upgrades and shots per charge have no limit.

### Don't use two benches for one last piece
The mod checks unlocks and limits when a project **starts**, not when it finishes. Two benches can both research the same unlock. They can also both research the last piece of a path with a limit. The second piece is used up for nothing, so use one bench for these.

## Some gear needs other gear first
| Gear | Unlock this first |
|---|---|
| Relay Beacon | Recall Beacon |
| Frag Grenade | Portable Mine |
| Shrink Ray | Arc Rifle |
| Freeze Ray | Arc Rifle |

If the host turns off the gear you need first, the mod skips that requirement.

## Kinds of scrap (tags)
Recipes accept items by **name** and by **tag**. A tag is a kind of scrap. An item can have several tags, or none.

| Tag | What it researches |
|---|---|
| `air` | Featherfall |
| `blade` | Kitchen knife upgrades |
| `chemical` | Stim Shot, Freeze Ray |
| `climbing` | Extension ladder upgrades |
| `digging` | Shovel upgrades |
| `disguise` | Low Profile |
| `electronic` | Trap Jammer, Turret SMG |
| `engine` | Jetpack upgrades |
| `explosive` | Portable Mine, Frag Grenade |
| `floaty` | Float Vest |
| `garden` | Weed killer upgrades |
| `gun` | Shotgun upgrades |
| `light` | Headlamp, Flare Pack |
| `lighting` | Flashlight upgrades, Pro-flashlight upgrades |
| `lock` | Lockpicker upgrades |
| `medicine` | TZP-Inhalant upgrades |
| `metal` | Plating, Breaching Hammer |
| `music` | Boombox upgrades |
| `navigation` | Wayfinder |
| `noisy` | Scare Horn |
| `optics` | Fog Vision, LIDAR Pulse, Shrink Ray |
| `paint` | Spray paint upgrades |
| `precious` | Zap gun upgrades |
| `signal` | Radar-booster upgrades |
| `soft` | Hushed Steps |
| `speech` | Walkie-talkie upgrades |
| `thrown` | Stun grenade upgrades |

Vanilla items can have tags too. The mod guesses them from each item's name, and some guesses are surprising. A *Fancy lamp* counts as `air` because its name contains "fan". [Scrap list](Scrap-List.md) shows every result.

## Projects that never run out
Every piece of scrap feeds at least one project that never runs out, unless the settings have turned them all off. These projects are:
- robot repair
- any vanilla upgrade path
- gear with no effect limit
- gear with a yield path
- battery guns, because they can always get more shots per charge

Gear that needs other gear first doesn't count. If scrap would otherwise have no such project, it also gets its closest vanilla match's uses. See [Other mods](Other-Mods.md).

## The even spread
When the game starts, the mod counts how many kinds of scrap feed each project. **No project may have more than twice the average.** A project with too many lets go of scrap that only fits it by a tag or a closest match, starting with scrap that has the most other projects. Scrap its recipe names is never taken away. If the scrap it lets go of is left with no project that never runs out, it gets the one with the least scrap. It's worked out the same way on every PC with the same mods, and the user's rule is that a few projects shouldn't get all the scrap.

- **The first time anyone researches a kind of scrap, its projects are fixed for that save.** Adding or removing mods later doesn't move it.
- **With no other mods, only Weed killer changes:** it no longer takes the Jar of pickles, Perfume bottle or Pill bottle, which still have other projects. Scrap mods can change more. The log says what moved, in a line starting `Scrap spread:`.
- The item pages and the [Scrap list](Scrap-List.md) show the spread with no other mods.

## Scrap this mod adds to moons
| Scrap | Spawn weight | Value before the game's multiplier | Item weight | Used for |
|---|---|---|---|---|
| Broken teleporter core | 12 | 100-220 | 1.1 | Recall Beacon and Relay Beacon ([Usable gear](Usable-Gear.md)) |
| Cracked jetpack thruster | 14 | 60-140 | 1.25 | Featherfall ([Passive upgrades](Wearable-Gear.md)) and Jetpack upgrades ([Upgrading vanilla items](Upgrading-Vanilla-Items.md)) |
| Broken robot | 8 | 120-220 | 1.45 (about 45 lb) | A new robot ([Robots](Robots.md)) |

- The mod adds all three to the scrap list for every moon. Moons that spawn scrap the usual way also get at least one Broken robot each time you land. See [Robots](Robots.md).
- **Spawn weight isn't a percentage.** An item's share is its weight divided by the total weight of all the scrap on that moon's list. It's worked out from the game's lists, so it changes from moon to moon. Type `RND MOONS` to see it. See [Terminal commands](Terminal-Commands.md).
- The game picks a random value, then applies its own scrap multiplier.
- *Item weight* is the game's own weight number, where 1 is weightless.

[Specimens](Specimens.md) and packed-up traps don't spawn as scrap. See [The Company base](The-Company-Base.md) for the traps.
