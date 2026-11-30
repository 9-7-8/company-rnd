# Hoarding Exoskeleton

> **Spoilers:** this page explains how everything works.

## What it does
![A kit: a red toolbox with worn paint](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/kit.jpg)

*Taken in the game (v81) with an extra light. All wearable gear comes in a kit that looks like this. The model is [Old Tool Box](https://sketchfab.com/3d-models/old-tool-box-31b3d48ddc8f4b40a4099647fa016305) by Марк, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), changed for this mod (see [CREDITS.md](https://github.com/9-7-8/company-rnd/blob/master/CREDITS.md)).*

It makes the items you carry feel lighter.

## At a glance
|  | Default |
|---|---|
| Type | [Wearable gear](Wearable-Gear.md) |
| Price at duration level 0 | 70 credits |
| Unlock first | Nothing |
| To unlock it | 1 accepted piece (below) |
| If you buy it | A Hoarding Exoskeleton kit |
| Kit's item weight (1 is weightless) | 1.02 |
| Default scope | Individual |
| Upgrade paths | Effect, Duration |

## How to get it
1. **Unlock it.** Research one piece of anything listed under *What you can research it with*, at a bench at the Company.
2. **Get one.** Buy it with `CRD STORE` on the ship's terminal, or have a robot make it for free. If you buy it, it comes as a kit. Pick up the kit and left-click to turn the effect on. If a robot makes it, it turns on when you take it from the bench.

**Price:** 70 x (1 + 0.5 x duration level) x `PriceMultiplier` (default 1), rounded to a whole number. An exact half rounds to the nearest even number. If it's `Global`, it's also multiplied by `GlobalPriceMultiplier`. By default, that's the number of players. See [Buying and making gear](Buying-and-Making-Gear.md).

## What you can research it with
These are all the vanilla and Company R&D items in the mod's lists that work, with default settings and no other mods. **Any of them can be mixed.** They all work for the unlock and for every upgrade path.

### Scrap
No scrap works, except anything listed below.

### Other items
| Item | Why it works | Works for |
|---|---|---|
| [Hoarding bug specimen](Item-Hoarding-bug-specimen.md) | Named in the recipe | Unlock and all its paths |

There's no tag for this, but a modded item works if it has a name that's in the recipe. See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md).

## Best moons
**None of the scrap on the moons' normal lists works for this.** You can use [Hoarding bug specimen](Item-Hoarding-bug-specimen.md) instead.

Use a [Specimen Jar](Item-Specimen-Jar.md) to catch a Hoarding bug. That page lists the best moons for making the jar. These numbers don't cover where creatures appear.

These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out.

## How to use it
Once it's turned on, it works by itself. You don't need to hold or press anything.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

### Effect
Your items feel lighter. The last number column shows how a carry weight of 2 feels, using the game's own weight numbers. In that number, 1 is you with nothing, and the other 1 is what you're carrying. Only the second part gets lighter.

| Level | Pieces for this step | Total pieces | Carried weight feels lighter by | A carry weight of 2 feels like | What the bench says |
|---|---|---|---|---|---|
| 1 | Start | 0 | 15% | 1.85 | carried weight feels 15% lighter |
| 2 | 1 | 1 | 27.75% | 1.72 | carried weight feels 28% lighter |
| 3 | 2 | 3 | 38.59% | 1.61 | carried weight feels 39% lighter |
| 4 | 4 | 7 | 47.8% | 1.52 | carried weight feels 48% lighter |
| 5 | 8 | 15 | 55.63% | 1.44 | carried weight feels 56% lighter |
| 6 | 16 | 31 | 62.29% | 1.38 | carried weight feels 62% lighter |
| 7 | 32 | 63 | 67.94% | 1.32 | carried weight feels 68% lighter |
| 8 | 64 | 127 | 72.75% | 1.27 | carried weight feels 73% lighter |
| 9 | 128 | 255 | 76.84% | 1.23 | carried weight feels 77% lighter |
| 10 | 256 | 511 | 80.31% | 1.2 | carried weight feels 80% lighter |

**It goes on after level 10, with no limit.** The step to level 11 takes 512 pieces. Each later step takes 2 times as many, up to 1,000,000 pieces for one step. Level 1 is what you get when you unlock it, so it doesn't need any more pieces. The unlock's one piece isn't in the total.

### Duration
The effect lasts longer once it's turned on, and the kit costs more. The prices are for `Individual`. If the host makes it `Global`, the price is also multiplied by the number of players, before it's rounded.

| Level | Pieces for this step | Total pieces | How long it lasts | Price |
|---|---|---|---|---|
| 0 | Start | 0 | One moon | 70 |
| 1 | 1 | 1 | One quota | 105 |
| 2 | 2 | 3 | 2 quotas | 140 |
| 3 | 4 | 7 | 3 quotas | 175 |
| 4 | 8 | 15 | 4 quotas | 210 |
| 5 | 16 | 31 | 5 quotas | 245 |
| 6 | 32 | 63 | 6 quotas | 280 |
| 7 | 64 | 127 | 7 quotas | 315 |
| 8 | 128 | 255 | 8 quotas | 350 |
| 9 | 256 | 511 | 9 quotas | 385 |
| 10 | 512 | 1,023 | 10 quotas | 420 |
| 11 | 1,024 | 2,047 | Permanent | 455 |

**Level 11 is the last one.** You can't research this path any further.

## How it works with other things
- The items' real weight doesn't change, so what you drop or pass to someone still has its normal weight.
- It also works on heavy items, such as a [Broken robot](Item-Broken-robot.md) or [Disarmed turret](Item-Disarmed-turret.md). You still need both hands to carry those.

## Good to know
To research it, you first need a [Specimen Jar](Item-Specimen-Jar.md) to catch a Hoarding bug.

## Related pages
- [Wearable gear](Wearable-Gear.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
- [Specimens](Specimens.md)
