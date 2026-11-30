# Slime Trap

> **Spoilers:** this page explains how everything works.

## What it does
![Slime Trap, on the ground at the Company](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/slime-trap.jpg)

*Taken in the game (v81) with an extra light. The model is [Jar of slime](https://sketchfab.com/3d-models/jar-of-slime-b3750119a1bd4c808924c1028191c5f4) by tamminen, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), changed for this mod (see [CREDITS.md](https://github.com/9-7-8/company-rnd/blob/master/CREDITS.md)).*

![Green dots spread over the ground, with a Slime Trap at the edge](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/slime-trap-in-use.jpg)

*A Slime Trap's puddle. The jar is the item the test used. You won't normally see it there. Taken in the game (v81) with an extra light.*

It makes a puddle that slows enemies, but not players.

## At a glance
|  | Default |
|---|---|
| Type | [Specimen Jar and specimen gear](Specimens.md) |
| Price at duration level 0 | 60 credits |
| Unlock first | Nothing |
| To unlock it | 1 accepted piece (below) |
| Uses at duration level 0 | 1 |
| Wait between uses at cooldown level 0 | 10 s |
| Item weight (1 is weightless) | 1.05 |
| Upgrade paths | Effect, Duration, Yield, Cooldown |

## How to get it
1. **Unlock it.** Research one piece of anything listed under *What you can research it with*, at a bench at the Company.
2. **Get one.** Buy it with `CRD STORE` on the ship's terminal, or have a robot make it for free. Bought items come by dropship. Robot-made ones appear at your feet when you take them from the bench.

**Price:** 60 x (1 + 0.5 x duration level) x `PriceMultiplier` (default 1), rounded to a whole number. An exact half rounds to the nearest even number. See [Buying and making gear](Buying-and-Making-Gear.md).

## What you can research it with
These are all the vanilla and Company R&D items in the mod's lists that work, with default settings and no other mods. **Any of them can be mixed.** They all work for the unlock and for every upgrade path.

### Scrap
No scrap works, except anything listed below.

### Other items
| Item | Why it works | Works for |
|---|---|---|
| [Hygrodere specimen](Item-Hygrodere-specimen.md) | Named in the recipe | Unlock and all its paths |

There's no tag for this, but a modded item works if it has a name that's in the recipe. See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md).

## Best moons
**None of the scrap on the moons' normal lists works for this.** You can use [Hygrodere specimen](Item-Hygrodere-specimen.md) instead.

Catch a Hygrodere with a [Specimen Jar](Item-Specimen-Jar.md). That page lists the best moons for making the jar. These numbers don't cover where creatures appear.

These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out.

## How to use it
Hold it and left-click. The puddle appears on the ground 1.2 m in front of you. Enemies within 2.5 m of its middle can't move faster than 1.2, in the game's own speed units. It disappears when its time is up, or when the ship goes into orbit. You can't pick it up again.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

### Effect
The puddle lasts longer. It doesn't get bigger, or slow enemies more.

| Level | Pieces for this step | Total pieces | Lasts |
|---|---|---|---|
| 1 | Start | 0 | 30 s |
| 2 | 1 | 1 | 40 s |
| 3 | 2 | 3 | 50 s |
| 4 | 4 | 7 | 60 s |
| 5 | 8 | 15 | 70 s |
| 6 | 16 | 31 | 80 s |
| 7 | 32 | 63 | 90 s |
| 8 | 64 | 127 | 100 s |
| 9 | 128 | 255 | 110 s |
| 10 | 256 | 511 | 120 s |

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
- This is a speed limit. An enemy that's already slower than 1.2 doesn't speed up.
- **[Shrink Ray](Item-Shrink-Ray.md) and [Freeze Ray](Item-Freeze-Ray.md):** if they slow the same enemy too, each one only ever lowers its speed. They don't replace a lower limit with a higher one.
- It doesn't stun anything, so it won't let you catch a lively creature in a [Specimen Jar](Item-Specimen-Jar.md).

## Related pages
- [Specimens](Specimens.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
