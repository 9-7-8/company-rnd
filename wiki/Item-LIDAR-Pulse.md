# LIDAR Pulse

> **Spoilers:** this page explains how everything works.

## What it does
![LIDAR Pulse, on the ground at the Company](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/lidar-pulse.jpg)

*Taken in the game (v81) with an extra light. The model is by FlakDeau (CC0).*

![Pale blue dots on the walls and floor of a dark corridor](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/lidar-pulse-in-use.jpg)

*A LIDAR Pulse in a dark building, seen by the player who used it. Taken in the game (v81).*

It covers nearby walls, floors and ceilings with glowing dots. Only you can see them.

## At a glance
|  | Default |
|---|---|
| Type | [Usable gear](Usable-Gear.md) |
| Price at duration level 0 | 40 credits |
| Unlock first | Nothing |
| To unlock it | 1 accepted piece (below) |
| Uses at duration level 0 | 1 |
| Wait between uses at cooldown level 0 | 15 s |
| Item weight (1 is weightless) | 1.05 |
| Upgrade paths | Effect, Duration, Yield, Cooldown |

## How to get it
1. **Unlock it.** Research one piece of anything listed under *What you can research it with*, at a bench at the Company.
2. **Get one.** Buy it with `CRD STORE` on the ship's terminal, or have a robot make it for free. Bought items come by dropship. Robot-made ones appear at your feet when you take them from the bench.

**Price:** 40 x (1 + 0.5 x duration level) x `PriceMultiplier` (default 1), rounded to a whole number. An exact half rounds to the nearest even number. See [Buying and making gear](Buying-and-Making-Gear.md).

## What you can research it with
These are all the vanilla and Company R&D items in the mod's lists that work, with default settings and no other mods. **Any of them can be mixed.** They all work for the unlock and for every upgrade path.

### Scrap
| Scrap | Why it works | Works for |
|---|---|---|
| Laser pointer | Named in the recipe | Unlock and all its paths |
| Magnifying glass | Tag `optics`: "magnif" is in its name | Unlock and all its paths |

### Other items
| Item | Why it works | Works for |
|---|---|---|
| Binoculars | Tag `optics`: "binocular" is in its name. It's in the game's item list, but we don't know a normal way to get one | Unlock and all its paths |

Other items, such as modded scrap, can also work if they have the tag `optics`. Some modded scrap also works because its closest vanilla match is Laser pointer. See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md).

## Best moons
The best moons for finding any of the scrap listed above, all counted together. They're ranked by how many useful pieces you can expect on one visit. The route cost doesn't change the order.

| Moon | Useful pieces you can expect | Route cost | Most common useful scrap |
|---|---|---|---|
| 68 Artifice | 1.16 | 1500 credits | Magnifying glass |
| 8 Titan | 1.13 | 700 credits | Magnifying glass |
| 85 Rend | 0.79 | 550 credits | Magnifying glass |
| 21 Offense | 0.72 | Free | Magnifying glass |
| 20 Adamance | 0.47 | Free | Magnifying glass |

These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out.

## How to use it
Hold it and left-click. The dots stay where they were made. They don't move when you do.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

### Effect
It reaches further, lasts longer and checks more directions. The dots show where those checks hit something, so the number of dots depends on what's around you. It never checks more than 10,000 directions.

| Level | Pieces for this step | Total pieces | Range | Dots last | Directions checked |
|---|---|---|---|---|---|
| 1 | Start | 0 | 20 m | 6 s | 800 |
| 2 | 1 | 1 | 25 m | 8 s | 1000 |
| 3 | 2 | 3 | 30 m | 10 s | 1200 |
| 4 | 4 | 7 | 35 m | 12 s | 1400 |
| 5 | 8 | 15 | 40 m | 14 s | 1600 |
| 6 | 16 | 31 | 45 m | 16 s | 1800 |
| 7 | 32 | 63 | 50 m | 18 s | 2000 |
| 8 | 64 | 127 | 55 m | 20 s | 2200 |
| 9 | 128 | 255 | 60 m | 22 s | 2400 |
| 10 | 256 | 511 | 65 m | 24 s | 2600 |

**It goes on after level 10, with no limit.** The step to level 11 takes 512 pieces. Each later step takes 2 times as many, up to 1,000,000 pieces for one step. Level 1 is what you get when you unlock it, so it doesn't need any more pieces. The unlock's one piece isn't in the total.

### Duration
Each item has more uses, and costs more. The number of uses is set when an item is first used.

| Level | Pieces for this step | Total pieces | Uses per item | Price |
|---|---|---|---|---|
| 0 | Start | 0 | 1 | 40 |
| 1 | 1 | 1 | 3 | 60 |
| 2 | 2 | 3 | 5 | 80 |
| 3 | 4 | 7 | 7 | 100 |
| 4 | 8 | 15 | 9 | 120 |
| 5 | 16 | 31 | 11 | 140 |
| 6 | 32 | 63 | 13 | 160 |
| 7 | 64 | 127 | 15 | 180 |
| 8 | 128 | 255 | 17 | 200 |
| 9 | 256 | 511 | 19 | 220 |
| 10 | 512 | 1,023 | 21 | 240 |
| 11 | 1,024 | 2,047 | Unlimited | 260 |

**Level 11 is the last one.** You can't research this path any further.

### Yield
You get more from each purchase, for the same price. Each robot batch makes more too.

| Level | Pieces for this step | Total pieces | Items from each purchase | Made in each robot batch |
|---|---|---|---|---|
| 0 | Start | 0 | 1 | 1 per player |
| 1 | 1 | 1 | 2 | 1 per player + 1 |
| 2 | 2 | 3 | 3 | 1 per player + 2 |
| 3 | 4 | 7 | 4 | 1 per player + 3 |
| 4 | 8 | 15 | 5 | 1 per player + 4 |
| 5 | 16 | 31 | 6 | 1 per player + 5 |
| 6 | 32 | 63 | 7 | 1 per player + 6 |
| 7 | 64 | 127 | 8 | 1 per player + 7 |
| 8 | 128 | 255 | 9 | 1 per player + 8 |
| 9 | 256 | 511 | 10 | 1 per player + 9 |
| 10 | 512 | 1,023 | 11 | 1 per player + 10 |

**It goes on after level 10, with no limit.** The step to level 11 takes 1,024 pieces. Each later step takes 2 times as many, up to 1,000,000 pieces for one step.

### Cooldown
You don't wait as long between uses. The wait is never less than 1 second.

| Level | Pieces for this step | Total pieces | Wait between uses |
|---|---|---|---|
| 0 | Start | 0 | 15 s |
| 1 | 1 | 1 | 10.5 s |
| 2 | 2 | 3 | 7.35 s |
| 3 | 4 | 7 | 5.15 s |
| 4 | 8 | 15 | 3.6 s |
| 5 | 16 | 31 | 2.52 s |
| 6 | 32 | 63 | 1.76 s |
| 7 | 64 | 127 | 1.24 s |
| 8 | 128 | 255 | 1 s |

**Level 8 is the last one.** You can't research this path any further.

## How it works with other things
- It doesn't go through walls, so it only shows the surfaces it can reach from your view.
- **[Wayfinder](Item-Wayfinder.md):** that points towards doors, while this shows the shape of the area. They don't change each other.

## Related pages
- [Usable gear](Usable-Gear.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
