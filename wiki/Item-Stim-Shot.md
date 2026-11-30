# Stim Shot

> **Spoilers:** this page explains how everything works.

## What it does
![Stim Shot, on the ground at the Company](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/stim-shot.jpg)

*Taken in the game (v81) with an extra light. The model is by GualtierisGG (CC0).*

It fills your stamina and makes you faster for a while.

## At a glance
|  | Default |
|---|---|
| Type | [Usable gear](Usable-Gear.md) |
| Price at duration level 0 | 30 credits |
| Unlock first | Nothing |
| To unlock it | 1 accepted piece (below) |
| Uses at duration level 0 | 1 |
| Wait between uses at cooldown level 0 | 10 s |
| Item weight (1 is weightless) | 1.05 |
| Upgrade paths | Effect, Duration, Yield, Cooldown |

## How to get it
1. **Unlock it.** Research one piece of anything listed under *What you can research it with*, at a bench at the Company.
2. **Get one.** Buy it with `CRD STORE` on the ship's terminal, or have a robot make it for free. Bought items come by dropship. Robot-made ones appear at your feet when you take them from the bench.

**Price:** 30 x (1 + 0.5 x duration level) x `PriceMultiplier` (default 1), rounded to a whole number. An exact half rounds to the nearest even number. See [Buying and making gear](Buying-and-Making-Gear.md).

## What you can research it with
These are all the vanilla and Company R&D items in the mod's lists that work, with default settings and no other mods. **Any of them can be mixed.** They all work for the unlock and for every upgrade path.

### Scrap
| Scrap | Why it works | Works for |
|---|---|---|
| Bottles | Tag `chemical`: "bottle" is in its name | Unlock and all its paths |
| Chemical jug | Named in the recipe; tag `chemical`: "chemical" is in its name and "jug" is in its name | Unlock and all its paths |
| Flask | Named in the recipe; tag `chemical`: "flask" is in its name | Unlock and all its paths |
| Perfume bottle | Tag `chemical`: "bottle" is in its name | Unlock and all its paths |
| Pill bottle | Tag `chemical`: "bottle" is in its name | Unlock and all its paths |

Other items, such as modded scrap, can also work if they have the tag `chemical`. Some modded scrap also works because its closest vanilla match is Chemical jug or Flask. See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md).

## Best moons
The best moons for finding any of the scrap listed above, all counted together. They're ranked by how many useful pieces you can expect on one visit. The route cost doesn't change the order.

| Moon | Useful pieces you can expect | Route cost | Most common useful scrap |
|---|---|---|---|
| 20 Adamance | 2.24 | Free | Bottles |
| 21 Offense | 2.07 | Free | Bottles |
| 220 Assurance | 2.04 | Free | Bottles |
| 8 Titan | 1.99 | 700 credits | Bottles |
| 56 Vow | 1.98 | Free | Bottles |

These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out.

## How to use it
Hold it and left-click. Your stamina fills up, then doesn't drop below 60% until the effect ends. Your view also shakes, then wobbles for a moment. If you die, the effect ends.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

### Effect
You're faster, and it lasts longer. The speed boost is added to the speed you had when you used it. Your actual speed depends on the game.

| Level | Pieces for this step | Total pieces | Extra speed | Lasts |
|---|---|---|---|---|
| 1 | Start | 0 | 15% | 8 s |
| 2 | 1 | 1 | 30% | 10 s |
| 3 | 2 | 3 | 45% | 12 s |
| 4 | 4 | 7 | 60% | 14 s |
| 5 | 8 | 15 | 75% | 16 s |
| 6 | 16 | 31 | 90% | 18 s |
| 7 | 32 | 63 | 105% | 20 s |
| 8 | 64 | 127 | 120% | 22 s |
| 9 | 128 | 255 | 135% | 24 s |
| 10 | 256 | 511 | 150% | 26 s |

**It goes on after level 10, with no limit.** The step to level 11 takes 512 pieces. Each later step takes 2 times as many, up to 1,000,000 pieces for one step. Level 1 is what you get when you unlock it, so it doesn't need any more pieces. The unlock's one piece isn't in the total.

### Duration
Each item has more uses, and costs more. The number of uses is set when an item is first used.

| Level | Pieces for this step | Total pieces | Uses per item | Price |
|---|---|---|---|---|
| 0 | Start | 0 | 1 | 30 |
| 1 | 1 | 1 | 3 | 45 |
| 2 | 2 | 3 | 5 | 60 |
| 3 | 4 | 7 | 7 | 75 |
| 4 | 8 | 15 | 9 | 90 |
| 5 | 16 | 31 | 11 | 105 |
| 6 | 32 | 63 | 13 | 120 |
| 7 | 64 | 127 | 15 | 135 |
| 8 | 128 | 255 | 17 | 150 |
| 9 | 256 | 511 | 19 | 165 |
| 10 | 512 | 1,023 | 21 | 180 |
| 11 | 1,024 | 2,047 | Unlimited | 195 |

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
| 0 | Start | 0 | 10 s |
| 1 | 1 | 1 | 7 s |
| 2 | 2 | 3 | 4.9 s |
| 3 | 4 | 7 | 3.43 s |
| 4 | 8 | 15 | 2.4 s |
| 5 | 16 | 31 | 1.68 s |
| 6 | 32 | 63 | 1.18 s |
| 7 | 64 | 127 | 1 s |

**Level 7 is the last one.** You can't research this path any further.

## How it works with other things
- **More than one dose:** if you use another before the first one ends, their speed boosts multiply. For example, two level 1 doses make you 1.15 x 1.15 = 1.3225 times as fast. Each one still ends at its own time.
- **[Hoarding Exoskeleton](Item-Hoarding-Exoskeleton.md):** that makes your items feel lighter. The Stim Shot changes your movement speed instead, so they work separately. The game decides how both affect your final speed.

## Related pages
- [Usable gear](Usable-Gear.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
