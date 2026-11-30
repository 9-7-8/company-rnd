# Jetpack

> **Spoilers:** this page explains how everything works.

## What it does
![Jetpack, on the ground at the Company](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/jetpack.jpg)

*Taken in the game (v81) with an extra light. It uses the game's own model.*

It's a vanilla Jetpack. Upgrades give it more thrust, and make each charge last longer. The bench calls this charge fuel.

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
| Hairdryer | Named in the recipe | All its paths |
| Toy train | Named in the recipe; tag `engine`: it has the word "train" | All its paths |
| V-type engine | Named in the recipe; tag `engine`: it has the word "engine" | All its paths |
| [Cracked jetpack thruster](Item-Cracked-jetpack-thruster.md) | Named in the recipe | All its paths |

### Other items
| Item | Why it works | Works for |
|---|---|---|
| [Jetpack](Item-Jetpack.md) | The item itself | All its paths |

Other items, such as modded scrap, can also work if they have the tag `engine`. Some modded scrap also works because its closest vanilla match is Hairdryer, Toy train or V-type engine. See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md).

## Best moons
The best moons for finding any of the scrap listed above, all counted together. They're ranked by how many useful pieces you can expect on one visit. The route cost doesn't change the order.

| Moon | Useful pieces you can expect | Route cost | Most common useful scrap |
|---|---|---|---|
| 7 Dine (from the game's data, not counted in the game) | 5.96 | 600 credits | [Cracked jetpack thruster](Item-Cracked-jetpack-thruster.md) |
| 68 Artifice | 2.7 | 1500 credits | Hairdryer |
| 8 Titan | 2.7 | 700 credits | V-type engine |
| 21 Offense | 2.41 | Free | V-type engine |
| 85 Rend | 1.86 | 550 credits | Hairdryer |

These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out.

## How to use it
Use and charge it in the usual way. Upgrades work by themselves. **Extra thrust speeds you up more quickly, so be careful.** The mod doesn't change the Jetpack's safety limits.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

### Effect
It gives you more thrust. The table shows how much it increases the Jetpack's acceleration. Its normal thrust, and your final speed, come from the game.

| Level | Pieces for this step | Total pieces | Thrust |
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

| Level | Pieces for this step | Total pieces | Battery (fuel) lasts |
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
- **[Featherfall](Item-Featherfall.md):** it can reduce your damage if the game counts it as a fall. It doesn't prevent other kinds of damage or instant deaths.
- You can also use a Jetpack to research Featherfall, because its name matches the `air` tag.

## The (stock) version
If the host turns on `BuyStockVersion` (off by default), and the game's store sells the Jetpack, `CRD STORE` also sells a **Jetpack (stock)**. It's a separate item and has no upgrades of its own. It costs the game's normal price, which comes from the game. It doesn't get Jetpack upgrades, because it has a different name. It isn't the normal Jetpack, so the recipe doesn't include it by name.

## Related pages
- [Upgrading vanilla items](Upgrading-Vanilla-Items.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
