# Shade Cloak

> **Spoilers:** this page explains how everything works.

## What it does
![Shade Cloak, on the ground at the Company](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/shade-cloak.jpg)

*Taken in the game (v81) with an extra light. The model is [Red Hood - Arabian Knight](https://sketchfab.com/3d-models/red-hood-arabian-knight-2d1f57965b934a4eb9b83f9579183d68) by Ricky Paul Club, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), changed for this mod (see [CREDITS.md](https://github.com/9-7-8/company-rnd/blob/master/CREDITS.md)).*

It hides you from four of the game's line-of-sight checks for a short time.

## At a glance
|  | Default |
|---|---|
| Type | [Specimen Jar and specimen gear](Specimens.md) |
| Price at duration level 0 | 120 credits |
| Unlock first | Nothing |
| To unlock it | 1 accepted piece (below) |
| Uses at duration level 0 | 1 |
| Wait between uses at cooldown level 0 | 30 s |
| Item weight (1 is weightless) | 1.05 |
| Upgrade paths | Effect, Duration, Yield, Cooldown |

## How to get it
1. **Unlock it.** Research one piece of anything listed under *What you can research it with*, at a bench at the Company.
2. **Get one.** Buy it with `CRD STORE` on the ship's terminal, or have a robot make it for free. Bought items come by dropship. Robot-made ones appear at your feet when you take them from the bench.

**Price:** 120 x (1 + 0.5 x duration level) x `PriceMultiplier` (default 1), rounded to a whole number. An exact half rounds to the nearest even number. See [Buying and making gear](Buying-and-Making-Gear.md).

## What you can research it with
These are all the vanilla and Company R&D items in the mod's lists that work, with default settings and no other mods. **Any of them can be mixed.** They all work for the unlock and for every upgrade path.

### Scrap
No scrap works, except anything listed below.

### Other items
| Item | Why it works | Works for |
|---|---|---|
| [Bracken specimen](Item-Bracken-specimen.md) | Named in the recipe | Unlock and all its paths |

There's no tag for this, but a modded item works if it has a name that's in the recipe. See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md).

## Best moons
**None of the scrap on the moons' normal lists works for this.** You can use [Bracken specimen](Item-Bracken-specimen.md) instead.

Catch a Bracken with a [Specimen Jar](Item-Specimen-Jar.md). That page lists the best moons for making the jar. These numbers don't cover where creatures appear.

These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out.

## How to use it
Hold it and left-click. You can put it away while the effect lasts. Using another one starts the timer again. The two times aren't added together.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

### Effect
It hides you for longer. The message when you use it rounds the time to whole seconds, but the effect lasts for the full time in the table.

| Level | Pieces for this step | Total pieces | Hidden for |
|---|---|---|---|
| 1 | Start | 0 | 7.5 s |
| 2 | 1 | 1 | 10 s |
| 3 | 2 | 3 | 12.5 s |
| 4 | 4 | 7 | 15 s |
| 5 | 8 | 15 | 17.5 s |
| 6 | 16 | 31 | 20 s |
| 7 | 32 | 63 | 22.5 s |
| 8 | 64 | 127 | 25 s |
| 9 | 128 | 255 | 27.5 s |
| 10 | 256 | 511 | 30 s |

**It goes on after level 10, with no limit.** The step to level 11 takes 512 pieces. Each later step takes 2 times as many, up to 1,000,000 pieces for one step. Level 1 is what you get when you unlock it, so it doesn't need any more pieces. The unlock's one piece isn't in the total.

### Duration
Each item has more uses, and costs more. The number of uses is set when an item is first used.

| Level | Pieces for this step | Total pieces | Uses per item | Price |
|---|---|---|---|---|
| 0 | Start | 0 | 1 | 120 |
| 1 | 1 | 1 | 3 | 180 |
| 2 | 2 | 3 | 5 | 240 |
| 3 | 4 | 7 | 7 | 300 |
| 4 | 8 | 15 | 9 | 360 |
| 5 | 16 | 31 | 11 | 420 |
| 6 | 32 | 63 | 13 | 480 |
| 7 | 64 | 127 | 15 | 540 |
| 8 | 128 | 255 | 17 | 600 |
| 9 | 256 | 511 | 19 | 660 |
| 10 | 512 | 1,023 | 21 | 720 |
| 11 | 1,024 | 2,047 | Unlimited | 780 |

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
| 0 | Start | 0 | 30 s |
| 1 | 1 | 1 | 21 s |
| 2 | 2 | 3 | 14.7 s |
| 3 | 4 | 7 | 10.29 s |
| 4 | 8 | 15 | 7.2 s |
| 5 | 16 | 31 | 5.04 s |
| 6 | 32 | 63 | 3.53 s |
| 7 | 64 | 127 | 2.47 s |
| 8 | 128 | 255 | 1.73 s |
| 9 | 256 | 511 | 1.21 s |
| 10 | 512 | 1,023 | 1 s |

**Level 10 is the last one.** You can't research this path any further.

## How it works with other things
- **[Spore Bomb](Item-Spore-Bomb.md):** either one hides you from the same checks, so using both doesn't hide you any better.
- **[Low Profile](Item-Low-Profile.md):** it changes the same checks. While you're cloaked, they can't see you at any distance.
- It doesn't help if an enemy finds you in another way, such as by sound.

## Related pages
- [Specimens](Specimens.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
