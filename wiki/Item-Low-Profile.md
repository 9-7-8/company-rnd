# Low Profile

> **Spoilers:** this page explains how everything works.

## What it does
![A kit: a red toolbox with worn paint](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/kit.jpg)

*Taken in the game (v81) with an extra light. All wearable gear comes in a kit that looks like this. The model is [Old Tool Box](https://sketchfab.com/3d-models/old-tool-box-31b3d48ddc8f4b40a4099647fa016305) by Марк, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), changed for this mod (see [CREDITS.md](https://github.com/9-7-8/company-rnd/blob/master/CREDITS.md)).*

It makes enemies need to be closer before they can see you. It changes four of the game's line-of-sight checks.

## At a glance
|  | Default |
|---|---|
| Type | [Wearable gear](Wearable-Gear.md) |
| Price at duration level 0 | 70 credits |
| Unlock first | Nothing |
| To unlock it | 1 accepted piece (below) |
| If you buy it | A Low Profile kit |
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
| Scrap | Why it works | Works for |
|---|---|---|
| Comedy | Named in the recipe; tag `disguise`: "comedy" is in its name | Unlock and all its paths |
| Tragedy | Named in the recipe; tag `disguise`: "tragedy" is in its name | Unlock and all its paths |

### Other items
| Item | Why it works | Works for |
|---|---|---|
| [Earth Leviathan tissue sample](Item-Earth-Leviathan-tissue-sample.md) | Named in the recipe | Unlock and all its paths |
| [Forest Keeper tissue sample](Item-Forest-Keeper-tissue-sample.md) | Named in the recipe | Unlock and all its paths |
| [Old Bird tissue sample](Item-Old-Bird-tissue-sample.md) | Named in the recipe | Unlock and all its paths |
| [Eyeless dog tissue sample](Item-Eyeless-dog-tissue-sample.md) | Named in the recipe | Unlock and all its paths |

Other items, such as modded scrap, can also work if they have the tag `disguise`. Some modded scrap also works because its closest vanilla match is Comedy or Tragedy. See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md).

## Best moons
The best moons for finding any of the scrap listed above, all counted together. They're ranked by how many useful pieces you can expect on one visit. The route cost doesn't change the order.

| Moon | Useful pieces you can expect | Route cost | Most common useful scrap |
|---|---|---|---|
| 8 Titan | 2.86 | 700 credits | Tragedy |
| 68 Artifice | 2.32 | 1500 credits | Tragedy |
| 85 Rend | 1.54 | 550 credits | Comedy |
| 21 Offense | 0.24 | Free | Comedy |
| 220 Assurance | 0.13 | Free | Comedy |

These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out.

## How to use it
Once it's turned on, it works by itself. You don't need to hold or press anything.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

### Effect
Those checks can't see you from as far away. The last number column shows an example check with a range of 50 m. The real range is different for each enemy and check, and comes from the game.

| Level | Pieces for this step | Total pieces | Less sight range | A 50 m sight check is cut to | What the bench says |
|---|---|---|---|---|---|
| 1 | Start | 0 | 20% | 40 m | seen 20% less far |
| 2 | 1 | 1 | 36% | 32 m | seen 36% less far |
| 3 | 2 | 3 | 48.8% | 25.6 m | seen 49% less far |
| 4 | 4 | 7 | 59.04% | 20.48 m | seen 59% less far |
| 5 | 8 | 15 | 67.23% | 16.38 m | seen 67% less far |
| 6 | 16 | 31 | 73.79% | 13.11 m | seen 74% less far |
| 7 | 32 | 63 | 79.03% | 10.49 m | seen 79% less far |
| 8 | 64 | 127 | 83.22% | 8.39 m | seen 83% less far |
| 9 | 128 | 255 | 86.58% | 6.71 m | seen 87% less far |
| 10 | 256 | 511 | 89.26% | 5.37 m | seen 89% less far |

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
- **[Shade Cloak](Item-Shade-Cloak.md) and [Spore Bomb](Item-Spore-Bomb.md):** while one of these hides you, those checks can't see you at any distance.
- **[Hushed Steps](Item-Hushed-Steps.md):** that makes you harder to hear, so the two work separately.
- It doesn't help if an enemy finds you in another way, such as by sound.

## Related pages
- [Wearable gear](Wearable-Gear.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
