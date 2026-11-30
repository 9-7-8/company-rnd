# Plating

> **Spoilers:** this page explains how everything works.

## What it does
![A kit: a red toolbox with worn paint](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/kit.jpg)

*Taken in the game (v81) with an extra light. All wearable gear comes in a kit that looks like this. The model is [Old Tool Box](https://sketchfab.com/3d-models/old-tool-box-31b3d48ddc8f4b40a4099647fa016305) by Марк, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), changed for this mod (see [CREDITS.md](https://github.com/9-7-8/company-rnd/blob/master/CREDITS.md)).*

It reduces the damage you take from anything that uses the game's normal damage function, including falls.

## At a glance
|  | Default |
|---|---|
| Type | [Wearable gear](Wearable-Gear.md) |
| Price at duration level 0 | 60 credits |
| Unlock first | Nothing |
| To unlock it | 1 accepted piece (below) |
| If you buy it | A Plating kit |
| Kit's item weight (1 is weightless) | 1.02 |
| Default scope | Individual |
| Upgrade paths | Effect, Duration |

## How to get it
1. **Unlock it.** Research one piece of anything listed under *What you can research it with*, at a bench at the Company.
2. **Get one.** Buy it with `CRD STORE` on the ship's terminal, or have a robot make it for free. If you buy it, it comes as a kit. Pick up the kit and left-click to turn the effect on. If a robot makes it, it turns on when you take it from the bench.

**Price:** 60 x (1 + 0.5 x duration level) x `PriceMultiplier` (default 1), rounded to a whole number. An exact half rounds to the nearest even number. If it's `Global`, it's also multiplied by `GlobalPriceMultiplier`. By default, that's the number of players. See [Buying and making gear](Buying-and-Making-Gear.md).

## What you can research it with
These are all the vanilla and Company R&D items in the mod's lists that work, with default settings and no other mods. **Any of them can be mixed.** They all work for the unlock and for every upgrade path.

### Scrap
| Scrap | Why it works | Works for |
|---|---|---|
| Big bolt | Tag `metal`: "bolt" is in its name | Unlock and all its paths |
| Large axle | Tag `metal`: "axle" is in its name | Unlock and all its paths |
| Metal sheet | Named in the recipe; tag `metal`: "metal" is in its name and "sheet" is in its name | Unlock and all its paths |
| Stop sign | Named in the recipe; tag `metal`: "sign" is in its name | Unlock and all its paths |
| Yield sign | Named in the recipe; tag `metal`: "sign" is in its name | Unlock and all its paths |

Other items, such as modded scrap, can also work if they have the tag `metal`. Some modded scrap also works because its closest vanilla match is Metal sheet, Stop sign or Yield sign. See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md).

## Best moons
The best moons for finding any of the scrap listed above, all counted together. They're ranked by how many useful pieces you can expect on one visit. The route cost doesn't change the order.

| Moon | Useful pieces you can expect | Route cost | Most common useful scrap |
|---|---|---|---|
| 21 Offense | 7.3 | Free | Large axle |
| 5 Embrion | 5.07 | 150 credits | Metal sheet |
| 61 March | 4.56 | Free | Big bolt |
| 41 Experimentation | 4.03 | Free | Metal sheet |
| 220 Assurance | 2.71 | Free | Big bolt |

These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out.

## How to use it
Once it's turned on, it works by itself. You don't need to hold or press anything.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

### Effect
You take less damage. The last three columns show what some example hits would do to you without Featherfall. Damage is rounded to a whole number, and an exact half goes to the nearest even number. That's why small hits don't always change at each level.

| Level | Pieces for this step | Total pieces | Less damage | 100 damage becomes | 20 damage becomes | 5 damage becomes | What the bench says |
|---|---|---|---|---|---|---|---|
| 1 | Start | 0 | 15% | 85 | 17 | 4 | 15% less damage |
| 2 | 1 | 1 | 27.75% | 72 | 14 | 4 (no change) | 28% less damage |
| 3 | 2 | 3 | 38.59% | 61 | 12 | 3 | 39% less damage |
| 4 | 4 | 7 | 47.8% | 52 | 10 | 3 (no change) | 48% less damage |
| 5 | 8 | 15 | 55.63% | 44 | 9 | 2 | 56% less damage |
| 6 | 16 | 31 | 62.29% | 38 | 8 | 2 (no change) | 62% less damage |
| 7 | 32 | 63 | 67.94% | 32 | 6 | 2 (no change) | 68% less damage |
| 8 | 64 | 127 | 72.75% | 27 | 5 | 1 | 73% less damage |
| 9 | 128 | 255 | 76.84% | 23 | 5 (no change) | 1 (no change) | 77% less damage |
| 10 | 256 | 511 | 80.31% | 20 | 4 | 1 (no change) | 80% less damage |

**It goes on after level 10, with no limit.** The step to level 11 takes 512 pieces. Each later step takes 2 times as many, up to 1,000,000 pieces for one step. Level 1 is what you get when you unlock it, so it doesn't need any more pieces. The unlock's one piece isn't in the total.

### Duration
The effect lasts longer once it's turned on, and the kit costs more. The prices are for `Individual`. If the host makes it `Global`, the price is also multiplied by the number of players, before it's rounded.

| Level | Pieces for this step | Total pieces | How long it lasts | Price |
|---|---|---|---|---|
| 0 | Start | 0 | One moon | 60 |
| 1 | 1 | 1 | One quota | 90 |
| 2 | 2 | 3 | 2 quotas | 120 |
| 3 | 4 | 7 | 3 quotas | 150 |
| 4 | 8 | 15 | 4 quotas | 180 |
| 5 | 16 | 31 | 5 quotas | 210 |
| 6 | 32 | 63 | 6 quotas | 240 |
| 7 | 64 | 127 | 7 quotas | 270 |
| 8 | 128 | 255 | 8 quotas | 300 |
| 9 | 256 | 511 | 9 quotas | 330 |
| 10 | 512 | 1,023 | 10 quotas | 360 |
| 11 | 1,024 | 2,047 | Permanent | 390 |

**Level 11 is the last one.** You can't research this path any further.

## How it works with other things
- **[Featherfall](Item-Featherfall.md):** both reduce fall damage. They're multiplied together first, then the damage is rounded once.
- **Global:** if several crew members have turned it on, only the strongest one counts.
- It doesn't stop anything that kills you outright.

## Related pages
- [Wearable gear](Wearable-Gear.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
