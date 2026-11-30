# Pro-flashlight

> **Spoilers:** this page explains how everything works.

## What it does
![Pro-flashlight, on the ground at the Company](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/pro-flashlight.jpg)

*Taken in the game (v81) with an extra light. It uses the game's own model.*

It's a vanilla light. Upgrades make it brighter, make its light reach further, and make its battery last longer.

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
| Fancy lamp | Tag `lighting`: it has the word "lamp" | All its paths |
| Laser pointer | Named in the recipe | All its paths |
| Magnifying glass | Named in the recipe | All its paths |

### Other items
| Item | Why it works | Works for |
|---|---|---|
| [Pro-flashlight](Item-Pro-flashlight.md) | The item itself | All its paths |

Other items, such as modded scrap, can also work if they have the tag `lighting`. Some modded scrap also works because its closest vanilla match is Laser pointer or Magnifying glass. See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md).

## Best moons
The best moons for finding any of the scrap listed above, all counted together. They're ranked by how many useful pieces you can expect on one visit. The route cost doesn't change the order.

| Moon | Useful pieces you can expect | Route cost | Most common useful scrap |
|---|---|---|---|
| 68 Artifice | 2.34 | 1500 credits | Fancy lamp |
| 8 Titan | 1.99 | 700 credits | Fancy lamp |
| 85 Rend | 1.76 | 550 credits | Fancy lamp |
| 21 Offense | 0.72 | Free | Magnifying glass |
| 20 Adamance | 0.47 | Free | Magnifying glass |

These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out.

## How to use it
Use and charge it in the usual way. Upgrades work by themselves.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

### Effect
The light gets brighter and reaches further, by the same percentage. Its normal brightness and range come from the game.

| Level | Pieces for this step | Total pieces | Light range and brightness |
|---|---|---|---|
| 1 | Start | 0 | 100% of vanilla |
| 2 | 1 | 1 | 125% of vanilla |
| 3 | 2 | 3 | 150% of vanilla |
| 4 | 4 | 7 | 175% of vanilla |
| 5 | 8 | 15 | 200% of vanilla |
| 6 | 16 | 31 | 225% of vanilla |
| 7 | 32 | 63 | 250% of vanilla |
| 8 | 64 | 127 | 275% of vanilla |
| 9 | 128 | 255 | 300% of vanilla |
| 10 | 256 | 511 | 325% of vanilla |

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
- **[Flashlight](Item-Flashlight.md):** it has its own upgrades, so upgrading one doesn't upgrade the other.
- **[Headlamp](Item-Headlamp.md):** Pro-flashlight upgrades don't change it. You can use a Pro-flashlight to research the Headlamp or [Flare Pack](Item-Flare-Pack.md), though.

## The (stock) version
If the host turns on `BuyStockVersion` (off by default), and the game's store sells the Pro-flashlight, `CRD STORE` also sells a **Pro-flashlight (stock)**. It's a separate item and has no upgrades of its own. It costs the game's normal price, which comes from the game. It doesn't get Pro-flashlight upgrades, because it has a different name. It isn't the normal Pro-flashlight, so the recipe doesn't include it by name.

## Related pages
- [Upgrading vanilla items](Upgrading-Vanilla-Items.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
