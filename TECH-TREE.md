---
title: Company Home Base: design spec
by: claude
reviewed: no
date: 2026-11-27
---

# Company R&D: design spec, fourth draft (Claude's draft, from the user's answers)

The user's notes and answers are kept word for word in `notes/`:
- `2026-11-27-user-tech-tree-notes.md`
- `2026-11-27b-user-tech-tree-notes.md`
- `2026-11-27c-user-answers.md` (answers to questions R1–X3)

Gear names and numbers are placeholders. Every **(config)** marks a setting in the config file. Some settings only apply after a restart.

Mod name: **Company R&D** (the user, 2026-11-27). It was renamed from "Late Game Research Projects" so it isn't mixed up with Lategame Upgrades.

## Design goals (the user, 2026-11-27)
- **Finding a particular kind of scrap should be exciting.** Scrap shouldn't all come down to its credit value.
- **Some moons should be worth more than others** because of the research inputs they hold.
- **Modded runs shouldn't be 99% useless scrap.**
- **Quotas should feel like meaningful checkpoints**, and the Company moon should have more to do.
- **It's fine for the very late game to be unbalanced.**

## Research
- **No credit fee.** Giving up the scrap is the cost. Research uses up its input.
- **Only the item type counts**, not its credit value (R6).
- **Many-to-many inputs** with tags:
  - One scrap can feed several projects, but goes to one.
  - Several scraps can feed one project.
  - Projects ask for a specific item or a tag such as [metal] or [optics].
- Some **late-game projects need several different inputs** at once (R5).
- **Timing (R1):** a project finishes on the **next 100% buying day**, which is the deadline day when the Company pays full price. That counts as one quota. A project started partway through a quota still finishes on **that quota's** deadline day (decided 2026-11-27). Coming back to the Company early doesn't speed anything up. Big late-game projects take 2–3 quotas.
- **Cancelling (R3):** allowed only until you leave the Company moon that day, by picking the scrap back up off the bench (see Robots). After that the project is locked in.
- **One project per robot**, with no queue (R4).
- **Getting fired (R2) (config):** in-progress research is **kept** by default. The other choices are *reset to just started* or *deleted*.
- **Unlocks are crew-wide.**
- **Interface (I3):** a **screen at the bench on the Company moon**, and it can **only** be used there. It does not run from the ship terminal.
- **Ship terminal (the user, 2026-11-27):** read-only `RND` pages listed under HELP: status, unlocked gear, and the scrap-to-research table (it follows the spoiler setting).
- **Menu-minimal (the user, 2026-11-27):** research starts by pressing **E** with scrap at an idle bench, and **R** cycles the project. The bench menu, styled like the game's terminal, is only for renaming, moving the station and having the robot make gear (buying moved to the terminal on 2026-11-28, below).

## Modded scrap (R7)
Modded scrap gets its tags in three ways, in order of priority:
1. **Data files from other mod authors.** A mod can ship a JSON file (format to be written) that lists its scrap and the tags or projects each item feeds. These files are picked up automatically.
2. **The player's config** can add or fix tags for any item.
3. **Automatic guesses** from item names (for example "lamp" → [light]), used only when nothing else covers the item.

There is **no Salvage catch-all** (R8). Scrap that nothing covers simply has no research use.

> **Replaced (the user, 2026-11-28, version 0.5.0):** **every** piece of scrap can be used in at least one research project. Modded scrap is matched to its closest match, and all vanilla gear has at least one piece of scrap connected to it, so nobody has to keep buying shovels to research shovels. Patches for popular scrap mods come between the config and the automatic guesses. There's still no separate "Salvage" project: unmatched scrap counts as the closest vanilla scrap.

## Robots
- You start with **one robot**. It does **one job at a time**: research **or** production.
- Robots **stay at their benches** (B1) and can't be hurt or lost (B4).
- **Bench layout (the user, 2026-11-27):** each robot stands at its own narrow bench, a 0.42 m wide cart, so many can stand side by side. While researching, **the input scrap rests on the bench** and the robot's hands touch it (the "Working" animation).
- **Cancelling by picking it up (the user, 2026-11-27):** on the day research starts, the scrap on the bench is the real item. **Picking it back up cancels the research.** Once you leave the Company that day it's **locked** to the bench (it can't be grabbed), and it's used up when research finishes. This replaces the cancel button and keeps R3's same-day rule.
- **Robot behaviour (the user, 2026-11-27):** an idle robot stares at the nearest player within about 25 m, expectantly. A working robot only looks up at someone close (about 6 m) in front of it, then goes back to its scrap. New robots line up to the first robot's left.
- **Benches are movable:** players can move and rotate a **robot and its bench together, as one unit** (look at it empty-handed: `Move : [B]`, like ship furniture), anywhere on the Company moon, like decorations. The positions are saved. *My reading:* Company moon only, since benches only work there.
- **Names:** each robot starts with a **random name**: three letters, a dash, three numbers, with at least one vowel and one consonant among the letters, and **Y counts as a consonant**. So `DOG-523` is fine and `FHG-523` isn't. Players can **rename** a robot to anything up to **36 characters**, using letters, numbers and punctuation.
- **Every moon has at least one broken robot** (the user, 2026-11-28, version 0.5.1), on every landing. Extra ones can still appear by chance.
  > **Changed (the user, 2026-12-05):** broken robots spawn **closer to the facility entrance**, so players are more likely to run into them and get the progression. *Claude's reading:* every broken robot on a moon (the guaranteed one and any the game spawns by chance) goes to one of the facility's own scrap spots **4 to 30 m along the walkable path** from the inside of an entrance (not in the doorway), picked at random from the nearest five. The guaranteed one goes by the **main entrance**; extra ones by the main entrance or a **fire exit**. Counts and values are unchanged.
- **Broken robots** are new scrap: palette swaps of the bench robot, **curled up into a ball** (the user, 2026-11-27; pose still to finish). The colour is **looks only** (B2). **Repairing one takes one quota** (B3) and gives you another robot.
- **No cap** on robots.
> **Changed (the user, 2026-11-28, version 0.5.1):** `CRD STORE` on the ship's terminal sells everything that's unique to this mod, and it comes by dropship. Robots don't sell anything; they only make things for free. A HUD element shows active effects and the seconds, moons or quotas left, with a key to hide it for now and config settings to hide it for good or change the key.
> *Claude's choices:* passive gear you buy comes as a kit you use, because the dropship can only bring items. Passive gear made by a robot still turns on when taken. (stock) copies moved to `CRD STORE` too. The default key is J.
- **Two ways to get gear (the user, 2026-11-27; buying replaced above):** *Buy* one with ship credits at the bench, or have a robot *Make* it for free (one per player per run, ready on the deadline day) and *Take* one that's ready.
- **Production:**
  - A robot builds gear you've already researched, for **free**; building just takes its time.
  - Built gear appears **on the shelf next to its bench** (P2).
  - Jobs **repeat every quota by default** (P3), so no robot sits forgotten.
- The user is choosing the robot model (B6).

## Gear tracks
Each piece of gear has up to four things you can improve by researching its inputs again. **You pick which track to improve when you start the project** (L4).

| Track | Normal gear | Guns |
|---|---|---|
| **Effect** | Strength, such as quieter steps | Damage |
| **Duration** | The ladder below | **Number of magazines you can carry** |
| **Cooldown** | Time before an activated item can be used again. **The minimum is 1 second** (L3), to stop spam bugs. | **Magazine size** |
| **Yield** | How many you get per purchase or production run (P1) | |

- **Yield** starts at **one per player** for one-use items: the number of players in the lobby when the dropship lands. Research raises it.
- **Maximum levels** are set per item, and some have none.
- **Cost curve (L1) (config):** step *n* needs 2^(n−1) copies of the scrap (1, 2, 4, 8…), counted separately for each track. To be tuned in play.

**Duration ladder**
| Step | Meaning |
|---|---|
| One use | Used once. |
| Limited uses | A few charges. |
| One moon | Lasts one moon visit. Activated items can be used again whenever their cooldown is up. |
| One quota | From when you turn it on until the next 100% buying day. |
| Multi-quota | **+1 quota per step** (L2), from 2 up to 10 quotas. |
| **Permanent** | The step after 10 quotas. |

- **A longer duration replaces the old version** in the store.
- Duration only counts down as quotas pass in the game, never in real time (L6, explained in my reply).
> **Added (the user, 2026-11-28, version 0.5.1):** for each upgrade where it makes sense, a setting makes it global (more like Lategame Upgrades) or individual (more like vanilla). *Claude's choices:* it's for the 9 passive upgrades, called `Scope`; Individual is the default. **Price (the user, 2026-11-28):** Global ones cost more, by a multiplier in the config. The default is n, the number of players in the lobby, counted whenever the ship moves (going into orbit or landing). *Claude's choices:* it's called `GlobalPriceMultiplier`, and it also takes a number or a number times n. The last count is saved with the game. A new save starts with whoever's in the lobby then. The rule below is still the default.
- **Gear belongs to whoever holds or uses it**, like a shovel or flashlight (L7). One person's Fog Vision is not the whole crew's.

> **Changed (the user, 2026-12-05, after the first friends session):** upgrades that aren't gear (the passive ones: Featherfall, Plating, Hushed Steps, Low Profile, Headlamp, Wayfinder, Fog Vision, Hoarding Exoskeleton, Float Vest) **apply permanently for the rest of the game once researched at the robot**, with no cost to turn them back on. The user's example: research Plating and the crew keeps its damage reduction for the rest of the game. Her reason (the user's words, paraphrased): research takes a whole quota and many crews don't get past quota 10, so the time invested is worth not paying again. Gear (items you carry) is unchanged.
> *Claude's reading:* it works for the **whole crew** (unlocks were already crew-wide), at the researched effect level, and improving the effect raises it for everyone. So passive upgrades have no duration track, aren't sold in `CRD STORE`, aren't made by robots, and the `Scope` and `GlobalPriceMultiplier` settings are gone (nothing is bought any more). This replaces the duration ladder, kits, `Scope` and the global price for passive upgrades above; the ladder still applies to usable gear (uses). Old saves: researched ones become permanent; kit effects already running keep counting until they run out.

## Gear list
Inputs: (v) = vanilla, (new) = new scrap the mod adds. A [tag] means any scrap with that tag.

### Senses and survival (passive)
| Gear | Effect | Inputs |
|---|---|---|
| **Hushed Steps** | Enemies hear you from less far away | Whoopie cushion (v), Toilet paper (v), [soft], big-creature samples |
| **Low Profile** | Enemies see you from less far away | Comedy mask (v), Tragedy mask (v), [disguise], big-creature samples |
| **Featherfall** | Less fall damage, down to none | Hairdryer (v), Cracked jetpack thruster (new), [air] |
| **Fog Vision** | See further in fog | Magnifying glass (v), [optics] |
| **Headlamp** | Hands-free light that's always on | Fancy lamp (v), [light] |
| **Float Vest** | Better buoyancy and swimming | Rubber ducky (v), [floaty] |
| **Plating** | Less damage taken | Metal sheet (v), Stop sign (v), Yield sign (v), [metal] |
| **Wayfinder** | A compass bar at the top of the screen showing the main entrance and fire exits | Steering wheel (v), [navigation] |

Built (2026-11-27): Featherfall, Plating, Hushed Steps, Low Profile, Headlamp, Wayfinder, Fog Vision and Float Vest. Wayfinder's effect levels (my reading): level 1 = main entrance, level 2 = adds fire exits, level 3 = adds distances.

### Activated tools
Built (2026-11-27): all of them, including the Relay Beacon and LIDAR Pulse. Recall Beacon I and II are one item (effect level 2 keeps your items). The Scare Horn stuns rather than makes enemies flee, and the Flare Pack has no radar blip yet. The duration track gives uses (1, 3, 5…, unlimited at permanent), yield gives more per purchase, and cooldown shortens the wait between uses.

| Gear | Effect | Inputs |
|---|---|---|
| **LIDAR Pulse** | Briefly outlines the walls and rooms around you | Laser pointer (v), [optics] |
| **Scare Horn** | A blast that makes nearby enemies flee | Air horn (v), Clown horn (v), [noisy] |
| **Trap Jammer** | Shuts off nearby turrets and mines for a few seconds | Remote (v), [electronic] |
| **Stim Shot** | Full stamina and a short sprint boost | Flask (v), Chemical jug (v), [chemical] |
| **Flare Pack** | A throwable light that shows on the radar map | Old phone (v), [light] |
| **Recall Beacon** | Teleports you to the ship; you drop what you're carrying | Broken teleporter core (new) |
| **Recall Beacon II** | The same, but you keep your items. Needs Recall Beacon. | Broken teleporter core (new) ×2 |
| **Relay Beacon** | Drop it, then teleport back to it | Broken teleporter core (new) + Recall Beacon |

The Recall Beacons can go up the whole duration and cooldown ladder like everything else, with no special minimum cooldown (L5).

### Tools
| Gear | Effect | Inputs |
|---|---|---|
| **Specimen Jar** | Collects **every** specimen, alive or dead, even the Bracken. It's simpler, and it's funny (S2). | Jar of pickles (v) |

### Weapons
> **Added (the user, 2026-11-28, version 0.5.0):** turrets and landmines can be picked up, as in the original notes. Switch one off with the Trap Jammer or at the terminal, then hold the interact key. The 2026-11-27 build left this out and changed the recipes instead. Those recipes (Shotgun or [electronic], and Easter egg or [explosive]) still work too.

Built (2026-11-27): all of them. The Breaching Hammer, Frag Grenade and Stun Grenade+ are recoloured copies of the vanilla shovel and stun grenade. The Company Shotgun is the vanilla shotgun with two shells (no bigger tube yet). The Turret SMG, Arc Rifle, Shrink Ray and Freeze Ray are battery guns that use a recoloured pro-flashlight's look: their effect track is damage and their cooldown track is shots per charge. The duration track (spare magazines) isn't used. Inputs differ where the design's input can't be picked up in vanilla: the Turret SMG uses Shotgun or [electronic], and the Portable Mine and Frag Grenade use Easter egg or [explosive].
| Gear | Effect | Inputs |
|---|---|---|
| **Breaching Hammer** | A slower, heavier shovel that breaks locked doors | Large axle (v), Big bolt (v), [metal] |
| **Turret SMG** | A reprogrammed turret. Low damage per shot, but most enemies flee. Uses a **rechargeable battery** (W2). **The battery is its magazine:** cooldown improves battery capacity, and duration improves how many spare batteries you carry. Batteries recharge on the ship's charger (decided 2026-11-27). | Turret (v, picked up on a moon) |
| **Portable Mine** | Mines you can carry and place; enemies set them off too | Landmine (v, picked up on a moon) |
| **Frag Grenade** | Damage. Needs Portable Mine. | Landmine (v) |
| **Stun Grenade+** | A flashbang-style stun; its own project (W1). Needs Portable Mine. | Landmine (v) |
| **Company Shotgun** | A store shotgun with a bigger tube; the store sells shells | Nutcracker's shotgun (v) |
| **Arc Rifle** | A ranged electric weapon that stuns, and kills small enemies | Apparatus (v) |
| **Shrink Ray** | Shrinks an enemy for a while: smaller, slower, weaker, and **easier to catch in the Specimen Jar**. Needs Arc Rifle. | Apparatus (v) + Magnifying glass (v) or [optics] |
| **Freeze Ray** | Freezes an enemy solid for a few seconds; the hit stacks with more shots. Needs Arc Rifle. | Apparatus (v) + Chemical jug (v) or [chemical], or Coil-head specimen |

(Shrink Ray and Freeze Ray were added at the user's request on 2026-11-27. The inputs and the jar link are my suggestions. Her note is kept in git history.)

## Specimens
- **Live capture uses the Specimen Jar** for every creature (S3). Dead specimens count the same as live ones.
- **Dead big specimens** are carried as a heavy, two-handed body (S1).
- Works with mods that make every enemy killable.
- **Research or display.** You choose one of the two:
  - **Research:** the specimen is used up.
  - **Display:** it goes into a bought display (S4). You can take it out and research it later (S6).
- **Displays are alive** (S5). The creature moves and acts as it would on a moon, including dashing at players, but it can't get out.
- A full collection is **looks only**, plus a **collection page** on the bench screen (S7).

| Specimen | Research unlocks | Display |
|---|---|---|
| Hoarding bug | **Hoarder Satchel**: holds one extra item until you're back at the ship | Terrarium |
| Spore lizard | **Spore Bomb**: a cloud in which enemies lose track of you | Terrarium |
| Hygrodere | **Slime Trap**: a sticky puddle that slows enemies | Sealed tank |
| Snare flea | **Ceiling Hook**: a short grapple up to ledges and ceilings | Tall tank |
| Bracken | **Shade Cloak**: enemies can't see you for a short time | Giant cage |
| Coil-head | **Stasis Mine**: freezes the first enemy that steps on it | Restraint frame |
| Jester | **Music Box Decoy**: plays a tune that draws enemies to it | Giant cage |

Built (2026-11-27): the Specimen Jar (catches dead, stunned or shrunk small creatures; at effect level 3, awake ones too), specimen and tissue-sample items, and Spore Bomb, Slime Trap, Ceiling Hook, Shade Cloak, Stasis Mine and Music Box Decoy. The collection page is `RND COLLECTION`. **Changed (the user, 2026-11-27):** the Hoarder Satchel is dropped; hoarding bug specimens research into a **Hoarding Exoskeleton** (carried weight feels lighter). **Displays are cut**, and with them dead big specimens carried as bodies.

### Big creatures: tissue samples
Earth Leviathan, Forest Keeper, Old Bird and Eyeless dog are too big to collect whole. Instead you **take a tissue sample (hair, skin or a scale) from a living one** by getting right up close. That's a reason to get good at going near the scariest monsters. Their samples feed top-end projects, especially **Hushed Steps** and **Low Profile**. **You take the sample with the Specimen Jar**, holding it right up to the living creature (decided 2026-11-27).

## Base (Company moon)
- **No annex** (the user, 2026-11-27: there's plenty of room). Stations stand on the ground in front of the ship, backed against the wall.
- **Stackable shelves:** up to **3 high**. Items sit on them the way they do on the ship's shelf (K2). Bought with credits. They hold stored gear and the robots' production output.
- **Ship furniture at the Company (the user, 2026-11-27, later):** *existing* ship furniture and decorations can be moved out of the ship with build mode (B) and placed anywhere at the Company, and they stay there between visits. This is needed to use the Company as a storage base (for example, shelves). *New* decorations remain out of scope. Built: pieces placed outside are saved at their Company spot, hidden while away and back when you land. Items left on them still vanish when the ship leaves (the game deletes items outside the ship) until Phase 3 storage saves and respawns them.
- **Scope (the user, 2026-11-27):** no new decorations. Flat images, lamps and placing ship furniture are **cut**, because the images raise licensing problems and decor is out of scope. The mod sticks to what makes late-game progression feel better.
  - *My reading:* specimen displays stay, because choosing between displaying and researching is part of progression. Shelves stay because they're storage.

## Information on the bench screen
- **Spawn tables:** which moons each research input turns up on, and how often. **These are worked out by the game itself at load time** from its actual spawn data, so they stay right with any moons or scrap mods installed.
- **(config) No spoilers by default** (I1): an item only shows once you've found it. The config can switch spoilers on.
- **Codex** (I2): a description and some lore for each item.

## Multiplayer
- **The host decides everything** and sends it to the other players.
- **Anyone** can start, cancel or rename by default, **(config)** or it can be limited to the host only (M1).

## Compatibility and release
- With **Lategame Upgrades**, similar effects **stack** (X1).
- **It starts as friends-only, with the aim of publishing on Thunderstore later** (X2). Models therefore have to be under licences that allow publishing from the start (see MODELS.md).

## Still open
- Nothing in the design. The robot model is done (2026-11-27).
