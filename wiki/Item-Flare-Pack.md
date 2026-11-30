# Flare Pack

> **Spoilers:** this page explains how everything works.

## What it does
![Flare Pack, on the ground](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/flare-pack.jpg)

*Taken in the game (v81) with an extra light. The model is [Road Flare](https://sketchfab.com/3d-models/road-flare-6feaf4983671498fb8bedaa7c8a9708e) by amt16, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), changed for this mod (see [CREDITS.md](https://github.com/9-7-8/company-rnd/blob/master/CREDITS.md)).*

![A flare giving off red light beside some plants](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/flare-pack-in-use.jpg)

*A burning flare. Taken in the game (v81) with an extra light.*

It drops a bright red light that everyone can see.

## At a glance
|  | Default |
|---|---|
| Type | [Usable gear](Usable-Gear.md) |
| Price at duration level 0 | 20 credits |
| Unlock first | Nothing |
| To unlock it | 1 accepted piece (below) |
| Uses at duration level 0 | 1 |
| Wait between uses at cooldown level 0 | 10 s |
| Item weight (1 is weightless) | 1.05 |
| Upgrade paths | Effect, Duration, Yield, Cooldown |

## How to get it
1. **Unlock it.** Research one piece of anything listed under *What you can research it with*, at a bench at the Company.
2. **Get one.** Buy it with `CRD STORE` on the ship's terminal, or have a robot make it for free. Bought items come by dropship. Robot-made ones appear at your feet when you take them from the bench.

**Price:** 20 x (1 + 0.5 x duration level) x `PriceMultiplier` (default 1), rounded to a whole number. An exact half rounds to the nearest even number. See [Buying and making gear](Buying-and-Making-Gear.md).

## What you can research it with
These are all the vanilla and Company R&D items in the mod's lists that work, with default settings and no other mods. **Any of them can be mixed.** They all work for the unlock and for every upgrade path.

### Scrap
| Scrap | Why it works | Works for |
|---|---|---|
| Fancy lamp | Tag `light`: "lamp" is in its name | Unlock and all its paths |
| Old phone | Named in the recipe | Unlock and all its paths |

### Other items
| Item | Why it works | Works for |
|---|---|---|
| [Flashlight](Item-Flashlight.md) | Tag `light`: "flashlight" is in its name | Unlock and all its paths |
| [Pro-flashlight](Item-Pro-flashlight.md) | Tag `light`: "flashlight" is in its name | Unlock and all its paths |

Other items, such as modded scrap, can also work if they have the tag `light`. Some modded scrap also works because its closest vanilla match is Old phone. See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md).

## Best moons
The best moons for finding any of the scrap listed above, all counted together. They're ranked by how many useful pieces you can expect on one visit. The route cost doesn't change the order.

| Moon | Useful pieces you can expect | Route cost | Most common useful scrap |
|---|---|---|---|
| 68 Artifice | 1.74 | 1500 credits | Fancy lamp |
| 8 Titan | 1.58 | 700 credits | Fancy lamp |
| 85 Rend | 1.3 | 550 credits | Fancy lamp |
| 21 Offense | 0.19 | Free | Old phone |
| 5 Embrion | 0.14 | 150 credits | Old phone |

These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out.

## How to use it
Hold it and left-click. The flare appears 0.6 m in front of you, and its light reaches 18 m. You can't move it or pick it up again.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

### Effect
The light burns for longer. It isn't brighter, and doesn't reach further.

| Level | Pieces for this step | Total pieces | Burns for |
|---|---|---|---|
| 1 | Start | 0 | 90 s |
| 2 | 1 | 1 | 120 s |
| 3 | 2 | 3 | 150 s |
| 4 | 4 | 7 | 180 s |
| 5 | 8 | 15 | 210 s |
| 6 | 16 | 31 | 240 s |
| 7 | 32 | 63 | 270 s |
| 8 | 64 | 127 | 300 s |
| 9 | 128 | 255 | 330 s |
| 10 | 256 | 511 | 360 s |

**It goes on after level 10, with no limit.** The step to level 11 takes 512 pieces. Each later step takes 2 times as many, up to 1,000,000 pieces for one step. Level 1 is what you get when you unlock it, so it doesn't need any more pieces. The unlock's one piece isn't in the total.

### Duration
Each item has more uses, and costs more. The number of uses is set when an item is first used.

| Level | Pieces for this step | Total pieces | Uses per item | Price |
|---|---|---|---|---|
| 0 | Start | 0 | 1 | 20 |
| 1 | 1 | 1 | 3 | 30 |
| 2 | 2 | 3 | 5 | 40 |
| 3 | 4 | 7 | 7 | 50 |
| 4 | 8 | 15 | 9 | 60 |
| 5 | 16 | 31 | 11 | 70 |
| 6 | 32 | 63 | 13 | 80 |
| 7 | 64 | 127 | 15 | 90 |
| 8 | 128 | 255 | 17 | 100 |
| 9 | 256 | 511 | 19 | 110 |
| 10 | 512 | 1,023 | 21 | 120 |
| 11 | 1,024 | 2,047 | Unlimited | 130 |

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
| 0 | Start | 0 | 10 s |
| 1 | 1 | 1 | 7 s |
| 2 | 2 | 3 | 4.9 s |
| 3 | 4 | 7 | 3.43 s |
| 4 | 8 | 15 | 2.4 s |
| 5 | 16 | 31 | 1.68 s |
| 6 | 32 | 63 | 1.18 s |
| 7 | 64 | 127 | 1 s |

**Level 7 is the last one.** You can't research this path any further.

## How it works with other things
- The mod doesn't make the flare attract or scare enemies.
- **[Headlamp](Item-Headlamp.md):** that light moves with you, but a flare stays where it is. They don't change each other.

## Related pages
- [Usable gear](Usable-Gear.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
