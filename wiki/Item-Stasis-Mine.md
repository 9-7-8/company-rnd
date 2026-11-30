# Stasis Mine

> **Spoilers:** this page explains how everything works.

## What it does
![Stasis Mine, on the ground at the Company](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/stasis-mine.jpg)

*Taken in the game (v81) with an extra light. The model is [Proximity Mine](https://sketchfab.com/3d-models/proximity-mine-2a3a5874cf8748de82b4af863d9a2e00) by clementvaugoyeau, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), changed for this mod (see [CREDITS.md](https://github.com/9-7-8/company-rnd/blob/master/CREDITS.md)).*

![Three pale blue rings of dots on the ground, with a Stasis Mine beside them](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/stasis-mine-in-use.jpg)

*A Stasis Mine's rings once it's placed. The mine beside them is the item the test used. You won't normally see it there. Taken in the game (v81) with an extra light.*

It stuns the first living enemy that gets close, then disappears.

## At a glance
|  | Default |
|---|---|
| Type | [Specimen Jar and specimen gear](Specimens.md) |
| Price at duration level 0 | 90 credits |
| Unlock first | Nothing |
| To unlock it | 1 accepted piece (below) |
| Uses at duration level 0 | 1 |
| Wait between uses at cooldown level 0 | 5 s |
| Item weight (1 is weightless) | 1.05 |
| Upgrade paths | Effect, Duration, Yield, Cooldown |

## How to get it
1. **Unlock it.** Research one piece of anything listed under *What you can research it with*, at a bench at the Company.
2. **Get one.** Buy it with `CRD STORE` on the ship's terminal, or have a robot make it for free. Bought items come by dropship. Robot-made ones appear at your feet when you take them from the bench.

**Price:** 90 x (1 + 0.5 x duration level) x `PriceMultiplier` (default 1), rounded to a whole number. An exact half rounds to the nearest even number. See [Buying and making gear](Buying-and-Making-Gear.md).

## What you can research it with
These are all the vanilla and Company R&D items in the mod's lists that work, with default settings and no other mods. **Any of them can be mixed.** They all work for the unlock and for every upgrade path.

### Scrap
No scrap works, except anything listed below.

### Other items
| Item | Why it works | Works for |
|---|---|---|
| [Coil-head specimen](Item-Coil-head-specimen.md) | Named in the recipe | Unlock and all its paths |

There's no tag for this, but a modded item works if it has a name that's in the recipe. See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md).

## Best moons
**None of the scrap on the moons' normal lists works for this.** You can use [Coil-head specimen](Item-Coil-head-specimen.md) instead.

Catch a Coil-head with a [Specimen Jar](Item-Specimen-Jar.md). That page lists the best moons for making the jar. These numbers don't cover where creatures appear.

These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out.

## How to use it
Hold it and left-click. The mine appears on the ground 1.2 m in front of you. It's set off when an enemy comes within 1.3 m. Players don't set it off. It lasts up to 600 seconds (10 minutes), but disappears if the ship goes into orbit. You can't pick it up again.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

### Effect
The stun lasts longer. The mine's reach doesn't change. How an enemy reacts to being stunned depends on the game.

| Level | Pieces for this step | Total pieces | Stun |
|---|---|---|---|
| 1 | Start | 0 | 12 s |
| 2 | 1 | 1 | 16 s |
| 3 | 2 | 3 | 20 s |
| 4 | 4 | 7 | 24 s |
| 5 | 8 | 15 | 28 s |
| 6 | 16 | 31 | 32 s |
| 7 | 32 | 63 | 36 s |
| 8 | 64 | 127 | 40 s |
| 9 | 128 | 255 | 44 s |
| 10 | 256 | 511 | 48 s |

**It goes on after level 10, with no limit.** The step to level 11 takes 512 pieces. Each later step takes 2 times as many, up to 1,000,000 pieces for one step. Level 1 is what you get when you unlock it, so it doesn't need any more pieces. The unlock's one piece isn't in the total.

### Duration
Each item has more uses, and costs more. The number of uses is set when an item is first used.

| Level | Pieces for this step | Total pieces | Uses per item | Price |
|---|---|---|---|---|
| 0 | Start | 0 | 1 | 90 |
| 1 | 1 | 1 | 3 | 135 |
| 2 | 2 | 3 | 5 | 180 |
| 3 | 4 | 7 | 7 | 225 |
| 4 | 8 | 15 | 9 | 270 |
| 5 | 16 | 31 | 11 | 315 |
| 6 | 32 | 63 | 13 | 360 |
| 7 | 64 | 127 | 15 | 405 |
| 8 | 128 | 255 | 17 | 450 |
| 9 | 256 | 511 | 19 | 495 |
| 10 | 512 | 1,023 | 21 | 540 |
| 11 | 1,024 | 2,047 | Unlimited | 585 |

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
| 0 | Start | 0 | 5 s |
| 1 | 1 | 1 | 3.5 s |
| 2 | 2 | 3 | 2.45 s |
| 3 | 4 | 7 | 1.72 s |
| 4 | 8 | 15 | 1.2 s |
| 5 | 16 | 31 | 1 s |

**Level 5 is the last one.** You can't research this path any further.

## How it works with other things
- **[Freeze Ray](Item-Freeze-Ray.md):** the mine's stun doesn't give enemies the Freeze Ray's double damage.
- **[Specimen Jar](Item-Specimen-Jar.md):** you can catch a small creature from the jar's list while it's stunned.
- **[Trap Jammer](Item-Trap-Jammer.md):** it only switches off turrets and landmines, so it doesn't affect a Stasis Mine.

## Related pages
- [Specimens](Specimens.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
