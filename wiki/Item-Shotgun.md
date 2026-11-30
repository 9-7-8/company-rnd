# Shotgun

> **Spoilers:** this page explains how everything works.

## What it does
![Shotgun, on the ground at the Company](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/shotgun.jpg)

*Taken in the game (v81) with an extra light. It uses the game's own model.*

It's a vanilla gun. Upgrades make it do more damage, hold more shells and reload faster.

## At a glance
|  | Default |
|---|---|
| Type | [Vanilla items with upgrades](Upgrading-Vanilla-Items.md) |
| To unlock upgrades | Nothing, so you can upgrade it straight away |
| Upgrades apply to | Every normal copy the crew has or finds |
| Upgrade paths | Effect, Duration, Cooldown |

## How to get it
Get it in the usual way for the game. `CRD STORE` doesn't sell the normal version. You don't unlock its upgrades: put one of the items below on a bench at the Company.

## What you can research it with
These are all the vanilla and Company R&D items in the mod's lists that work, with default settings and no other mods. **Any of them can be mixed.** They all work for every upgrade path.

### Scrap
| Scrap | Why it works | Works for |
|---|---|---|
| Homemade flashbang | Named in the recipe | All its paths |
| Ribcage | Named in the recipe | All its paths |
| [Shotgun](Item-Shotgun.md) | The item itself; tag `gun`: it has the word "shotgun" | All its paths |

Other items, such as modded scrap, can also work if they have the tag `gun`. Some modded scrap also works because its closest vanilla match is Homemade flashbang or Ribcage. See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md).

## Best moons
The best moons for finding any of the scrap listed above, all counted together. They're ranked by how many useful pieces you can expect on one visit. The route cost doesn't change the order.

| Moon | Useful pieces you can expect | Route cost | Most common useful scrap |
|---|---|---|---|
| 7 Dine (from the game's data, not counted in the game) | 33.64 | 600 credits | Ribcage |
| 41 Experimentation | 0.35 | Free | Homemade flashbang |
| 20 Adamance | 0.34 | Free | Homemade flashbang |
| 21 Offense | 0.31 | Free | Homemade flashbang |
| 68 Artifice | 0.29 | 1500 credits | Homemade flashbang |

**[Shotgun](Item-Shotgun.md)** isn't on any moon's normal scrap list, so it isn't counted here. The game may place it, or make it drop, in another way. We haven't confirmed how.

These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out.

## How to use it
Use and reload it in the usual way. You still need Ammo for every shell. The cooldown path shortens the waits during a reload. It doesn't change how often you can fire.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

### Effect
Each hit does 1 more damage at each level above 1. This is added to its normal damage. The game works that out, so the total depends on the shot. Only shots fired by players get the extra damage.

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

### Duration
The Shotgun holds more shells.

| Level | Pieces for this step | Total pieces | Shells it holds |
|---|---|---|---|
| 0 | Start | 0 | 2 |
| 1 | 1 | 1 | 3 |
| 2 | 2 | 3 | 4 |
| 3 | 4 | 7 | 5 |
| 4 | 8 | 15 | 6 |
| 5 | 16 | 31 | 7 |
| 6 | 32 | 63 | 8 |
| 7 | 64 | 127 | 9 |
| 8 | 128 | 255 | 10 |
| 9 | 256 | 511 | 11 |
| 10 | 512 | 1,023 | 12 |

**It goes on after level 10, with no limit.** The step to level 11 takes 1,024 pieces. Each later step takes 2 times as many, up to 1,000,000 pieces for one step.

### Cooldown
It works faster. The vanilla time comes from the game, so the table shows the share of that time it takes.

| Level | Pieces for this step | Total pieces | Waits while reloading |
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
- **[Company Shotgun](Item-Company-Shotgun.md):** this gives you the same kind of Shotgun, so these upgrades apply to it too. Its yield path is separate, and is listed on its own page.
- **[Freeze Ray](Item-Freeze-Ray.md):** frozen enemies take double damage from hits that use the game's normal enemy-hit function. The mod's notes say this includes guns, but we haven't confirmed it for the Shotgun.
- **[Turret SMG](Item-Turret-SMG.md):** Shotgun upgrades don't change it. You can use a Shotgun to research it, though.

## The (stock) version
If the host turns on `BuyStockVersion` (off by default), and the game's store sells the Shotgun, `CRD STORE` also sells a **Shotgun (stock)**. It's a separate item and has no upgrades of its own. It costs the game's normal price, which comes from the game. It doesn't get Shotgun upgrades, except for holding more shells. That upgrade works on every Shotgun. It isn't the normal Shotgun, so the recipe doesn't include it by name.

## Related pages
- [Upgrading vanilla items](Upgrading-Vanilla-Items.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
