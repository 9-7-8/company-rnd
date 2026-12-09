# Kitchen knife

> **Spoilers:** this page explains how everything works.

## What it does
![Kitchen knife, on the ground at the Company](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/kitchen-knife.jpg)

*Taken in the game (v81) with an extra light. It uses the game's own model.*

It's a vanilla melee weapon. Upgrades make it hit harder, and let it do damage again sooner.

## At a glance
|  | Default |
|---|---|
| Type | [Vanilla items with upgrades](Upgrading-Vanilla-Items.md) |
| To unlock upgrades | Nothing, so you can upgrade it straight away |
| Upgrades apply to | Every normal copy the crew has or finds |
| Upgrade paths | Effect, Cooldown |

## How to get it
Get it in the usual way for the game, or research the [Company Knife](Item-Company-Knife.md): then `CRD STORE` sells this knife with no limit. You don't unlock its upgrades: put one of the items below on a bench at the Company.

## What you can research it with
These are all the vanilla and Company R&D items in the mod's lists that work, with default settings and no other mods. **Any of them can be mixed.** They all work for every upgrade path.

### Scrap
| Scrap | Why it works | Works for |
|---|---|---|
| Bone | Named in the recipe | All its paths |
| Cookie pan | Named in the recipe | All its paths |
| Egg beater | Named in the recipe | All its paths |
| [Kitchen knife](Item-Kitchen-knife.md) | The item itself; tag `blade`: it has the word "knife" | All its paths |
| Teeth | Named in the recipe; tag `blade`: it has the word "teeth" | All its paths |

Other items, such as modded scrap, can also work if they have the tag `blade`. Some modded scrap also works because its closest vanilla match is Bone, Cookie pan, Egg beater or Teeth. See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md).

## Best moons
The best moons for finding any of the scrap listed above, all counted together. They're ranked by how many useful pieces you can expect on one visit. The route cost doesn't change the order.

| Moon | Useful pieces you can expect | Route cost | Most common useful scrap |
|---|---|---|---|
| 7 Dine (an average that includes hard-to-reach scrap) | 33.64 | 600 credits | Bone |
| 56 Vow | 1.6 | Free | Egg beater |
| 20 Adamance | 1.45 | Free | Egg beater |
| 220 Assurance | 1.38 | Free | Cookie pan |
| 5 Embrion | 1.12 | 150 credits | Cookie pan |

**[Kitchen knife](Item-Kitchen-knife.md)** isn't on any moon's normal scrap list, so it isn't counted here. The game may place it, or make it drop, in another way. We haven't confirmed how.

These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out.

## How to use it
Use it in the usual way. Upgrades work by themselves. The cooldown path shortens the wait before it can do damage again, but doesn't change its animation. Stabbing too soon still won't do any damage.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

### Effect
It does 1 more damage per hit at each level above 1. This is added to its normal damage, which comes from the game and is rounded to a whole number.

| Level | Pieces for this step | Total pieces | Extra damage per hit |
|---|---|---|---|
| 1 | Start | 0 | 0 |
| 2 | 1 | 1 | 1 |
| 3 | 2 | 3 | 2 |
| 4 | 4 | 7 | 3 |
| 5 | 8 | 15 | 4 |
| 6 | 16 | 31 | 5 |
| 7 | 32 | 63 | 6 |
| 8 | 64 | 127 | 7 |
| 9 | 128 | 255 | 8 |
| 10 | 256 | 511 | 9 |

**It goes on after level 10, with no limit.** The step to level 11 takes 512 pieces. Each later step takes 2 times as many, up to 1,000,000 pieces for one step. Level 1 is the same as vanilla.

### Cooldown
It works faster. The vanilla time comes from the game, so the table shows the share of that time it takes. The seconds use the 0.43 s wait in the mod's code.

| Level | Pieces for this step | Total pieces | Wait before it can deal damage again | The same wait, from 0.43 s |
|---|---|---|---|---|
| 0 | Start | 0 | 100% of vanilla | 0.43 s |
| 1 | 1 | 1 | 80% of vanilla | 0.34 s |
| 2 | 2 | 3 | 64% of vanilla | 0.28 s |
| 3 | 4 | 7 | 51.2% of vanilla | 0.22 s |
| 4 | 8 | 15 | 40.96% of vanilla | 0.18 s |
| 5 | 16 | 31 | 32.77% of vanilla | 0.14 s |
| 6 | 32 | 63 | 26.21% of vanilla | 0.11 s |
| 7 | 64 | 127 | 20.97% of vanilla | 0.09 s |
| 8 | 128 | 255 | 16.78% of vanilla | 0.07 s |
| 9 | 256 | 511 | 13.42% of vanilla | 0.06 s |
| 10 | 512 | 1,023 | 10.74% of vanilla | 0.05 s |

**It goes on after level 10, with no limit.** The step to level 11 takes 1,024 pieces. Each later step takes 2 times as many, up to 1,000,000 pieces for one step.

## How it works with other things
- **[Freeze Ray](Item-Freeze-Ray.md):** the mod's notes say that knife hits do double damage to frozen enemies. We haven't confirmed it in the game's own code.
- **[Shovel](Item-Shovel.md):** their upgrades are separate.

## The (stock) version
If the host turns on `BuyStockVersion` (off by default), and the game's store sells the Kitchen knife, `CRD STORE` also sells a **Kitchen knife (stock)**. It's a separate item and has no upgrades of its own. It costs the game's normal price, which comes from the game. It doesn't get Kitchen knife upgrades, because it has a different name. It isn't the normal Kitchen knife, so the recipe doesn't include it by name.

## Related pages
- [Upgrading vanilla items](Upgrading-Vanilla-Items.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
