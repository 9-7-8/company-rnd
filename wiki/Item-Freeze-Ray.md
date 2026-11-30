# Freeze Ray

> **Spoilers:** this page explains how everything works.

## What it does
![Freeze Ray, on the ground at the Company](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/freeze-ray.jpg)

*Taken in the game (v81) with an extra light. The model is [Low Poly Freeze Ray](https://sketchfab.com/3d-models/low-poly-freeze-ray-f4858d8ce737435e9723343f54e24166) by uriuck, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), changed for this mod (see [CREDITS.md](https://github.com/9-7-8/company-rnd/blob/master/CREDITS.md)).*

![A Hoarding bug that has turned blue](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/freeze-ray-in-use.jpg)

*A frozen Hoarding bug. Taken in the game (v81) with an extra light.*

It's a battery gun that chills and slows an enemy, then freezes it after enough hits. Frozen enemies take double damage from hits that use the game's normal enemy-hit function. The beam itself doesn't do any damage.

## At a glance
|  | Default |
|---|---|
| Type | [Weapons](Weapons.md) |
| Price | 220 credits |
| Unlock first | [Arc Rifle](Item-Arc-Rifle.md) |
| To unlock it | 1 accepted piece (below) |
| Wait between shots | 0.8 s |
| Battery per shot at level 0 | 15% |
| Range | 25 m |
| Item weight (1 is weightless) | 1.05 |
| Upgrade paths | Effect, Cooldown |

## How to get it
1. **Unlock it.** Research one piece of anything listed under *What you can research it with*, at a bench at the Company. You need to unlock [Arc Rifle](Item-Arc-Rifle.md) first.
2. **Get one.** Buy it with `CRD STORE` on the ship's terminal, or have a robot make it for free. Bought items come by dropship. Robot-made ones appear at your feet when you take them from the bench.

**Price:** 220 x `PriceMultiplier` (default 1). Upgrades don't change it. See [Buying and making gear](Buying-and-Making-Gear.md).

## What you can research it with
These are all the vanilla and Company R&D items in the mod's lists that work, with default settings and no other mods. **Any of them can be mixed.** They all work for the unlock and for every upgrade path.

### Scrap
| Scrap | Why it works | Works for |
|---|---|---|
| Apparatus | Named in the recipe | Unlock and all its paths |
| Bottles | Tag `chemical`: "bottle" is in its name | Unlock and all its paths |
| Chemical jug | Named in the recipe; tag `chemical`: "chemical" is in its name and "jug" is in its name | Unlock and all its paths |
| Flask | Tag `chemical`: "flask" is in its name | Unlock and all its paths |
| Perfume bottle | Tag `chemical`: "bottle" is in its name | Unlock and all its paths |
| Pill bottle | Tag `chemical`: "bottle" is in its name | Unlock and all its paths |

Other items, such as modded scrap, can also work if they have the tag `chemical`. Some modded scrap also works because its closest vanilla match is Chemical jug. See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md).

## Best moons
The best moons for finding any of the scrap listed above, all counted together. They're ranked by how many useful pieces you can expect on one visit. The route cost doesn't change the order.

| Moon | Useful pieces you can expect | Route cost | Most common useful scrap |
|---|---|---|---|
| 20 Adamance | 2.24 | Free | Bottles |
| 21 Offense | 2.07 | Free | Bottles |
| 220 Assurance | 2.04 | Free | Bottles |
| 8 Titan | 1.99 | 700 credits | Bottles |
| 56 Vow | 1.98 | Free | Bottles |

The game places **Apparatus** separately from normal scrap, so the table doesn't count it.

These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out.

## How to use it
Left-click to fire. A shot hits the closest living enemy along your aim, unless a wall is in the way. Your aim is 0.3 m wide on each side.
- **Chill:** each hit before the freeze starts the chill's 6-second timer again. If that timer runs out, the hit count starts again too.
- **Slow:** for each hit, a chilled enemy loses 20% of the speed it had when the chill began. The slow never sets its speed limit below 0.5, in the game's own units.
- **Freeze:** the last hit you need stuns the enemy. It takes double damage until the freeze ends.

Use the ship's charger to recharge it.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

### Effect
It takes fewer hits to freeze an enemy, but never fewer than 2. The freeze also lasts longer.

| Level | Pieces for this step | Total pieces | Hits to freeze | Frozen for |
|---|---|---|---|---|
| 1 | Start | 0 | 4 | 3 s |
| 2 | 1 | 1 | 3 | 4 s |
| 3 | 2 | 3 | 2 | 5 s |
| 4 | 4 | 7 | 2 (no change) | 6 s |
| 5 | 8 | 15 | 2 (no change) | 7 s |
| 6 | 16 | 31 | 2 (no change) | 8 s |
| 7 | 32 | 63 | 2 (no change) | 9 s |
| 8 | 64 | 127 | 2 (no change) | 10 s |
| 9 | 128 | 255 | 2 (no change) | 11 s |
| 10 | 256 | 511 | 2 (no change) | 12 s |

**It goes on after level 10, with no limit.** The step to level 11 takes 512 pieces. Each later step takes 2 times as many, up to 1,000,000 pieces for one step. Level 1 is what you get when you unlock it, so it doesn't need any more pieces. The unlock's one piece isn't in the total.

### Cooldown
Each shot uses less battery. It doesn't make the gun fire faster. **In 0.5.3 and later,** you get the number of shots in this table. We fired each gun until it was empty at levels 0 to 10, with one player, and they all matched. **In 0.5.2,** the game rounds the charge to a whole percentage after each shot, so you can get more or fewer shots than the table says. At levels 8 to 10, our test stopped the Turret SMG after it had fired more than twice as many, and from the code, those shots were free.

| Level | Pieces for this step | Total pieces | Battery per shot | Shots per full charge |
|---|---|---|---|---|
| 0 | Start | 0 | 15% | 6 |
| 1 | 1 | 1 | 11.25% | 8 |
| 2 | 2 | 3 | 8.44% | 11 |
| 3 | 4 | 7 | 6.33% | 15 |
| 4 | 8 | 15 | 4.75% | 21 |
| 5 | 16 | 31 | 3.56% | 28 |
| 6 | 32 | 63 | 2.67% | 37 |
| 7 | 64 | 127 | 2% | 49 |
| 8 | 128 | 255 | 1.5% | 66 |
| 9 | 256 | 511 | 1.13% | 88 |
| 10 | 512 | 1,023 | 0.84% | 118 |

**It goes on after level 10, with no limit.** The step to level 11 takes 1,024 pieces. Each later step takes 2 times as many, up to 1,000,000 pieces for one step.

## How it works with other things
- **[Turret SMG](Item-Turret-SMG.md) and [Arc Rifle](Item-Arc-Rifle.md):** both do double damage to frozen enemies. Their stuns don't double.
- **Other weapons:** the mod's notes say the double damage also works with the [Shovel](Item-Shovel.md), [Kitchen knife](Item-Kitchen-knife.md) and guns, but we haven't confirmed how each of the game's weapons does its damage.
- **Other stuns:** these don't cause double damage. Only the Freeze Ray's own freeze does.
- **[Specimen Jar](Item-Specimen-Jar.md):** you can catch a small creature from the jar's list while it's frozen. A chill isn't enough, because it isn't a stun.
- **[Arc Rifle](Item-Arc-Rifle.md):** you need to unlock it first.

## Related pages
- [Weapons](Weapons.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
