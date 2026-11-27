---
title: Company Home Base: tech tree
by: claude
reviewed: no
date: 2026-11-27
---

# Tech tree: third draft (Claude's draft, rebuilt from the user's notes)

the user's notes are kept word for word in `notes/`:
- `2026-11-27-user-tech-tree-notes.md` (first round)
- `2026-11-27b-user-tech-tree-notes.md` (second round)

Names and numbers are placeholders. **Open questions are at the bottom.** Each one has an `ANSWER:` line for you to fill in. How to grab 3D models is in `MODELS.md`.

## Design goals (the user, 2026-11-27)
- **Finding a particular kind of scrap should be exciting.** Scrap shouldn't all come down to its credit value.
- **Some moons should be worth more than others** because of the research inputs they hold.
- **Modded runs shouldn't be 99% useless scrap.** Modded scrap needs to plug into research easily.
- **It's fine for the very late game to be unbalanced.** Nothing needs a hard cap just for balance.

## Research
- **No credit fee.** Giving up the scrap is the cost.
- **Research uses up its input.** The one exception is a specimen you choose to put on display instead (see Specimens).
- **Many-to-many inputs:**
  - One scrap item can feed several projects. You pick one, and the scrap is used up by it.
  - Several different scrap items can feed the same project.
  - Inputs are grouped by **tag** (for example "metal", "noisy", "optics"), and projects ask for a tag or a specific item. Modded scrap joins research by being given a tag (see questions R7–R8).
- **Time is counted in quotas, not days.** You can only start or collect research while you're physically at the Company moon. Most projects take **one quota**, and big late-game ones take **2–3 quotas**. A project started at the Company is done by your next visit at the earliest.
- **Unlocks are crew-wide.**

## Robots
- You start with **one robot**. A robot does **one job at a time**: either **research** or **production**.
- **Production:** a robot can build any gear you've already researched, **for free**. It costs time, and the robot can't research while it's building. This is the alternative to paying credits in the store.
- **Naming:** you type a name or pick one at random from a pool. Names can use letters, numbers and punctuation, **up to 36 characters**.
- **Broken robots** are new scrap: palette-swapped versions of the bench robot. You **repair one as a research project** and it becomes another robot.
- **No cap** on how many robots you can have.

## Gear: name, effect, duration, cooldown
Each piece of gear has up to **three things you can improve** by researching its inputs again:

| Track | What it does | Applies to |
|---|---|---|
| **Effect** | How strong it is, such as a quieter walk or more damage | All gear. The maximum is set per item, and some items have **no maximum**. |
| **Duration** | How long you keep it, on the ladder below | Gear that isn't a weapon or tool |
| **Cooldown** | How soon an activated item can be used again | Gear you activate, once it reaches one moon or higher |

**Duration ladder**
| Step | Meaning |
|---|---|
| One use | Used once and gone. |
| Limited uses | A few charges. |
| One moon | Lasts one moon visit. Passive items are just on. Activated items can be used as often as their cooldown allows. |
| One quota | Lasts from when you turn it on until your next visit to the Company. |
| Multi-quota | Lasts several quotas. **It can be improved any number of times**, each step adding more quotas. |

- **A longer duration replaces the old version** in the store (decided by the user, 2026-11-27).
- **Improvements get more expensive.** Each step needs more copies of the scrap than the last, for example 1, 2, 4, 8 and so on. Not every step moves with a single item (see question L1).

## Gear list
Inputs: (v) = vanilla, (new) = new scrap the mod adds. Several inputs means any of them works. A tag in [brackets] means any scrap with that tag works.

### Senses and survival (passive)
| Gear | Effect | Inputs |
|---|---|---|
| **Hushed Steps** | Enemies hear you from less far away | Whoopie cushion (v), Toilet paper (v), [soft] |
| **Low Profile** | Enemies see you from less far away | Comedy mask (v), Tragedy mask (v), [disguise] |
| **Featherfall** | Less fall damage, down to none | Hairdryer (v), Cracked jetpack thruster (new), [air] |
| **Fog Vision** | See further in fog | Magnifying glass (v), [optics] |
| **Headlamp** | Hands-free light that's always on, with no inventory slot used | Fancy lamp (v), [light] |
| **Float Vest** | Better buoyancy and swimming | Rubber ducky (v), [floaty] |
| **Plating** | Less damage taken | Metal sheet (v), Stop sign (v), Yield sign (v), [metal] |
| **Wayfinder** | A compass bar at the top of the screen showing the main entrance and fire exits | Steering wheel (v), [navigation] |

### Activated tools (effect, duration and cooldown)
| Gear | Effect | Inputs |
|---|---|---|
| **LIDAR Pulse** | Briefly outlines the walls and rooms around you | Laser pointer (v), [optics] |
| **Scare Horn** | A blast that makes nearby enemies flee | Air horn (v), Clown horn (v), [noisy] |
| **Trap Jammer** | Shuts off nearby turrets and mines for a few seconds | Remote (v), [electronic] |
| **Stim Shot** | Full stamina and a short sprint boost | Flask (v), Chemical jug (v), [chemical] |
| **Flare Pack** | A throwable light that shows on the ship's radar map | Old phone (v), [light] |
| **Recall Beacon** | Teleports you to the ship; you **drop what you're carrying** | Broken teleporter core (new) |
| **Recall Beacon II** | The same, but you **keep your items**. Needs Recall Beacon first. | Broken teleporter core (new) ×2 |
| **Relay Beacon** | Drop it, then teleport back to it | Broken teleporter core (new) + Recall Beacon |

### Tools (reusable; improve effect only)
| Gear | Effect | Inputs |
|---|---|---|
| **Specimen Jar** | Collects specimens; needed for every specimen project | Jar of pickles (v) |

### Weapons (improve effect only: damage, ammo, battery)
| Gear | Effect | Inputs |
|---|---|---|
| **Breaching Hammer** | A slower, heavier shovel that breaks locked doors | Large axle (v), Big bolt (v), [metal] |
| **Turret SMG** | A reprogrammed turret that does low damage per shot but makes most enemies flee | Turret (v, picked up on a moon) |
| **Portable Mine** | Mines you can carry and place; enemies set them off too | Landmine (v, picked up on a moon) |
| **Grenade** | A thrown explosive, researched from the mine. Needs Portable Mine first. | Landmine (v) |
| **Company Shotgun** | A store shotgun with a bigger tube; the store sells shells | Nutcracker's shotgun (v) |
| **Arc Rifle** | A ranged electric weapon that stuns, and kills small enemies | Apparatus (v) |

### Specimens (all need the Specimen Jar)
- **Alive or dead count the same** (decided by the user, 2026-11-27).
- Works with mods that make every enemy killable, so any enemy that dies can leave a body to collect.
- **Display instead of research:** you can put a specimen on display at the base, for example the Bracken in a giant cage or the snare flea in a tank. A specimen on display is not researched.

| Specimen | Research unlocks | Display |
|---|---|---|
| Hoarding bug | **Hoarder Satchel**: holds one extra item until you're back at the ship | Terrarium |
| Spore lizard | **Spore Bomb**: a cloud in which enemies lose track of you | Terrarium |
| Hygrodere | **Slime Trap**: a sticky puddle that slows enemies | Sealed tank |
| Snare flea | **Ceiling Hook**: a short grapple up to ledges and ceilings | Tall tank |
| Bracken | **Shade Cloak**: enemies can't see you for a short time | Giant cage |
| Coil-head | **Stasis Mine**: freezes the first enemy that steps on it | Restraint frame |
| Jester | **Music Box Decoy**: plays a tune that draws enemies to it | Giant cage |

Earth Leviathan, Forest Keeper, Old Bird and Eyeless dog are too big to collect.

## Base
- **Stackable shelves:** bought in the store and placed around the Company moon, to store and display items.
- **Specimen displays** (see above).
- **Ship decorations** can be stored and placed at the Company (PLAN.md, phase 5).

## Information in-game
- **Spawn tables you can read in-game:** a terminal page listing which moons each research input turns up on, and how often.
- Moon identity: each new scrap item (teleporter core, jetpack thruster, broken robots) gets a **home moon** or two.

## Possible overlap
- Lategame Upgrades has its own night-vision and fall-damage upgrades. Ours would stack with them (question X1).

---

# Open questions for the user
Write your answer after each `ANSWER:`. My suggestion is in *italics* where I have one. Anything you leave blank, I'll take my suggestion.

## Research and time
- **R1.** When exactly does a project finish? *Suggestion: when you land at the Company after the set number of quotas, so the robot greets you with it.*
  ANSWER:
- **R2.** What happens to research in progress if you get fired? *Suggestion: it follows the "upgrades" setting in the config.*
  ANSWER:
- **R3.** Can you cancel a project? If so, do you get the scrap back? *Suggestion: yes, and you get it back, since it hasn't been used yet.*
  ANSWER:
- **R4.** Can one robot have a queue of projects, or only one project at a time? *Suggestion: one at a time, so more robots matter.*
  ANSWER:
- **R5.** Should some projects need **several different** inputs at once (Relay Beacon = teleporter core + something)? *Suggestion: yes for late-game projects only.*
  ANSWER:
- **R6.** Should scrap value matter? Would a 150-credit gold bar count as more than a 20-credit one? *Suggestion: no, only the item type, so the trade-off is clear.*
  ANSWER:
- **R7.** How does modded scrap get its tags? Options: (a) a config file listing item → tags; (b) automatic guesses from item names ("lamp" → light); (c) one catch-all project, "Salvage", that accepts any untagged scrap. *Suggestion: all three: automatic guesses, a config to fix them, and Salvage for the rest.*
  ANSWER:
- **R8.** If Salvage exists, what does it give? *Suggestion: progress toward a random unlocked item's next improvement.*
  ANSWER:

## Levels and costs
- **L1.** What should the scrap cost curve be? *Suggestion: improvement step n needs 2^(n−1) copies (1, 2, 4, 8…), counted separately for each track.*
  ANSWER:
- **L2.** How many quotas does each multi-quota step add? *Suggestion: +1 quota per step.*
  ANSWER:
- **L3.** Should cooldown have a floor, such as never below 10 seconds? *Suggestion: no floor, since late-game imbalance is fine.*
  ANSWER:
- **L4.** Do you pick Effect, Duration or Cooldown when you start the project, or bank the research and spend it later? *Suggestion: pick at the start, which is simpler and clearer.*
  ANSWER:
- **L5.** Can the Recall Beacons climb to cooldown-based multi-quota, so they're reusable all run? *Suggestion: yes, but with a long minimum cooldown.*
  ANSWER:
- **L6.** Do multi-quota items run out while you're not playing, or only as quotas pass? *Suggestion: only as quotas pass.*
  ANSWER:
- **L7.** Is each player's copy of a duration item separate, or is it a crew-wide effect? Example: one person buys Fog Vision. Does everyone get it, or only whoever holds or activates it? *Suggestion: per player, bought per person.*
  ANSWER:

## Production
- **P1.** How many items does a robot build per quota? *Suggestion: it varies by item: 5 for one-use items, 1 for weapons.*
  ANSWER:
- **P2.** Where do built items appear? *Suggestion: on the shelf next to the bench at the Company.*
  ANSWER:
- **P3.** Can a robot keep repeating a production job every quota without you resetting it? *Suggestion: yes, a "repeat" setting.*
  ANSWER:

## Robots
- **B1.** Do robots move around the base (walk, idle animations) or stay at their benches? *Suggestion: stay at benches first, wander later.*
  ANSWER:
- **B2.** Do the palette-swapped robots differ in any way, such as being faster at one kind of project? *Suggestion: looks only, at first.*
  ANSWER:
- **B3.** How long does repairing a broken robot take? *Suggestion: one quota.*
  ANSWER:
- **B4.** Can robots be damaged or lost (for example if a monster reaches the Company)? *Suggestion: no.*
  ANSWER:
- **B5.** Should I draft the random name pool? Any themes? *Suggestion: yes, a mix of cosy and Company-corporate names.*
  ANSWER:
- **B6.** What does the robot look like? Small and cute, or industrial? (This affects the Sketchfab search; see MODELS.md.)
  ANSWER:

## Specimens and displays
- **S1.** How do you carry big specimens like the Bracken or the Jester? *Suggestion: a heavy, two-handed body or crate, like the vanilla apparatus.*
  ANSWER:
- **S2.** Live capture: is the Specimen Jar used on a stunned enemy, or do you need a separate trap for big ones? *Suggestion: jar for small enemies, a researched Capture Cage for big ones.*
  ANSWER:
- **S3.** Without a kill-anything mod, how do you get a Coil-head or Jester specimen in the vanilla game? *Suggestion: a live capture only, using the Capture Cage.*
  ANSWER:
- **S4.** Are displays bought, researched or free? *Suggestion: bought in the store once you've captured that creature.*
  ANSWER:
- **S5.** Are displayed live specimens animated (moving in the tank) or frozen? *Suggestion: animated where that's easy, frozen where it's not.*
  ANSWER:
- **S6.** Can you take a specimen off display later and research it? *Suggestion: yes.*
  ANSWER:
- **S7.** Should a full display collection give anything, or is it just for looks? *Suggestion: looks only, plus a terminal "collection" page.*
  ANSWER:

## Base
- **K1.** Where at the Company does the base go: inside the existing building, outside on the platform, or a new annex area? *Suggestion: a new annex, added onto the existing building.*
  ANSWER:
- **K2.** Shelves: how high can they stack, and how many items fit on each? *Suggestion: up to 3 high, 4 items per shelf.*
  ANSWER:
- **K3.** Anything else to buy for the base (lights, rugs, signs)?
  ANSWER:

## Info and interface
- **I1.** Should the spawn table show every input from the start, or only items you've found at least once? *Suggestion: only found items, so discovering them is part of the fun.*
  ANSWER:
- **I2.** Should there be a research **codex** with a short description and some lore for each item?
  ANSWER:
- **I3.** Is research run from the ship terminal, a screen at the bench, or both? *Suggestion: both. The terminal can read anywhere, but starting a project needs you at the bench.*
  ANSWER:

## Multiplayer
- **M1.** Who can start, cancel or rename things: anyone, or the host only? *Suggestion: anyone.*
  ANSWER:

## Weapons
- **W1.** Is the Grenade a frag (damage) or a flashbang-style stun? Could it be both, as two projects?
  ANSWER:
- **W2.** Where does Turret SMG ammo come from: a battery, store ammo, or none? *Suggestion: a rechargeable battery.*
  ANSWER:

## Release
- **X1.** With Lategame Upgrades installed, should our similar items stack with it, or switch off? *Suggestion: stack.*
  ANSWER:
- **X2.** Is this for you and friends only, or to publish on Thunderstore? This decides which model licences we can use (see MODELS.md).
  ANSWER:
- **X3.** What should the mod be called?
  ANSWER:
