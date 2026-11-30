# Arc Rifle

> **Spoilers:** this page explains how everything works.

## What it does
![Arc Rifle, on the ground at the Company](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/arc-rifle.jpg)

*Taken in the game (v81) with an extra light. The model is [Tesla Coil Gun](https://sketchfab.com/3d-models/tesla-coil-gun-58edac47feff4743aa274935ea8d9b1f) by viktorpramberg, [CC BY-NC 4.0](https://creativecommons.org/licenses/by-nc/4.0/), noncommercial use only, changed for this mod (see [CREDITS.md](https://github.com/9-7-8/company-rnd/blob/master/CREDITS.md)).*

It's a battery gun that damages and stuns the enemy it hits.

## At a glance
|  | Default |
|---|---|
| Type | [Weapons](Weapons.md) |
| Price | 200 credits |
| Unlock first | Nothing |
| To unlock it | 1 accepted piece (below) |
| Wait between shots | 0.8 s |
| Battery per shot at level 0 | 12% |
| Range | 25 m |
| Item weight (1 is weightless) | 1.05 |
| Upgrade paths | Effect, Cooldown |

## How to get it
1. **Unlock it.** Research one piece of anything listed under *What you can research it with*, at a bench at the Company.
2. **Get one.** Buy it with `CRD STORE` on the ship's terminal, or have a robot make it for free. Bought items come by dropship. Robot-made ones appear at your feet when you take them from the bench.

**Price:** 200 x `PriceMultiplier` (default 1). Upgrades don't change it. See [Buying and making gear](Buying-and-Making-Gear.md).

## What you can research it with
These are all the vanilla and Company R&D items in the mod's lists that work, with default settings and no other mods. **Any of them can be mixed.** They all work for the unlock and for every upgrade path.

### Scrap
| Scrap | Why it works | Works for |
|---|---|---|
| Apparatus | Named in the recipe | Unlock and all its paths |

There's no tag for this, but a modded item works if it has a name that's in the recipe. See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md).

## Best moons
**None of the scrap on the moons' normal lists works for this.**

If you already have an Apparatus, you can use it for this.

The game places **Apparatus** separately from normal scrap, so there's no average for it here.

These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out.

## How to use it
Left-click to fire. A shot hits the closest living enemy along your aim, unless a wall is in the way. Your aim is 0.3 m wide on each side. Use the ship's charger to recharge it.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

### Effect
It does more damage and stuns for longer. Whether a hit kills an enemy depends on its health, which comes from the game.

| Level | Pieces for this step | Total pieces | Damage | Stun |
|---|---|---|---|---|
| 1 | Start | 0 | 2 | 2 s |
| 2 | 1 | 1 | 3 | 2.5 s |
| 3 | 2 | 3 | 4 | 3 s |
| 4 | 4 | 7 | 5 | 3.5 s |
| 5 | 8 | 15 | 6 | 4 s |
| 6 | 16 | 31 | 7 | 4.5 s |
| 7 | 32 | 63 | 8 | 5 s |
| 8 | 64 | 127 | 9 | 5.5 s |
| 9 | 128 | 255 | 10 | 6 s |
| 10 | 256 | 511 | 11 | 6.5 s |

**It goes on after level 10, with no limit.** The step to level 11 takes 512 pieces. Each later step takes 2 times as many, up to 1,000,000 pieces for one step. Level 1 is what you get when you unlock it, so it doesn't need any more pieces. The unlock's one piece isn't in the total.

### Cooldown
Each shot uses less battery. It doesn't make the gun fire faster. **In 0.5.3 and later,** you get the number of shots in this table. We fired each gun until it was empty at levels 0 to 10, with one player, and they all matched. **In 0.5.2,** the game rounds the charge to a whole percentage after each shot, so you can get more or fewer shots than the table says. At levels 8 to 10, our test stopped the Turret SMG after it had fired more than twice as many, and from the code, those shots were free.

| Level | Pieces for this step | Total pieces | Battery per shot | Shots per full charge |
|---|---|---|---|---|
| 0 | Start | 0 | 12% | 8 |
| 1 | 1 | 1 | 9% | 11 |
| 2 | 2 | 3 | 6.75% | 14 |
| 3 | 4 | 7 | 5.06% | 19 |
| 4 | 8 | 15 | 3.8% | 26 |
| 5 | 16 | 31 | 2.85% | 35 |
| 6 | 32 | 63 | 2.14% | 46 |
| 7 | 64 | 127 | 1.6% | 62 |
| 8 | 128 | 255 | 1.2% | 83 |
| 9 | 256 | 511 | 0.9% | 110 |
| 10 | 512 | 1,023 | 0.68% | 147 |

**It goes on after level 10, with no limit.** The step to level 11 takes 1,024 pieces. Each later step takes 2 times as many, up to 1,000,000 pieces for one step.

## How it works with other things
- **[Shrink Ray](Item-Shrink-Ray.md) and [Freeze Ray](Item-Freeze-Ray.md):** you need to unlock the Arc Rifle before you can unlock either one.
- **Frozen enemies:** the Arc Rifle does double damage to enemies frozen by a Freeze Ray. Its stun doesn't double.
- **[Specimen Jar](Item-Specimen-Jar.md):** you can catch a small creature from the jar's list while it's stunned.

## Related pages
- [Weapons](Weapons.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
