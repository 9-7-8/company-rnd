# Headlamp

> **Spoilers:** this page explains how everything works.

## What it does
![A kit: a red toolbox with worn paint](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/kit.jpg)

*Taken in the game (v81) with an extra light. All wearable gear comes in a kit that looks like this. The model is [Old Tool Box](https://sketchfab.com/3d-models/old-tool-box-31b3d48ddc8f4b40a4099647fa016305) by Марк, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), changed for this mod (see [CREDITS.md](https://github.com/9-7-8/company-rnd/blob/master/CREDITS.md)).*

It gives you a hands-free light that everyone can see.

## At a glance
|  | Default |
|---|---|
| Type | [Wearable gear](Wearable-Gear.md) |
| Price at duration level 0 | 35 credits |
| Unlock first | Nothing |
| To unlock it | 1 accepted piece (below) |
| If you buy it | A Headlamp kit |
| Kit's item weight (1 is weightless) | 1.02 |
| Default scope | Individual |
| Upgrade paths | Effect, Duration |

## How to get it
1. **Unlock it.** Research one piece of anything listed under *What you can research it with*, at a bench at the Company.
2. **Get one.** Buy it with `CRD STORE` on the ship's terminal, or have a robot make it for free. If you buy it, it comes as a kit. Pick up the kit and left-click to turn the effect on. If a robot makes it, it turns on when you take it from the bench.

**Price:** 35 x (1 + 0.5 x duration level) x `PriceMultiplier` (default 1), rounded to a whole number. An exact half rounds to the nearest even number. If it's `Global`, it's also multiplied by `GlobalPriceMultiplier`. By default, that's the number of players. See [Buying and making gear](Buying-and-Making-Gear.md).

## What you can research it with
These are all the vanilla and Company R&D items in the mod's lists that work, with default settings and no other mods. **Any of them can be mixed.** They all work for the unlock and for every upgrade path.

### Scrap
| Scrap | Why it works | Works for |
|---|---|---|
| Fancy lamp | Named in the recipe; tag `light`: "lamp" is in its name | Unlock and all its paths |

### Other items
| Item | Why it works | Works for |
|---|---|---|
| [Flashlight](Item-Flashlight.md) | Tag `light`: "flashlight" is in its name | Unlock and all its paths |
| [Pro-flashlight](Item-Pro-flashlight.md) | Tag `light`: "flashlight" is in its name | Unlock and all its paths |

Other items, such as modded scrap, can also work if they have the tag `light`. Some modded scrap also works because its closest vanilla match is Fancy lamp. See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md).

## Best moons
The best moons for finding any of the scrap listed above, all counted together. They're ranked by how many useful pieces you can expect on one visit. The route cost doesn't change the order.

| Moon | Useful pieces you can expect | Route cost | Most common useful scrap |
|---|---|---|---|
| 68 Artifice | 1.18 | 1500 credits | Fancy lamp |
| 85 Rend | 0.97 | 550 credits | Fancy lamp |
| 8 Titan | 0.87 | 700 credits | Fancy lamp |

These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out.

## How to use it
Press **H** to turn it on or off. You can change the key with `HeadlampKey` in [Settings](Settings.md). It starts switched on, and its light doesn't use a battery.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

### Effect
The light reaches further, and the beam gets wider up to 90 degrees.

| Level | Pieces for this step | Total pieces | Light range | Beam angle |
|---|---|---|---|---|
| 1 | Start | 0 | 19 m | 63 degrees |
| 2 | 1 | 1 | 24 m | 71 degrees |
| 3 | 2 | 3 | 29 m | 79 degrees |
| 4 | 4 | 7 | 34 m | 87 degrees |
| 5 | 8 | 15 | 39 m | 90 degrees |
| 6 | 16 | 31 | 44 m | 90 degrees (no change) |
| 7 | 32 | 63 | 49 m | 90 degrees (no change) |
| 8 | 64 | 127 | 54 m | 90 degrees (no change) |
| 9 | 128 | 255 | 59 m | 90 degrees (no change) |
| 10 | 256 | 511 | 64 m | 90 degrees (no change) |

**It goes on after level 10, with no limit.** The step to level 11 takes 512 pieces. Each later step takes 2 times as many, up to 1,000,000 pieces for one step. Level 1 is what you get when you unlock it, so it doesn't need any more pieces. The unlock's one piece isn't in the total.

### Duration
The effect lasts longer once it's turned on, and the kit costs more. The prices are for `Individual`. If the host makes it `Global`, the price is also multiplied by the number of players, before it's rounded.

| Level | Pieces for this step | Total pieces | How long it lasts | Price |
|---|---|---|---|---|
| 0 | Start | 0 | One moon | 35 |
| 1 | 1 | 1 | One quota | 52 |
| 2 | 2 | 3 | 2 quotas | 70 |
| 3 | 4 | 7 | 3 quotas | 88 |
| 4 | 8 | 15 | 4 quotas | 105 |
| 5 | 16 | 31 | 5 quotas | 122 |
| 6 | 32 | 63 | 6 quotas | 140 |
| 7 | 64 | 127 | 7 quotas | 158 |
| 8 | 128 | 255 | 8 quotas | 175 |
| 9 | 256 | 511 | 9 quotas | 192 |
| 10 | 512 | 1,023 | 10 quotas | 210 |
| 11 | 1,024 | 2,047 | Permanent | 228 |

**Level 11 is the last one.** You can't research this path any further.

## How it works with other things
- **[Flashlight](Item-Flashlight.md) and [Pro-flashlight](Item-Pro-flashlight.md):** their upgrades don't change the Headlamp, and its upgrades don't change them.
- **Global:** each player can still turn their own Headlamp on or off.
- Turning off the light doesn't stop the time it has left.

## Related pages
- [Wearable gear](Wearable-Gear.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
