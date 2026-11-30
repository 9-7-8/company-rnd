# TZP-Inhalant

> **Spoilers:** this page explains how everything works.

## What it does
![TZP-Inhalant, on the ground at the Company](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/tzp-inhalant.jpg)

*Taken in the game (v81) with an extra light. It uses the game's own model.*

It's a vanilla inhalant. Upgrades make each can last longer.

## At a glance
|  | Default |
|---|---|
| Type | [Vanilla items with upgrades](Upgrading-Vanilla-Items.md) |
| To unlock upgrades | Nothing, so you can upgrade it straight away |
| Upgrades apply to | Every normal copy the crew has or finds |
| Upgrade paths | Duration |

## How to get it
Get it in the usual way for the game. `CRD STORE` doesn't sell the normal version. You don't unlock its upgrades: put one of the items below on a bench at the Company.

## What you can research it with
These are all the vanilla and Company R&D items in the mod's lists that work, with default settings and no other mods. **Any of them can be mixed.** They all work for its upgrade path.

### Scrap
| Scrap | Why it works | Works for |
|---|---|---|
| Candy | Named in the recipe; tag `medicine`: it has the word "candy" | Duration |
| Heart | Named in the recipe; tag `medicine`: it has the word "heart" | Duration |
| Perfume bottle | Named in the recipe; tag `medicine`: it has the word "perfume" | Duration |
| Pill bottle | Named in the recipe; tag `medicine`: it has the word "pill" | Duration |
| Red soda | Named in the recipe; tag `medicine`: it has the word "soda" | Duration |

### Other items
| Item | Why it works | Works for |
|---|---|---|
| [TZP-Inhalant](Item-TZP-Inhalant.md) | The item itself | Duration |

Other items, such as modded scrap, can also work if they have the tag `medicine`. Some modded scrap also works because its closest vanilla match is Candy, Heart, Perfume bottle, Pill bottle or Red soda. See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md).

## Best moons
The best moons for finding any of the scrap listed above, all counted together. They're ranked by how many useful pieces you can expect on one visit. The route cost doesn't change the order.

| Moon | Useful pieces you can expect | Route cost | Most common useful scrap |
|---|---|---|---|
| 7 Dine (from the game's data, not counted in the game) | 2.55 | 600 credits | Heart |
| 8 Titan | 2.15 | 700 credits | Red soda |
| 85 Rend | 1.42 | 550 credits | Perfume bottle |
| 68 Artifice | 1.09 | 1500 credits | Red soda |
| 220 Assurance | 0.2 | Free | Red soda |

These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out.

## How to use it
Use it in the usual way. While you're holding it, upgrades make the can empty more slowly. They don't make its effects stronger.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

### Duration
It lasts longer. The vanilla time comes from the game, so the table shows how many times longer it is.

| Level | Pieces for this step | Total pieces | Each can lasts |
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
- **[Stim Shot](Item-Stim-Shot.md):** this is a separate item. TZP-Inhalant upgrades don't change it. The mod hasn't got a rule for using both together, so what happens depends on the game.

## The (stock) version
If the host turns on `BuyStockVersion` (off by default), and the game's store sells the TZP-Inhalant, `CRD STORE` also sells a **TZP-Inhalant (stock)**. It's a separate item and has no upgrades of its own. It costs the game's normal price, which comes from the game. It doesn't get TZP-Inhalant upgrades, because it has a different name. It isn't the normal TZP-Inhalant, so the recipe doesn't include it by name.

## Related pages
- [Upgrading vanilla items](Upgrading-Vanilla-Items.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
