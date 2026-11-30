# Ceiling Hook

> **Spoilers:** this page explains how everything works.

## What it does
![Ceiling Hook, on the ground at the Company](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/ceiling-hook.jpg)

*Taken in the game (v81) with an extra light. The model is [Grapple Gun Low Poly / Claw](https://skfb.ly/orEIO) by Shaz, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), changed for this mod (see [CREDITS.md](https://github.com/9-7-8/company-rnd/blob/master/CREDITS.md)).*

It pulls you towards the surface you're looking at, such as a ledge or ceiling.

## At a glance
|  | Default |
|---|---|
| Type | [Specimen Jar and specimen gear](Specimens.md) |
| Price at duration level 0 | 80 credits |
| Unlock first | Nothing |
| To unlock it | 1 accepted piece (below) |
| Uses at duration level 0 | 1 |
| Wait between uses at cooldown level 0 | 5 s |
| Item weight (1 is weightless) | 1.05 |
| Upgrade paths | Effect, Duration, Yield, Cooldown |

## How to get it
1. **Unlock it.** Research one piece of anything listed under *What you can research it with*, at a bench at the Company.
2. **Get one.** Buy it with `CRD STORE` on the ship's terminal, or have a robot make it for free. Bought items come by dropship. Robot-made ones appear at your feet when you take them from the bench.

**Price:** 80 x (1 + 0.5 x duration level) x `PriceMultiplier` (default 1), rounded to a whole number. An exact half rounds to the nearest even number. See [Buying and making gear](Buying-and-Making-Gear.md).

## What you can research it with
These are all the vanilla and Company R&D items in the mod's lists that work, with default settings and no other mods. **Any of them can be mixed.** They all work for the unlock and for every upgrade path.

### Scrap
No scrap works, except anything listed below.

### Other items
| Item | Why it works | Works for |
|---|---|---|
| [Snare flea specimen](Item-Snare-flea-specimen.md) | Named in the recipe | Unlock and all its paths |

There's no tag for this, but a modded item works if it has a name that's in the recipe. See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md).

## Best moons
**None of the scrap on the moons' normal lists works for this.** You can use [Snare flea specimen](Item-Snare-flea-specimen.md) instead.

Catch a Snare flea with a [Specimen Jar](Item-Specimen-Jar.md). That page lists the best moons for making the jar. These numbers don't cover where creatures appear.

These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out.

## How to use it
Look at a surface and left-click. After 0.15 seconds, it pulls you at up to 18 m a second, for up to 1.2 seconds. That means one pull can't move you more than about 21.6 m, even if the hook reaches further. Walls can stop you sooner. It also resets your falling speed while it pulls.

**If there's nothing in reach, you still lose a use.**

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

### Effect
You can hook onto surfaces that are further away. The pull itself doesn't get faster or last longer.

| Level | Pieces for this step | Total pieces | Hook reach |
|---|---|---|---|
| 1 | Start | 0 | 14 m |
| 2 | 1 | 1 | 18 m |
| 3 | 2 | 3 | 22 m |
| 4 | 4 | 7 | 26 m |
| 5 | 8 | 15 | 30 m |
| 6 | 16 | 31 | 34 m |
| 7 | 32 | 63 | 38 m |
| 8 | 64 | 127 | 42 m |
| 9 | 128 | 255 | 46 m |
| 10 | 256 | 511 | 50 m |

**It goes on after level 10, with no limit.** The step to level 11 takes 512 pieces. Each later step takes 2 times as many, up to 1,000,000 pieces for one step. Level 1 is what you get when you unlock it, so it doesn't need any more pieces. The unlock's one piece isn't in the total.

### Duration
Each item has more uses, and costs more. The number of uses is set when an item is first used.

| Level | Pieces for this step | Total pieces | Uses per item | Price |
|---|---|---|---|---|
| 0 | Start | 0 | 1 | 80 |
| 1 | 1 | 1 | 3 | 120 |
| 2 | 2 | 3 | 5 | 160 |
| 3 | 4 | 7 | 7 | 200 |
| 4 | 8 | 15 | 9 | 240 |
| 5 | 16 | 31 | 11 | 280 |
| 6 | 32 | 63 | 13 | 320 |
| 7 | 64 | 127 | 15 | 360 |
| 8 | 128 | 255 | 17 | 400 |
| 9 | 256 | 511 | 19 | 440 |
| 10 | 512 | 1,023 | 21 | 480 |
| 11 | 1,024 | 2,047 | Unlimited | 520 |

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
- **[Featherfall](Item-Featherfall.md):** the hook resets your falling speed while it pulls, but you can still fall afterwards. Featherfall reduces the damage from that fall.
- It only moves the player who uses it.

## Related pages
- [Specimens](Specimens.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
