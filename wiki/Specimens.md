# Specimens

> **Spoilers:** this page explains how everything works.

The **Specimen Jar** catches small creatures and takes tissue samples from big ones. The specimens and samples are scrap, so you can research or sell them.

These item pages have every upgrade table:
- **Specimen Jar and specimen gear:** [Ceiling Hook](Item-Ceiling-Hook.md), [Music Box Decoy](Item-Music-Box-Decoy.md), [Shade Cloak](Item-Shade-Cloak.md), [Slime Trap](Item-Slime-Trap.md), [Specimen Jar](Item-Specimen-Jar.md), [Spore Bomb](Item-Spore-Bomb.md), [Stasis Mine](Item-Stasis-Mine.md).
- **Specimens:** [Bracken specimen](Item-Bracken-specimen.md), [Coil-head specimen](Item-Coil-head-specimen.md), [Hoarding bug specimen](Item-Hoarding-bug-specimen.md), [Hygrodere specimen](Item-Hygrodere-specimen.md), [Jester specimen](Item-Jester-specimen.md), [Snare flea specimen](Item-Snare-flea-specimen.md), [Spore lizard specimen](Item-Spore-lizard-specimen.md).
- **Tissue samples:** [Earth Leviathan tissue sample](Item-Earth-Leviathan-tissue-sample.md), [Eyeless dog tissue sample](Item-Eyeless-dog-tissue-sample.md), [Forest Keeper tissue sample](Item-Forest-Keeper-tissue-sample.md), [Old Bird tissue sample](Item-Old-Bird-tissue-sample.md).

## Getting the jar
Unlock and upgrade it with **Jars of pickles**. It doesn't have a tag. In `CRD STORE`, it costs 60 credits at duration level 0. Robots can also make it for free. See [Buying and making gear](Buying-and-Making-Gear.md).

At duration level 0, a jar can make **one** catch or take **one** sample. Each duration level adds 2 uses. A failed try doesn't use one up, and you can try again after 0.5 seconds. [Usable gear](Usable-Gear.md) explains uses, waiting and yield.

## Using the jar
1. Get close to the creature and point towards it. It can be up to 55 degrees from the middle of your view.
2. Left-click.
3. The specimen or sample appears at your feet.

- **Reach:** 2.2 + 0.4 x effect level, in metres. That's 2.6 m at level 1, 3 m at level 2 and 3.4 m at level 3. You can reach big creatures from 2 m further away.
- The jar only checks the **closest** creature it can reach. If it can't use that one, it doesn't try another.
- There's no effect limit.

### Small creatures
A small creature must be **dead, stunned or shrunk**. From effect level 3, you can also catch it while it's awake. The creature is removed from the moon.

### Big creatures
A big creature must be **alive**. It doesn't need to be stunned or shrunk. You can take **one sample from each one**, and the creature stays where it is.

## What you can collect
| Creature | Size | What you get | Can research |
|---|---|---|---|
| Hoarding bug | Small | Hoarding bug specimen | Hoarding Exoskeleton |
| Spore lizard | Small | Spore lizard specimen | Spore Bomb |
| Hygrodere | Small | Hygrodere specimen | Slime Trap |
| Snare flea | Small | Snare flea specimen | Ceiling Hook |
| Bracken | Small | Bracken specimen | Shade Cloak |
| Coil-head | Small | Coil-head specimen | Stasis Mine |
| Jester | Small | Jester specimen | Music Box Decoy |
| Earth Leviathan | Big | Earth Leviathan tissue sample | Hushed Steps, Low Profile |
| Forest Keeper | Big | Forest Keeper tissue sample | Hushed Steps, Low Profile |
| Old Bird | Big | Old Bird tissue sample | Hushed Steps, Low Profile |
| Eyeless dog | Big | Eyeless dog tissue sample | Hushed Steps, Low Profile |

| Item | Value | Item weight |
|---|---|---|
| Specimen | 40-90 | 1.1 |
| Tissue sample | 60-120 | 1.03 |

Values are random, and include both ends of the range. The game's scrap multiplier doesn't change them. *Item weight* is the game's own weight number, where 1 is weightless.

### Modded creatures
The jar recognises creatures by their names in the game's code. Capital letters don't matter. A modded creature only works if its whole name is one of these:

| Counts as | Names |
|---|---|
| Hoarding bug | `hoarding bug`, `hoarderbug` |
| Spore lizard | `puffer`, `spore lizard` |
| Hygrodere | `blob`, `hygrodere` |
| Snare flea | `centipede`, `snare flea` |
| Bracken | `flowerman`, `bracken` |
| Coil-head | `spring`, `coil-head`, `coilhead` |
| Jester | `jester` |
| Earth Leviathan | `earth leviathan`, `sandworm` |
| Forest Keeper | `forestgiant`, `forest giant`, `forest keeper` |
| Old Bird | `radmech`, `old bird` |
| Eyeless dog | `mouthdog`, `eyeless dog` |

## Gear made from specimens
Each of these uses one kind of specimen, for both unlocking and upgrades. **No other scrap or tag works.** Once you've unlocked one, you can buy it or have a robot make it.

| Gear | Items | Tag | Base price |
|---|---|---|---|
| Spore Bomb | Spore lizard specimen | - | 70 |
| Slime Trap | Hygrodere specimen | - | 60 |
| Ceiling Hook | Snare flea specimen | - | 80 |
| Shade Cloak | Bracken specimen | - | 120 |
| Stasis Mine | Coil-head specimen | - | 90 |
| Music Box Decoy | Jester specimen | - | 90 |

The Hoarding Exoskeleton uses Hoarding bug specimens. It's on [Wearable gear](Wearable-Gear.md). Tissue samples can be used for Hushed Steps and Low Profile, on the same page.

### Effects at each level
*L* is the effect level. None of these has an effect limit.

| Gear | Formula | L1 | L2 | L3 |
|---|---|---|---|---|
| Spore Bomb: radius | 4 + L m | 5 m | 6 m | 7 m |
| Spore Bomb: lasts | 10 + 5L s | 15 s | 20 s | 25 s |
| Slime Trap: lasts | 20 + 10L s | 30 s | 40 s | 50 s |
| Ceiling Hook: reach | 10 + 4L m | 14 m | 18 m | 22 m |
| Shade Cloak: lasts | 5 + 2.5L s | 7.5 s | 10 s | 12.5 s |
| Stasis Mine: stun | 8 + 4L s | 12 s | 16 s | 20 s |
| Music Box Decoy: lasts | 15 + 5L s | 20 s | 25 s | 30 s |

### How they work
- **Spore Bomb** makes a cloud where you're standing. Players inside it are hidden from the sight checks described below.
- **Slime Trap** makes a puddle 1.2 m ahead of you, with a radius of 2.5 m. The mod limits the speed of enemies inside it to 1.2, in the game's own speed units. It doesn't slow players.
- **Ceiling Hook** pulls you towards the surface you're looking at. It moves you up to 18 m a second for up to 1.2 seconds, so a pull can't move you more than about 21.6 m. Your falling speed is reset while it pulls. **If there's nothing in reach, you still lose a use.**
- **Shade Cloak** hides you from the sight checks described below. Using another one restarts the timer.
- **Stasis Mine** goes 1.2 m ahead of you. It stuns the first living enemy to come within 1.3 m, then disappears. If nothing sets it off, it lasts 10 minutes. Its stun doesn't give you the Freeze Ray's double damage. See [Weapons](Weapons.md).
- **Music Box Decoy** goes 1.2 m ahead of you. It plays a tune. Every second, it also makes a noise that enemies can hear up to 30 m away. If a player within 1.5 m of it has Hushed Steps, that can make the noise quieter and reduce the distance. See [Wearable gear](Wearable-Gear.md).

**Sight checks:** the Spore Bomb and Shade Cloak work on the same four line-of-sight checks as Low Profile. They don't help if an enemy finds you in another way.

Clouds, puddles, mines and decoys disappear when the ship goes into orbit.

## Your collection
![The ship's terminal showing an empty collection, with each creature hidden behind question marks](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/terminal-collection.jpg)

*`RND COLLECTION` before you've researched any. Taken in the game (v81).*

Type `RND COLLECTION` on the terminal. It lists all 11 kinds, except any the host has turned off. A creature is ticked the first time its specimen or sample goes **on a bench**, not when you catch it. It stays ticked even if you take the item back. See [Terminal commands](Terminal-Commands.md).
