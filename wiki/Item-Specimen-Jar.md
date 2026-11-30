# Specimen Jar

> **Spoilers:** this page explains how everything works.

## What it does
![Specimen Jar, on the ground at the Company](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/specimen-jar.jpg)

*Taken in the game (v81) with an extra light. The model is by CreativeTrio (CC0).*

It catches small creatures as specimens, and takes tissue samples from big ones. You can research or sell what you get.

## At a glance
|  | Default |
|---|---|
| Type | [Specimen Jar and specimen gear](Specimens.md) |
| Price at duration level 0 | 60 credits |
| Unlock first | Nothing |
| To unlock it | 1 accepted piece (below) |
| Uses at duration level 0 | 1 |
| Wait between uses at cooldown level 0 | 2 s |
| Item weight (1 is weightless) | 1.05 |
| Upgrade paths | Effect, Duration, Yield, Cooldown |

## How to get it
1. **Unlock it.** Research one piece of anything listed under *What you can research it with*, at a bench at the Company.
2. **Get one.** Buy it with `CRD STORE` on the ship's terminal, or have a robot make it for free. Bought items come by dropship. Robot-made ones appear at your feet when you take them from the bench.

**Price:** 60 x (1 + 0.5 x duration level) x `PriceMultiplier` (default 1), rounded to a whole number. An exact half rounds to the nearest even number. See [Buying and making gear](Buying-and-Making-Gear.md).

## What you can research it with
These are all the vanilla and Company R&D items in the mod's lists that work, with default settings and no other mods. **Any of them can be mixed.** They all work for the unlock and for every upgrade path.

### Scrap
| Scrap | Why it works | Works for |
|---|---|---|
| Jar of pickles | Named in the recipe | Unlock and all its paths |

There's no tag for this, but a modded item works if it has a name that's in the recipe. Some modded scrap also works because its closest vanilla match is Jar of pickles. See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md).

## Best moons
The best moons for finding any of the scrap listed above, all counted together. They're ranked by how many useful pieces you can expect on one visit. The route cost doesn't change the order.

| Moon | Useful pieces you can expect | Route cost | Most common useful scrap |
|---|---|---|---|
| 68 Artifice | 0.74 | 1500 credits | Jar of pickles |
| 56 Vow | 0.41 | Free | Jar of pickles |
| 220 Assurance | 0.33 | Free | Jar of pickles |
| 20 Adamance | 0.32 | Free | Jar of pickles |
| 8 Titan | 0.26 | 700 credits | Jar of pickles |

These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out.

## How to use it
Get close to the creature, point towards it and left-click. It can be up to 55 degrees from the middle of your view. The item appears at your feet.
- **Small creatures:** they need to be dead, stunned or shrunk until the jar is at effect level 3. The creature is removed from the moon.
- **Big creatures:** they need to be alive, but not stunned. Each one only gives one sample, and stays where it is.

The jar only checks the closest creature it can reach. If it can't use that one, it doesn't try another. A failed try doesn't use up one of its uses, and you only have to wait 0.5 seconds.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

### Effect
You can reach further. From level 3, you can also catch small creatures while they're awake. You can always reach big creatures from 2 m further away than small ones.

| Level | Pieces for this step | Total pieces | Reach, small creatures | Reach, big creatures | Catches small ones awake |
|---|---|---|---|---|---|
| 1 | Start | 0 | 2.6 m | 4.6 m | No |
| 2 | 1 | 1 | 3 m | 5 m | No |
| 3 | 2 | 3 | 3.4 m | 5.4 m | Yes |
| 4 | 4 | 7 | 3.8 m | 5.8 m | Yes |
| 5 | 8 | 15 | 4.2 m | 6.2 m | Yes |
| 6 | 16 | 31 | 4.6 m | 6.6 m | Yes |
| 7 | 32 | 63 | 5 m | 7 m | Yes |
| 8 | 64 | 127 | 5.4 m | 7.4 m | Yes |
| 9 | 128 | 255 | 5.8 m | 7.8 m | Yes |
| 10 | 256 | 511 | 6.2 m | 8.2 m | Yes |

**It goes on after level 10, with no limit.** The step to level 11 takes 512 pieces. Each later step takes 2 times as many, up to 1,000,000 pieces for one step. Level 1 is what you get when you unlock it, so it doesn't need any more pieces. The unlock's one piece isn't in the total.

### Duration
Each item has more uses, and costs more. The number of uses is set when an item is first used.

| Level | Pieces for this step | Total pieces | Uses per item | Price |
|---|---|---|---|---|
| 0 | Start | 0 | 1 | 60 |
| 1 | 1 | 1 | 3 | 90 |
| 2 | 2 | 3 | 5 | 120 |
| 3 | 4 | 7 | 7 | 150 |
| 4 | 8 | 15 | 9 | 180 |
| 5 | 16 | 31 | 11 | 210 |
| 6 | 32 | 63 | 13 | 240 |
| 7 | 64 | 127 | 15 | 270 |
| 8 | 128 | 255 | 17 | 300 |
| 9 | 256 | 511 | 19 | 330 |
| 10 | 512 | 1,023 | 21 | 360 |
| 11 | 1,024 | 2,047 | Unlimited | 390 |

**Level 11 is the last one.** You can't research this path any further.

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

### Cooldown
You don't wait as long between uses. The wait is never less than 1 second.

| Level | Pieces for this step | Total pieces | Wait between uses |
|---|---|---|---|
| 0 | Start | 0 | 2 s |
| 1 | 1 | 1 | 1.4 s |
| 2 | 2 | 3 | 1 s |

**Level 2 is the last one.** You can't research this path any further.

## How it works with other things
- **[Shrink Ray](Item-Shrink-Ray.md):** you can catch a small creature from the list while it's shrunk.
- **[Scare Horn](Item-Scare-Horn.md), [Stasis Mine](Item-Stasis-Mine.md), [Arc Rifle](Item-Arc-Rifle.md) and [Freeze Ray](Item-Freeze-Ray.md):** you can catch one while it's stunned by one of these. The Freeze Ray needs to freeze it first, because a chill isn't a stun.
- **[Stun grenade](Item-Stun-grenade.md) upgrades:** their extra stun works too.
- [Specimens](Specimens.md) lists the 7 small creatures and 4 big ones it works with.

## Related pages
- [Specimens](Specimens.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
