# Relay Beacon

> **Spoilers:** this page explains how everything works.

## What it does
![Relay Beacon, on the ground at the Company](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/relay-beacon.jpg)

*Taken in the game (v81) with an extra light. The model is by FlakDeau (CC0).*

Its first use marks where you're standing. Use it again to teleport back to that spot.

## At a glance
|  | Default |
|---|---|
| Type | [Usable gear](Usable-Gear.md) |
| Price at duration level 0 | 90 credits |
| Unlock first | [Recall Beacon](Item-Recall-Beacon.md) |
| To unlock it | 1 accepted piece (below) |
| Uses at duration level 0 | 1 |
| Wait between uses at cooldown level 0 | 20 s |
| Item weight (1 is weightless) | 1.05 |
| Upgrade paths | Effect, Duration, Yield, Cooldown |

## How to get it
1. **Unlock it.** Research one piece of anything listed under *What you can research it with*, at a bench at the Company. You need to unlock [Recall Beacon](Item-Recall-Beacon.md) first.
2. **Get one.** Buy it with `CRD STORE` on the ship's terminal, or have a robot make it for free. Bought items come by dropship. Robot-made ones appear at your feet when you take them from the bench.

**Price:** 90 x (1 + 0.5 x duration level) x `PriceMultiplier` (default 1), rounded to a whole number. An exact half rounds to the nearest even number. See [Buying and making gear](Buying-and-Making-Gear.md).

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
1. Hold it and left-click to mark a spot. This doesn't use up one of its uses, but **it does start the wait**.
2. Once you've waited, left-click again to return to the spot. This uses up one of its uses. At level 1, you drop what you're carrying first.

If it has uses left, you can return to the same spot again. You can't mark a new spot until the game loads that beacon again.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

### Effect
At level 2, you keep what you're carrying when you teleport.

| Level | Pieces for this step | Total pieces | Your items |
|---|---|---|---|
| 1 | Start | 0 | You drop them |
| 2 | 1 | 1 | You keep them |

**Level 2 is the last one.** You can't research this path any further. Level 1 is what you get when you unlock it, so it doesn't need any more pieces. The unlock's one piece isn't in the total.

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
| 0 | Start | 0 | 20 s |
| 1 | 1 | 1 | 14 s |
| 2 | 2 | 3 | 9.8 s |
| 3 | 4 | 7 | 6.86 s |
| 4 | 8 | 15 | 4.8 s |
| 5 | 16 | 31 | 3.36 s |
| 6 | 32 | 63 | 2.35 s |
| 7 | 64 | 127 | 1.65 s |
| 8 | 128 | 255 | 1.15 s |
| 9 | 256 | 511 | 1 s |

**Level 9 is the last one.** You can't research this path any further.

## How it works with other things
- **[Recall Beacon](Item-Recall-Beacon.md):** this takes you to the ship instead. You can use a Relay Beacon to mark a spot before you go, then use it to return after its wait.
- **Other players:** only your game knows the spot you marked. If you give the beacon to someone else, their first use marks their own spot.

## Good to know
**Use a new beacon on each moon.** Leaving a moon doesn't clear the spot, so the old beacon would send you to the same map coordinates on the next one. The spot isn't saved.

## Related pages
- [Usable gear](Usable-Gear.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
