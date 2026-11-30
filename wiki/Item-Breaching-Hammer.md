# Breaching Hammer

> **Spoilers:** this page explains how everything works.

## What it does
![Breaching Hammer, on the ground at the Company](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/breaching-hammer.jpg)

*Taken in the game (v81) with an extra light. The model is [Sledgehammer](https://sketchfab.com/3d-models/sledgehammer-47cd51a364154d10aaf794fa03ec4b5a) by MaX3Dd, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), changed for this mod (see [CREDITS.md](https://github.com/9-7-8/company-rnd/blob/master/CREDITS.md)).*

It's a Shovel with a hit strength of 2, and it can unlock locked doors. A Shovel without upgrades has a hit strength of 1.

## At a glance
|  | Default |
|---|---|
| Type | [Weapons](Weapons.md) |
| Price | 80 credits |
| Unlock first | Nothing |
| To unlock it | 1 accepted piece (below) |
| What you get | Breaching Hammer |
| Upgrade paths | Yield |

## How to get it
1. **Unlock it.** Research one piece of anything listed under *What you can research it with*, at a bench at the Company.
2. **Get one.** Buy it with `CRD STORE` on the ship's terminal, or have a robot make it for free. Bought items come by dropship. Robot-made ones appear at your feet when you take them from the bench.

**Price:** 80 x `PriceMultiplier` (default 1). Upgrades don't change it. See [Buying and making gear](Buying-and-Making-Gear.md).

## What you can research it with
These are all the vanilla and Company R&D items in the mod's lists that work, with default settings and no other mods. **Any of them can be mixed.** They all work for the unlock and for its upgrade path.

### Scrap
| Scrap | Why it works | Works for |
|---|---|---|
| Big bolt | Named in the recipe; tag `metal`: "bolt" is in its name | Unlock and yield |
| Large axle | Named in the recipe; tag `metal`: "axle" is in its name | Unlock and yield |
| Metal sheet | Tag `metal`: "metal" is in its name and "sheet" is in its name | Unlock and yield |
| Stop sign | Tag `metal`: "sign" is in its name | Unlock and yield |
| Yield sign | Tag `metal`: "sign" is in its name | Unlock and yield |

Other items, such as modded scrap, can also work if they have the tag `metal`. Some modded scrap also works because its closest vanilla match is Big bolt or Large axle. See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md).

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
Swing it like a Shovel. If your swing reaches a locked door up to 2.2 m ahead, the door unlocks. The mod doesn't change how fast it swings. Its item weight is at least 1.12, where 1 is weightless.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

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

## How it works with other things
- **[Shovel](Item-Shovel.md) upgrades:** they don't change the hammer. A Shovel at effect level 3 or above hits harder.
- **[Freeze Ray](Item-Freeze-Ray.md):** frozen enemies take double damage from hits that use the game's normal enemy-hit function. The mod's notes say this includes Shovel hits. The hammer is a copy of the Shovel, but we haven't confirmed that its hits count too.

## Related pages
- [Weapons](Weapons.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
