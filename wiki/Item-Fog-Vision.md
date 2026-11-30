# Fog Vision

> **Spoilers:** this page explains how everything works.

## What it does
![A kit: a red toolbox with worn paint](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/kit.jpg)

*Taken in the game (v81) with an extra light. All wearable gear comes in a kit that looks like this. The model is [Old Tool Box](https://sketchfab.com/3d-models/old-tool-box-31b3d48ddc8f4b40a4099647fa016305) by Марк, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), changed for this mod (see [CREDITS.md](https://github.com/9-7-8/company-rnd/blob/master/CREDITS.md)).*

It makes fog look thinner on your own screen, so you can see further.

## At a glance
|  | Default |
|---|---|
| Type | [Wearable gear](Wearable-Gear.md) |
| Price at duration level 0 | 40 credits |
| Unlock first | Nothing |
| To unlock it | 1 accepted piece (below) |
| If you buy it | A Fog Vision kit |
| Kit's item weight (1 is weightless) | 1.02 |
| Default scope | Individual |
| Upgrade paths | Effect, Duration |

## How to get it
1. **Unlock it.** Research one piece of anything listed under *What you can research it with*, at a bench at the Company.
2. **Get one.** Buy it with `CRD STORE` on the ship's terminal, or have a robot make it for free. If you buy it, it comes as a kit. Pick up the kit and left-click to turn the effect on. If a robot makes it, it turns on when you take it from the bench.

**Price:** 40 x (1 + 0.5 x duration level) x `PriceMultiplier` (default 1), rounded to a whole number. An exact half rounds to the nearest even number. If it's `Global`, it's also multiplied by `GlobalPriceMultiplier`. By default, that's the number of players. See [Buying and making gear](Buying-and-Making-Gear.md).

## What you can research it with
These are all the vanilla and Company R&D items in the mod's lists that work, with default settings and no other mods. **Any of them can be mixed.** They all work for the unlock and for every upgrade path.

### Scrap
| Scrap | Why it works | Works for |
|---|---|---|
| Magnifying glass | Named in the recipe; tag `optics`: "magnif" is in its name | Unlock and all its paths |

### Other items
| Item | Why it works | Works for |
|---|---|---|
| Binoculars | Tag `optics`: "binocular" is in its name. It's in the game's item list, but we don't know a normal way to get one | Unlock and all its paths |

Other items, such as modded scrap, can also work if they have the tag `optics`. Some modded scrap also works because its closest vanilla match is Magnifying glass. See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md).

## Best moons
The best moons for finding any of the scrap listed above, all counted together. They're ranked by how many useful pieces you can expect on one visit. The route cost doesn't change the order.

| Moon | Useful pieces you can expect | Route cost | Most common useful scrap |
|---|---|---|---|
| 68 Artifice | 0.94 | 1500 credits | Magnifying glass |
| 8 Titan | 0.8 | 700 credits | Magnifying glass |
| 85 Rend | 0.69 | 550 credits | Magnifying glass |
| 21 Offense | 0.48 | Free | Magnifying glass |
| 20 Adamance | 0.34 | Free | Magnifying glass |

These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out.

## How to use it
Once it's turned on, it works by itself. It updates every 2 seconds, or straight away if its level changes. It doesn't work at the Company.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

### Effect
Fog gets thinner. The mod multiplies the game's fog distance by the number shown. How far you can really see depends on that moon's fog.

| Level | Pieces for this step | Total pieces | Fog is thinner by |
|---|---|---|---|
| 1 | Start | 0 | 2.5x |
| 2 | 1 | 1 | 4x |
| 3 | 2 | 3 | 5.5x |
| 4 | 4 | 7 | 7x |
| 5 | 8 | 15 | 8.5x |
| 6 | 16 | 31 | 10x |
| 7 | 32 | 63 | 11.5x |
| 8 | 64 | 127 | 13x |
| 9 | 128 | 255 | 14.5x |
| 10 | 256 | 511 | 16x |

**It goes on after level 10, with no limit.** The step to level 11 takes 512 pieces. Each later step takes 2 times as many, up to 1,000,000 pieces for one step. Level 1 is what you get when you unlock it, so it doesn't need any more pieces. The unlock's one piece isn't in the total.

### Duration
The effect lasts longer once it's turned on, and the kit costs more. The prices are for `Individual`. If the host makes it `Global`, the price is also multiplied by the number of players, before it's rounded.

| Level | Pieces for this step | Total pieces | How long it lasts | Price |
|---|---|---|---|---|
| 0 | Start | 0 | One moon | 40 |
| 1 | 1 | 1 | One quota | 60 |
| 2 | 2 | 3 | 2 quotas | 80 |
| 3 | 4 | 7 | 3 quotas | 100 |
| 4 | 8 | 15 | 4 quotas | 120 |
| 5 | 16 | 31 | 5 quotas | 140 |
| 6 | 32 | 63 | 6 quotas | 160 |
| 7 | 64 | 127 | 7 quotas | 180 |
| 8 | 128 | 255 | 8 quotas | 200 |
| 9 | 256 | 511 | 9 quotas | 220 |
| 10 | 512 | 1,023 | 10 quotas | 240 |
| 11 | 1,024 | 2,047 | Permanent | 260 |

**Level 11 is the last one.** You can't research this path any further.

## How it works with other things
- It only changes what you see. Enemies and other players aren't affected, unless it's `Global`. If it is, it also works on the rest of the crew's own screens.
- It only changes the game's fog. It doesn't clear the glowing dots from a [Spore Bomb](Item-Spore-Bomb.md).

## Related pages
- [Wearable gear](Wearable-Gear.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
