# Shrink Ray

> **Spoilers:** this page explains how everything works.

## What it does
![Shrink Ray, on the ground at the Company](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/shrink-ray.jpg)

*Taken in the game (v81) with an extra light. The model is [Toy blaster](https://sketchfab.com/3d-models/toy-blaster-a45bd2a5b2c04fbb9bc3c479ba8e8b19) by Madeleinone, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), changed for this mod (see [CREDITS.md](https://github.com/9-7-8/company-rnd/blob/master/CREDITS.md)).*

![A small Hoarding bug beside one of normal size](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/shrink-ray-in-use.jpg)

*A shrunk Hoarding bug beside a normal one. Taken in the game (v81) with an extra light.*

It's a battery gun that makes an enemy half its normal size. The enemy can't move faster than 2.5, in the game's own speed units. The beam itself doesn't do any damage.

## At a glance
|  | Default |
|---|---|
| Type | [Weapons](Weapons.md) |
| Price | 220 credits |
| Unlock first | [Arc Rifle](Item-Arc-Rifle.md) |
| To unlock it | 1 accepted piece (below) |
| Wait between shots | 1 s |
| Battery per shot at level 0 | 20% |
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
| Magnifying glass | Named in the recipe; tag `optics`: "magnif" is in its name | Unlock and all its paths |

### Other items
| Item | Why it works | Works for |
|---|---|---|
| Binoculars | Tag `optics`: "binocular" is in its name. It's in the game's item list, but we don't know a normal way to get one | Unlock and all its paths |

Other items, such as modded scrap, can also work if they have the tag `optics`. Some modded scrap also works because its closest vanilla match is Magnifying glass. See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md).

## Best moons
The best moons for finding any of the scrap listed above, all counted together. They're ranked by how many useful pieces you can expect on one visit. The route cost doesn't change the order.

| Moon | Useful pieces you can expect | Route cost | Most common useful scrap |
|---|---|---|---|
| 68 Artifice | 0.94 | 1500 credits | Magnifying glass |
| 8 Titan | 0.8 | 700 credits | Magnifying glass |
| 85 Rend | 0.69 | 550 credits | Magnifying glass |
| 21 Offense | 0.48 | Free | Magnifying glass |
| 20 Adamance | 0.34 | Free | Magnifying glass |

The game places **Apparatus** separately from normal scrap, so the table doesn't count it.

These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out.

## How to use it
Left-click to fire. A shot hits the closest living enemy along your aim, unless a wall is in the way. Your aim is 0.3 m wide on each side. If you hit a shrunk enemy again, its timer starts again. The times aren't added together. Use the ship's charger to recharge the gun.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

### Effect
The enemy stays shrunk for longer. Its size and speed limit stay the same.

| Level | Pieces for this step | Total pieces | Shrunk for |
|---|---|---|---|
| 1 | Start | 0 | 25 s |
| 2 | 1 | 1 | 35 s |
| 3 | 2 | 3 | 45 s |
| 4 | 4 | 7 | 55 s |
| 5 | 8 | 15 | 65 s |
| 6 | 16 | 31 | 75 s |
| 7 | 32 | 63 | 85 s |
| 8 | 64 | 127 | 95 s |
| 9 | 128 | 255 | 105 s |
| 10 | 256 | 511 | 115 s |

**It goes on after level 10, with no limit.** The step to level 11 takes 512 pieces. Each later step takes 2 times as many, up to 1,000,000 pieces for one step. Level 1 is what you get when you unlock it, so it doesn't need any more pieces. The unlock's one piece isn't in the total.

### Cooldown
Each shot uses less battery. It doesn't make the gun fire faster. **In 0.5.3 and later,** you get the number of shots in this table. We fired each gun until it was empty at levels 0 to 10, with one player, and they all matched. **In 0.5.2,** the game rounds the charge to a whole percentage after each shot, so you can get more or fewer shots than the table says. At levels 8 to 10, our test stopped the Turret SMG after it had fired more than twice as many, and from the code, those shots were free.

| Level | Pieces for this step | Total pieces | Battery per shot | Shots per full charge |
|---|---|---|---|---|
| 0 | Start | 0 | 20% | 5 |
| 1 | 1 | 1 | 15% | 6 |
| 2 | 2 | 3 | 11.25% | 8 |
| 3 | 4 | 7 | 8.44% | 11 |
| 4 | 8 | 15 | 6.33% | 15 |
| 5 | 16 | 31 | 4.75% | 21 |
| 6 | 32 | 63 | 3.56% | 28 |
| 7 | 64 | 127 | 2.67% | 37 |
| 8 | 128 | 255 | 2% | 49 |
| 9 | 256 | 511 | 1.5% | 66 |
| 10 | 512 | 1,023 | 1.13% | 88 |

**It goes on after level 10, with no limit.** The step to level 11 takes 1,024 pieces. Each later step takes 2 times as many, up to 1,000,000 pieces for one step.

## How it works with other things
- **[Specimen Jar](Item-Specimen-Jar.md):** you can catch a small creature from the jar's list while it's shrunk. Shrinking a big creature doesn't let you catch it.
- **[Slime Trap](Item-Slime-Trap.md) and [Freeze Ray](Item-Freeze-Ray.md):** if they slow the same enemy too, each one only ever lowers its speed. They don't replace a lower limit with a higher one.
- **[Arc Rifle](Item-Arc-Rifle.md):** you need to unlock it first.

## Related pages
- [Weapons](Weapons.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
