# Shovel

> **Spoilers:** this page explains how everything works.

## What it does
![Shovel, on the ground at the Company](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/shovel.jpg)

*Taken in the game (v81) with an extra light. It uses the game's own model.*

It's a vanilla melee weapon. Upgrades make it hit harder, and shorten the waits while you raise it to swing.

## At a glance
|  | Default |
|---|---|
| Type | [Vanilla items with upgrades](Upgrading-Vanilla-Items.md) |
| To unlock upgrades | Nothing, so you can upgrade it straight away |
| Upgrades apply to | Every normal copy the crew has or finds |
| Upgrade paths | Effect, Cooldown |

## How to get it
Get it in the usual way for the game. `CRD STORE` doesn't sell the normal version. You don't unlock its upgrades: put one of the items below on a bench at the Company.

## What you can research it with
These are all the vanilla and Company R&D items in the mod's lists that work, with default settings and no other mods. **Any of them can be mixed.** They all work for every upgrade path.

### Scrap
| Scrap | Why it works | Works for |
|---|---|---|
| Dust pan | Named in the recipe | All its paths |
| Garbage lid | Named in the recipe | All its paths |
| Stop sign | Named in the recipe | All its paths |
| Yield sign | Named in the recipe | All its paths |

### Other items
| Item | Why it works | Works for |
|---|---|---|
| [Shovel](Item-Shovel.md) | The item itself | All its paths |

Other items, such as modded scrap, can also work if they have the tag `digging`. Some modded scrap also works because its closest vanilla match is Dust pan, Garbage lid, Stop sign or Yield sign. See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md).

## Best moons
The best moons for finding any of the scrap listed above, all counted together. They're ranked by how many useful pieces you can expect on one visit. The route cost doesn't change the order.

| Moon | Useful pieces you can expect | Route cost | Most common useful scrap |
|---|---|---|---|
| 21 Offense | 2.07 | Free | Garbage lid |
| 220 Assurance | 1.36 | Free | Stop sign |
| 56 Vow | 1.26 | Free | Stop sign |
| 20 Adamance | 1.21 | Free | Stop sign |
| 61 March | 0.91 | Free | Stop sign |

These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out.

## How to use it
Use it in the usual way. Upgrades work by themselves. The cooldown path only changes the waits while you raise the Shovel, so the whole swing doesn't get faster by the same amount.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

### Effect
Its hit strength goes up by 1 at each level. How much health an enemy has comes from the game.

| Level | Pieces for this step | Total pieces | Hit strength |
|---|---|---|---|
| 1 | Start | 0 | 1 |
| 2 | 1 | 1 | 2 |
| 3 | 2 | 3 | 3 |
| 4 | 4 | 7 | 4 |
| 5 | 8 | 15 | 5 |
| 6 | 16 | 31 | 6 |
| 7 | 32 | 63 | 7 |
| 8 | 64 | 127 | 8 |
| 9 | 128 | 255 | 9 |
| 10 | 256 | 511 | 10 |

**It goes on after level 10, with no limit.** The step to level 11 takes 512 pieces. Each later step takes 2 times as many, up to 1,000,000 pieces for one step. Level 1 is the same as vanilla.

### Cooldown
It works faster. The vanilla time comes from the game, so the table shows the share of that time it takes.

| Level | Pieces for this step | Total pieces | Waits while raising it |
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
- **[Breaching Hammer](Item-Breaching-Hammer.md):** Shovel upgrades don't change it. The hammer's hit strength stays at 2, so a Shovel matches it at effect level 2 and beats it from level 3.
- **[Freeze Ray](Item-Freeze-Ray.md):** the mod's notes say that Shovel hits do double damage to frozen enemies. We haven't confirmed it in the game's own code.

## The (stock) version
If the host turns on `BuyStockVersion` (off by default), and the game's store sells the Shovel, `CRD STORE` also sells a **Shovel (stock)**. It's a separate item and has no upgrades of its own. It costs the game's normal price, which comes from the game. It doesn't get Shovel upgrades, because it has a different name. It isn't the normal Shovel, so the recipe doesn't include it by name.

## Related pages
- [Upgrading vanilla items](Upgrading-Vanilla-Items.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
