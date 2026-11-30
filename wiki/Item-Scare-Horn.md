# Scare Horn

> **Spoilers:** this page explains how everything works.

## What it does
![Scare Horn, on the ground at the Company](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/scare-horn.jpg)

*Taken in the game (v81) with an extra light. The model is [Bullhorn](https://sketchfab.com/3d-models/bullhorn-be73464ac679416ca30aefa1087050c2) by ilin, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), changed for this mod (see [CREDITS.md](https://github.com/9-7-8/company-rnd/blob/master/CREDITS.md)).*

It tries to stun every living enemy in range, even through walls. It also makes a loud noise.

## At a glance
|  | Default |
|---|---|
| Type | [Usable gear](Usable-Gear.md) |
| Price at duration level 0 | 45 credits |
| Unlock first | Nothing |
| To unlock it | 1 accepted piece (below) |
| Uses at duration level 0 | 1 |
| Wait between uses at cooldown level 0 | 10 s |
| Item weight (1 is weightless) | 1.05 |
| Upgrade paths | Effect, Duration, Yield, Cooldown |

## How to get it
1. **Unlock it.** Research one piece of anything listed under *What you can research it with*, at a bench at the Company.
2. **Get one.** Buy it with `CRD STORE` on the ship's terminal, or have a robot make it for free. Bought items come by dropship. Robot-made ones appear at your feet when you take them from the bench.

**Price:** 45 x (1 + 0.5 x duration level) x `PriceMultiplier` (default 1), rounded to a whole number. An exact half rounds to the nearest even number. See [Buying and making gear](Buying-and-Making-Gear.md).

## What you can research it with
These are all the vanilla and Company R&D items in the mod's lists that work, with default settings and no other mods. **Any of them can be mixed.** They all work for the unlock and for every upgrade path.

### Scrap
| Scrap | Why it works | Works for |
|---|---|---|
| Airhorn | Named in the recipe; tag `noisy`: "horn" is in its name | Unlock and all its paths |
| Bell | Tag `noisy`: "bell" is in its name | Unlock and all its paths |
| Clown horn | Named in the recipe; tag `noisy`: "horn" is in its name | Unlock and all its paths |

Other items, such as modded scrap, can also work if they have the tag `noisy`. Some modded scrap also works because its closest vanilla match is Airhorn or Clown horn. See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md).

## Best moons
The best moons for finding any of the scrap listed above, all counted together. They're ranked by how many useful pieces you can expect on one visit. The route cost doesn't change the order.

| Moon | Useful pieces you can expect | Route cost | Most common useful scrap |
|---|---|---|---|
| 68 Artifice | 2.81 | 1500 credits | Bell |
| 8 Titan | 2.48 | 700 credits | Bell |
| 85 Rend | 1.27 | 550 credits | Bell |
| 61 March | 1.23 | Free | Clown horn |
| 56 Vow | 1.19 | Free | Clown horn |

These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out.

## How to use it
Hold it and left-click. **Enemies can hear its noise up to 30 m away**, unless something changes that range. They can be too far away to be stunned, but still hear it.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

### Effect
It reaches further and stuns for longer. How an enemy reacts to being stunned depends on the game.

| Level | Pieces for this step | Total pieces | Range | Stun | What the bench says |
|---|---|---|---|---|---|
| 1 | Start | 0 | 13 m | 2.25 s | 13 m, 2.3 s stun |
| 2 | 1 | 1 | 16 m | 3 s | 16 m, 3 s stun |
| 3 | 2 | 3 | 19 m | 3.75 s | 19 m, 3.8 s stun |
| 4 | 4 | 7 | 22 m | 4.5 s | 22 m, 4.5 s stun |
| 5 | 8 | 15 | 25 m | 5.25 s | 25 m, 5.3 s stun |
| 6 | 16 | 31 | 28 m | 6 s | 28 m, 6 s stun |
| 7 | 32 | 63 | 31 m | 6.75 s | 31 m, 6.8 s stun |
| 8 | 64 | 127 | 34 m | 7.5 s | 34 m, 7.5 s stun |
| 9 | 128 | 255 | 37 m | 8.25 s | 37 m, 8.3 s stun |
| 10 | 256 | 511 | 40 m | 9 s | 40 m, 9 s stun |

**It goes on after level 10, with no limit.** The step to level 11 takes 512 pieces. Each later step takes 2 times as many, up to 1,000,000 pieces for one step. Level 1 is what you get when you unlock it, so it doesn't need any more pieces. The unlock's one piece isn't in the total.

### Duration
Each item has more uses, and costs more. The number of uses is set when an item is first used.

| Level | Pieces for this step | Total pieces | Uses per item | Price |
|---|---|---|---|---|
| 0 | Start | 0 | 1 | 45 |
| 1 | 1 | 1 | 3 | 68 |
| 2 | 2 | 3 | 5 | 90 |
| 3 | 4 | 7 | 7 | 112 |
| 4 | 8 | 15 | 9 | 135 |
| 5 | 16 | 31 | 11 | 158 |
| 6 | 32 | 63 | 13 | 180 |
| 7 | 64 | 127 | 15 | 202 |
| 8 | 128 | 255 | 17 | 225 |
| 9 | 256 | 511 | 19 | 248 |
| 10 | 512 | 1,023 | 21 | 270 |
| 11 | 1,024 | 2,047 | Unlimited | 292 |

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
- **[Hushed Steps](Item-Hushed-Steps.md):** it can make the horn's noise quieter and reduce its range. It doesn't change the stun.
- **[Specimen Jar](Item-Specimen-Jar.md):** you can catch a small creature from the jar's list while it's stunned.
- **[Freeze Ray](Item-Freeze-Ray.md):** the horn's stun isn't the same as being frozen, so it doesn't make enemies take double damage.

## Related pages
- [Usable gear](Usable-Gear.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
