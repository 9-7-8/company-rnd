# Recall Beacon

> **Spoilers:** this page explains how everything works.

## What it does
![Recall Beacon, on the ground at the Company](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/recall-beacon.jpg)

*Taken in the game (v81) with an extra light. The model is by FlakDeau (CC0).*

It teleports you back to the ship. It works outside and inside the facility.

## At a glance
|  | Default |
|---|---|
| Type | [Usable gear](Usable-Gear.md) |
| Price at duration level 0 | 70 credits |
| Unlock first | Nothing |
| To unlock it | 1 accepted piece (below) |
| Uses at duration level 0 | 1 |
| Wait between uses at cooldown level 0 | 10 s |
| Item weight (1 is weightless) | 1.05 |
| Upgrade paths | Effect, Duration, Yield, Cooldown |

## How to get it
1. **Unlock it.** Research one piece of anything listed under *What you can research it with*, at a bench at the Company.
2. **Get one.** Buy it with `CRD STORE` on the ship's terminal, or have a robot make it for free. Bought items come by dropship. Robot-made ones appear at your feet when you take them from the bench.

**Price:** 70 x (1 + 0.5 x duration level) x `PriceMultiplier` (default 1), rounded to a whole number. An exact half rounds to the nearest even number. See [Buying and making gear](Buying-and-Making-Gear.md).

## What you can research it with
These are all the vanilla and Company R&D items in the mod's lists that work, with default settings and no other mods. **Any of them can be mixed.** They all work for the unlock and for every upgrade path.

### Scrap
| Scrap | Why it works | Works for |
|---|---|---|
| [Broken teleporter core](Item-Broken-teleporter-core.md) | Named in the recipe | Unlock and all its paths |

There's no tag for this, but a modded item works if it has a name that's in the recipe. See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md).

## Best moons
The best moons for finding any of the scrap listed above, all counted together. They're ranked by how many useful pieces you can expect on one visit. The route cost doesn't change the order.

| Moon | Useful pieces you can expect | Route cost | Most common useful scrap |
|---|---|---|---|
| 7 Dine (from the game's data, not counted in the game) | 5.11 | 600 credits | [Broken teleporter core](Item-Broken-teleporter-core.md) |
| 8 Titan | 0.39 | 700 credits | [Broken teleporter core](Item-Broken-teleporter-core.md) |
| 21 Offense | 0.29 | Free | [Broken teleporter core](Item-Broken-teleporter-core.md) |
| 68 Artifice | 0.27 | 1500 credits | [Broken teleporter core](Item-Broken-teleporter-core.md) |
| 85 Rend | 0.24 | 550 credits | [Broken teleporter core](Item-Broken-teleporter-core.md) |

These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out.

## How to use it
Hold it and left-click. It uses up one of its uses before it teleports you. At level 1, you drop everything you're carrying first. If the beacon has uses left, that includes the beacon.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

### Effect
At level 2, you keep what you're carrying.

| Level | Pieces for this step | Total pieces | Your items |
|---|---|---|---|
| 1 | Start | 0 | You drop them |
| 2 | 1 | 1 | You keep them |

**Level 2 is the last one.** You can't research this path any further. Level 1 is what you get when you unlock it, so it doesn't need any more pieces. The unlock's one piece isn't in the total.

### Duration
Each item has more uses, and costs more. The number of uses is set when an item is first used.

| Level | Pieces for this step | Total pieces | Uses per item | Price |
|---|---|---|---|---|
| 0 | Start | 0 | 1 | 70 |
| 1 | 1 | 1 | 3 | 105 |
| 2 | 2 | 3 | 5 | 140 |
| 3 | 4 | 7 | 7 | 175 |
| 4 | 8 | 15 | 9 | 210 |
| 5 | 16 | 31 | 11 | 245 |
| 6 | 32 | 63 | 13 | 280 |
| 7 | 64 | 127 | 15 | 315 |
| 8 | 128 | 255 | 17 | 350 |
| 9 | 256 | 511 | 19 | 385 |
| 10 | 512 | 1,023 | 21 | 420 |
| 11 | 1,024 | 2,047 | Unlimited | 455 |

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
- **[Relay Beacon](Item-Relay-Beacon.md):** unlocking the Recall Beacon lets you research it. Both use [Broken teleporter cores](Item-Broken-teleporter-core.md), so they need the same scrap.
- Each player needs to use a beacon themselves. It only teleports the player who uses it.

## Related pages
- [Usable gear](Usable-Gear.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
