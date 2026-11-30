# Wayfinder

> **Spoilers:** this page explains how everything works.

## What it does
![A kit: a red toolbox with worn paint](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/kit.jpg)

*Taken in the game (v81) with an extra light. All wearable gear comes in a kit that looks like this. The model is [Old Tool Box](https://sketchfab.com/3d-models/old-tool-box-31b3d48ddc8f4b40a4099647fa016305) by Марк, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), changed for this mod (see [CREDITS.md](https://github.com/9-7-8/company-rnd/blob/master/CREDITS.md)).*

It shows a bar at the top of your screen that points towards entrances and exits.

## At a glance
|  | Default |
|---|---|
| Type | [Wearable gear](Wearable-Gear.md) |
| Price at duration level 0 | 45 credits |
| Unlock first | Nothing |
| To unlock it | 1 accepted piece (below) |
| If you buy it | A Wayfinder kit |
| Kit's item weight (1 is weightless) | 1.02 |
| Default scope | Individual |
| Upgrade paths | Effect, Duration |

## How to get it
1. **Unlock it.** Research one piece of anything listed under *What you can research it with*, at a bench at the Company.
2. **Get one.** Buy it with `CRD STORE` on the ship's terminal, or have a robot make it for free. If you buy it, it comes as a kit. Pick up the kit and left-click to turn the effect on. If a robot makes it, it turns on when you take it from the bench.

**Price:** 45 x (1 + 0.5 x duration level) x `PriceMultiplier` (default 1), rounded to a whole number. An exact half rounds to the nearest even number. If it's `Global`, it's also multiplied by `GlobalPriceMultiplier`. By default, that's the number of players. See [Buying and making gear](Buying-and-Making-Gear.md).

## What you can research it with
These are all the vanilla and Company R&D items in the mod's lists that work, with default settings and no other mods. **Any of them can be mixed.** They all work for the unlock and for every upgrade path.

### Scrap
| Scrap | Why it works | Works for |
|---|---|---|
| Steering wheel | Named in the recipe; tag `navigation`: "wheel" is in its name | Unlock and all its paths |

### Other items
| Item | Why it works | Works for |
|---|---|---|
| Mapper | Tag `navigation`: "map" is in its name. It's in the game's item list, but we don't know a normal way to get one | Unlock and all its paths |

Other items, such as modded scrap, can also work if they have the tag `navigation`. Some modded scrap also works because its closest vanilla match is Steering wheel. See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md).

## Best moons
The best moons for finding any of the scrap listed above, all counted together. They're ranked by how many useful pieces you can expect on one visit. The route cost doesn't change the order.

| Moon | Useful pieces you can expect | Route cost | Most common useful scrap |
|---|---|---|---|
| 41 Experimentation | 0.51 | Free | Steering wheel |
| 220 Assurance | 0.32 | Free | Steering wheel |
| 56 Vow | 0.26 | Free | Steering wheel |
| 20 Adamance | 0.19 | Free | Steering wheel |

These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out.

## How to use it
It works by itself. Outside, it points to ways in. Inside, it points to ways out. `MAIN` is the main entrance and `EXIT` is a fire exit. It only shows a door if it's within 90 degrees of where you're facing, so turn around to look for others. It doesn't show in orbit or at the Company.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

### Effect
The bar shows more doors, then adds distances.

| Level | Pieces for this step | Total pieces | What the bar shows |
|---|---|---|---|
| 1 | Start | 0 | Main entrance |
| 2 | 1 | 1 | Main entrance and fire exits |
| 3 | 2 | 3 | All exits, with distances |

**Level 3 is the last one.** You can't research this path any further. Level 1 is what you get when you unlock it, so it doesn't need any more pieces. The unlock's one piece isn't in the total.

### Duration
The effect lasts longer once it's turned on, and the kit costs more. The prices are for `Individual`. If the host makes it `Global`, the price is also multiplied by the number of players, before it's rounded.

| Level | Pieces for this step | Total pieces | How long it lasts | Price |
|---|---|---|---|---|
| 0 | Start | 0 | One moon | 45 |
| 1 | 1 | 1 | One quota | 68 |
| 2 | 2 | 3 | 2 quotas | 90 |
| 3 | 4 | 7 | 3 quotas | 112 |
| 4 | 8 | 15 | 4 quotas | 135 |
| 5 | 16 | 31 | 5 quotas | 158 |
| 6 | 32 | 63 | 6 quotas | 180 |
| 7 | 64 | 127 | 7 quotas | 202 |
| 8 | 128 | 255 | 8 quotas | 225 |
| 9 | 256 | 511 | 9 quotas | 248 |
| 10 | 512 | 1,023 | 10 quotas | 270 |
| 11 | 1,024 | 2,047 | Permanent | 292 |

**Level 11 is the last one.** You can't research this path any further.

## How it works with other things
- Distances don't include height, or how far you'd have to walk. They're flat, straight lines.
- **[LIDAR Pulse](Item-LIDAR-Pulse.md):** that shows the shape of the rooms around you. It doesn't change the bar.

## Related pages
- [Wearable gear](Wearable-Gear.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
