# Turret SMG

> **Spoilers:** this page explains how everything works.

## What it does
![Turret SMG, on the ground at the Company](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/turret-smg.jpg)

*Taken in the game (v81) with an extra light. It uses the game's own model.*

It's a battery gun that fires quickly. Each hit does 1 damage and tries to stun the enemy for 0.5 seconds.

## At a glance
|  | Default |
|---|---|
| Type | [Weapons](Weapons.md) |
| Price | 150 credits |
| Unlock first | Nothing |
| To unlock it | 1 accepted piece (below) |
| Wait between shots | 0.15 s |
| Battery per shot at level 0 | 4% |
| Range | 30 m |
| Item weight (1 is weightless) | 1.05 |
| Upgrade paths | Cooldown |

## How to get it
1. **Unlock it.** Research one piece of anything listed under *What you can research it with*, at a bench at the Company.
2. **Get one.** Buy it with `CRD STORE` on the ship's terminal, or have a robot make it for free. Bought items come by dropship. Robot-made ones appear at your feet when you take them from the bench.

**Price:** 150 x `PriceMultiplier` (default 1). Upgrades don't change it. See [Buying and making gear](Buying-and-Making-Gear.md).

## What you can research it with
These are all the vanilla and Company R&D items in the mod's lists that work, with default settings and no other mods. **Any of them can be mixed.** They all work for the unlock and for its upgrade path.

### Scrap
| Scrap | Why it works | Works for |
|---|---|---|
| Old phone | Tag `electronic`: "phone" is in its name | Unlock and cooldown |
| Remote | Tag `electronic`: "remote" is in its name | Unlock and cooldown |
| [Shotgun](Item-Shotgun.md) | Named in the recipe | Unlock and cooldown |

### Other items
| Item | Why it works | Works for |
|---|---|---|
| [Disarmed turret](Item-Disarmed-turret.md) | Named in the recipe | Unlock and cooldown |

Other items, such as modded scrap, can also work if they have the tag `electronic`. See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md).

## Best moons
The best moons for finding any of the scrap listed above, all counted together. They're ranked by how many useful pieces you can expect on one visit. The route cost doesn't change the order.

| Moon | Useful pieces you can expect | Route cost | Most common useful scrap |
|---|---|---|---|
| 8 Titan | 0.71 | 700 credits | Old phone |
| 5 Embrion | 0.63 | 150 credits | Remote |
| 68 Artifice | 0.56 | 1500 credits | Old phone |
| 21 Offense | 0.55 | Free | Remote |
| 20 Adamance | 0.45 | Free | Remote |

**[Shotgun](Item-Shotgun.md)** isn't on any moon's normal scrap list, so it isn't counted here. The game may place it, or make it drop, in another way. We haven't confirmed how.

These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out.

## How to use it
Left-click for each shot. A shot hits the closest living enemy along your aim, unless a wall is in the way. Your aim is 0.3 m wide on each side. Use the ship's charger to recharge it. It has no effect path, so you can't upgrade its damage or stun.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

### Cooldown
Each shot uses less battery. It doesn't make the gun fire faster. **After 0.5.2,** you get the number of shots in this table. We fired each gun until it was empty at levels 0 to 10, with one player, and they all matched. **In 0.5.2,** the game rounds the charge to a whole percentage after each shot, so you can get more or fewer shots than the table says. At levels 8 to 10, our test stopped the Turret SMG after it had fired more than twice as many, and from the code, those shots were free.

| Level | Pieces for this step | Total pieces | Battery per shot | Shots per full charge |
|---|---|---|---|---|
| 0 | Start | 0 | 4% | 25 |
| 1 | 1 | 1 | 3% | 33 |
| 2 | 2 | 3 | 2.25% | 44 |
| 3 | 4 | 7 | 1.69% | 59 |
| 4 | 8 | 15 | 1.27% | 79 |
| 5 | 16 | 31 | 0.95% | 105 |
| 6 | 32 | 63 | 0.71% | 140 |
| 7 | 64 | 127 | 0.53% | 187 |
| 8 | 128 | 255 | 0.4% | 249 |
| 9 | 256 | 511 | 0.3% | 332 |
| 10 | 512 | 1,023 | 0.23% | 443 |

**It goes on after level 10, with no limit.** The step to level 11 takes 1,024 pieces. Each later step takes 2 times as many, up to 1,000,000 pieces for one step.

## How it works with other things
- **[Disarmed turret](Item-Disarmed-turret.md):** you can use one for its research.
- **[Freeze Ray](Item-Freeze-Ray.md):** a hit on a frozen enemy does 2 damage instead of 1.
- **[Specimen Jar](Item-Specimen-Jar.md):** you could catch a small creature during the stun, but it only lasts 0.5 seconds.

## Good to know
Its model is copied from the game's turret. In 0.5.2, it can look see-through (fixed after that version). It can also sit at an odd angle.

## Related pages
- [Weapons](Weapons.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
