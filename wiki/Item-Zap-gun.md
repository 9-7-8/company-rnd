# Zap gun

> **Spoilers:** this page explains how everything works.

## What it does
![Zap gun, on the ground at the Company](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/zap-gun.jpg)

*Taken in the game (v81) with an extra light. It uses the game's own model.*

It's a vanilla stun gun. Upgrades shorten its scanning and lock-on waits, and make its battery last longer.

## At a glance
|  | Default |
|---|---|
| Type | [Vanilla items with upgrades](Upgrading-Vanilla-Items.md) |
| To unlock upgrades | Nothing, so you can upgrade it straight away |
| Upgrades apply to | Every normal copy the crew has or finds |
| Upgrade paths | Effect, Duration |

## How to get it
Get it in the usual way for the game. `CRD STORE` doesn't sell the normal version. You don't unlock its upgrades: put one of the items below on a bench at the Company.

## What you can research it with
These are all the vanilla and Company R&D items in the mod's lists that work, with default settings and no other mods. **Any of them can be mixed.** They all work for every upgrade path.

### Scrap
| Scrap | Why it works | Works for |
|---|---|---|
| Gold bar | Named in the recipe; tag `precious`: it has the word "gold" | All its paths |
| Golden cup | Named in the recipe; tag `precious`: it has the word "golden" | All its paths |
| Hive | Named in the recipe | All its paths |
| Ring | Named in the recipe; tag `precious`: it has the word "ring" | All its paths |
| Toy robot | Named in the recipe | All its paths |

### Other items
| Item | Why it works | Works for |
|---|---|---|
| [Zap gun](Item-Zap-gun.md) | The item itself | All its paths |

Other items, such as modded scrap, can also work if they have the tag `precious`. Some modded scrap also works because its closest vanilla match is Gold bar, Golden cup, Hive, Ring or Toy robot. See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md).

## Best moons
The best moons for finding any of the scrap listed above, all counted together. They're ranked by how many useful pieces you can expect on one visit. The route cost doesn't change the order.

| Moon | Useful pieces you can expect | Route cost | Most common useful scrap |
|---|---|---|---|
| 68 Artifice | 4.31 | 1500 credits | Toy robot |
| 8 Titan | 2.86 | 700 credits | Toy robot |
| 85 Rend | 1.76 | 550 credits | Toy robot |
| 5 Embrion | 0.75 | 150 credits | Toy robot |
| 21 Offense | 0.22 | Free | Toy robot |

The game places **Hive** separately from normal scrap, so the table doesn't count it.

These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out.

## How to use it
Use and charge it in the usual way. Upgrades work by themselves. The effect path doesn't change its damage or range.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

### Effect
Its scanning and lock-on waits get shorter. The normal waits come from the game, so the table shows the share of each one that's left.

| Level | Pieces for this step | Total pieces | Speed | Scanning and lock-on waits |
|---|---|---|---|---|
| 1 | Start | 0 | 100% of vanilla | 100% of vanilla |
| 2 | 1 | 1 | 125% of vanilla | 80% of vanilla |
| 3 | 2 | 3 | 150% of vanilla | 66.67% of vanilla |
| 4 | 4 | 7 | 175% of vanilla | 57.14% of vanilla |
| 5 | 8 | 15 | 200% of vanilla | 50% of vanilla |
| 6 | 16 | 31 | 225% of vanilla | 44.44% of vanilla |
| 7 | 32 | 63 | 250% of vanilla | 40% of vanilla |
| 8 | 64 | 127 | 275% of vanilla | 36.36% of vanilla |
| 9 | 128 | 255 | 300% of vanilla | 33.33% of vanilla |
| 10 | 256 | 511 | 325% of vanilla | 30.77% of vanilla |

**It goes on after level 10, with no limit.** The step to level 11 takes 512 pieces. Each later step takes 2 times as many, up to 1,000,000 pieces for one step. Level 1 is the same as vanilla.

### Duration
It lasts longer. The vanilla time comes from the game, so the table shows how many times longer it is.

| Level | Pieces for this step | Total pieces | Battery lasts |
|---|---|---|---|
| 0 | Start | 0 | 1x as long |
| 1 | 1 | 1 | 1.5x as long |
| 2 | 2 | 3 | 2x as long |
| 3 | 4 | 7 | 2.5x as long |
| 4 | 8 | 15 | 3x as long |
| 5 | 16 | 31 | 3.5x as long |
| 6 | 32 | 63 | 4x as long |
| 7 | 64 | 127 | 4.5x as long |
| 8 | 128 | 255 | 5x as long |
| 9 | 256 | 511 | 5.5x as long |
| 10 | 512 | 1,023 | 6x as long |

**It goes on after level 10, with no limit.** The step to level 11 takes 1,024 pieces. Each later step takes 2 times as many, up to 1,000,000 pieces for one step.

## How it works with other things
- **[Arc Rifle](Item-Arc-Rifle.md), [Shrink Ray](Item-Shrink-Ray.md) and [Freeze Ray](Item-Freeze-Ray.md):** Zap gun upgrades don't change these battery guns.
- **[Specimen Jar](Item-Specimen-Jar.md):** you can catch a small creature from the jar's list while the game counts it as stunned.

## The (stock) version
If the host turns on `BuyStockVersion` (off by default), and the game's store sells the Zap gun, `CRD STORE` also sells a **Zap gun (stock)**. It's a separate item and has no upgrades of its own. It costs the game's normal price, which comes from the game. It doesn't get Zap gun upgrades, because it has a different name. It isn't the normal Zap gun, so the recipe doesn't include it by name.

## Related pages
- [Upgrading vanilla items](Upgrading-Vanilla-Items.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
