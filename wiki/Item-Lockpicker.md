# Lockpicker

> **Spoilers:** this page explains how everything works.

## What it does
![Lockpicker, on the ground at the Company](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/lockpicker.jpg)

*Taken in the game (v81) with an extra light. It uses the game's own model.*

It's a vanilla tool that unlocks doors. Upgrades make it pick locks faster.

## At a glance
|  | Default |
|---|---|
| Type | [Vanilla items with upgrades](Upgrading-Vanilla-Items.md) |
| To unlock upgrades | Nothing, so you can upgrade it straight away |
| Upgrades apply to | Every normal copy the crew has or finds |
| Upgrade paths | Cooldown |

## How to get it
Get it in the usual way for the game. `CRD STORE` doesn't sell the normal version. You don't unlock its upgrades: put one of the items below on a bench at the Company.

## What you can research it with
These are all the vanilla and Company R&D items in the mod's lists that work, with default settings and no other mods. **Any of them can be mixed.** They all work for its upgrade path.

### Scrap
| Scrap | Why it works | Works for |
|---|---|---|
| Big bolt | Named in the recipe | Cooldown |
| Gift | Named in the recipe; tag `lock`: it has the word "gift" | Cooldown |
| Hand | Named in the recipe | Cooldown |
| Toy cube | Named in the recipe; tag `lock`: it has the word "cube" | Cooldown |

### Other items
| Item | Why it works | Works for |
|---|---|---|
| [Lockpicker](Item-Lockpicker.md) | The item itself | Cooldown |

Other items, such as modded scrap, can also work if they have the tag `lock`. Some modded scrap also works because its closest vanilla match is Big bolt, Gift, Hand or Toy cube. See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md).

## Best moons
The best moons for finding any of the scrap listed above, all counted together. They're ranked by how many useful pieces you can expect on one visit. The route cost doesn't change the order.

| Moon | Useful pieces you can expect | Route cost | Most common useful scrap |
|---|---|---|---|
| 7 Dine (from the game's data, not counted in the game) | 42.58 | 600 credits | Hand |
| 21 Offense | 3.04 | Free | Big bolt |
| 8 Titan | 2.7 | 700 credits | Big bolt |
| 61 March | 2.09 | Free | Big bolt |
| 5 Embrion | 1.89 | 150 credits | Big bolt |

These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out.

## How to use it
Use it in the usual way. Upgrades speed up every lock while it's being picked. How long that normally takes comes from the game.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

### Cooldown
It works faster. The vanilla time comes from the game, so the table shows the share of that time it takes.

| Level | Pieces for this step | Total pieces | Time to pick a lock |
|---|---|---|---|
| 0 | Start | 0 | 100% of vanilla |
| 1 | 1 | 1 | 80% of vanilla |
| 2 | 2 | 3 | 64% of vanilla |
| 3 | 4 | 7 | 51.2% of vanilla |
| 4 | 8 | 15 | 40.96% of vanilla |
| 5 | 16 | 31 | 32.77% of vanilla |
| 6 | 32 | 63 | 26.21% of vanilla |
| 7 | 64 | 127 | 20.97% of vanilla |
| 8 | 128 | 255 | 16.78% of vanilla |
| 9 | 256 | 511 | 13.42% of vanilla |
| 10 | 512 | 1,023 | 10.74% of vanilla |

**It goes on after level 10, with no limit.** The step to level 11 takes 1,024 pieces. Each later step takes 2 times as many, up to 1,000,000 pieces for one step.

## How it works with other things
- **[Breaching Hammer](Item-Breaching-Hammer.md):** it can also unlock doors. Lockpicker upgrades don't change it.

## The (stock) version
If the host turns on `BuyStockVersion` (off by default), and the game's store sells the Lockpicker, `CRD STORE` also sells a **Lockpicker (stock)**. It's a separate item and has no upgrades of its own. It costs the game's normal price, which comes from the game. There's one exception. Lockpicker upgrades speed up every lock being picked, so a (stock) Lockpicker is faster too. It isn't the normal Lockpicker, so the recipe doesn't include it by name.

## Related pages
- [Upgrading vanilla items](Upgrading-Vanilla-Items.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
