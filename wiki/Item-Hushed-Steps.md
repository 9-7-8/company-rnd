# Hushed Steps

> **Spoilers:** this page explains how everything works.

## What it does
![A kit: a red toolbox with worn paint](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/kit.jpg)

*Taken in the game (v81) with an extra light. All wearable gear comes in a kit that looks like this. The model is [Old Tool Box](https://sketchfab.com/3d-models/old-tool-box-31b3d48ddc8f4b40a4099647fa016305) by Марк, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), changed for this mod (see [CREDITS.md](https://github.com/9-7-8/company-rnd/blob/master/CREDITS.md)).*

It makes noises near you quieter to enemies, and they don't reach as far. It isn't just for footsteps. It works on any noise made within 1.5 m of you, if enemies would hear it using the game's normal noise function.

## At a glance
|  | Default |
|---|---|
| Type | [Wearable gear](Wearable-Gear.md) |
| Price at duration level 0 | 50 credits |
| Unlock first | Nothing |
| To unlock it | 1 accepted piece (below) |
| If you buy it | A Hushed Steps kit |
| Kit's item weight (1 is weightless) | 1.02 |
| Default scope | Individual |
| Upgrade paths | Effect, Duration |

## How to get it
1. **Unlock it.** Research one piece of anything listed under *What you can research it with*, at a bench at the Company.
2. **Get one.** Buy it with `CRD STORE` on the ship's terminal, or have a robot make it for free. If you buy it, it comes as a kit. Pick up the kit and left-click to turn the effect on. If a robot makes it, it turns on when you take it from the bench.

**Price:** 50 x (1 + 0.5 x duration level) x `PriceMultiplier` (default 1), rounded to a whole number. An exact half rounds to the nearest even number. If it's `Global`, it's also multiplied by `GlobalPriceMultiplier`. By default, that's the number of players. See [Buying and making gear](Buying-and-Making-Gear.md).

## What you can research it with
These are all the vanilla and Company R&D items in the mod's lists that work, with default settings and no other mods. **Any of them can be mixed.** They all work for the unlock and for every upgrade path.

### Scrap
| Scrap | Why it works | Works for |
|---|---|---|
| Toilet paper | Named in the recipe; tag `soft`: "paper" is in its name | Unlock and all its paths |
| Whoopie cushion | Named in the recipe; tag `soft`: "cushion" is in its name | Unlock and all its paths |

### Other items
| Item | Why it works | Works for |
|---|---|---|
| [Earth Leviathan tissue sample](Item-Earth-Leviathan-tissue-sample.md) | Named in the recipe | Unlock and all its paths |
| [Forest Keeper tissue sample](Item-Forest-Keeper-tissue-sample.md) | Named in the recipe | Unlock and all its paths |
| [Old Bird tissue sample](Item-Old-Bird-tissue-sample.md) | Named in the recipe | Unlock and all its paths |
| [Eyeless dog tissue sample](Item-Eyeless-dog-tissue-sample.md) | Named in the recipe | Unlock and all its paths |

Other items, such as modded scrap, can also work if they have the tag `soft`. Some modded scrap also works because its closest vanilla match is Toilet paper or Whoopie cushion. See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md).

## Best moons
The best moons for finding any of the scrap listed above, all counted together. They're ranked by how many useful pieces you can expect on one visit. The route cost doesn't change the order.

| Moon | Useful pieces you can expect | Route cost | Most common useful scrap |
|---|---|---|---|
| 68 Artifice | 1.41 | 1500 credits | Whoopie cushion |
| 56 Vow | 1.1 | Free | Whoopie cushion |
| 8 Titan | 1.09 | 700 credits | Whoopie cushion |
| 20 Adamance | 0.97 | Free | Toilet paper |
| 5 Embrion | 0.79 | 150 credits | Toilet paper |

These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out.

## How to use it
Once it's turned on, it works by itself. You don't need to hold or press anything.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

### Effect
Noises near you have less range and loudness. The last number column shows an example noise with a range of 30 m. The game can change how far a noise reaches after this, such as when walls are in the way.

| Level | Pieces for this step | Total pieces | Less noise range and loudness | A 30 m noise is cut to | What the bench says |
|---|---|---|---|---|---|
| 1 | Start | 0 | 25% | 22.5 m | heard 25% less far |
| 2 | 1 | 1 | 43.75% | 16.88 m | heard 44% less far |
| 3 | 2 | 3 | 57.81% | 12.66 m | heard 58% less far |
| 4 | 4 | 7 | 68.36% | 9.49 m | heard 68% less far |
| 5 | 8 | 15 | 76.27% | 7.12 m | heard 76% less far |
| 6 | 16 | 31 | 82.2% | 5.34 m | heard 82% less far |
| 7 | 32 | 63 | 86.65% | 4 m | heard 87% less far |
| 8 | 64 | 127 | 89.99% | 3 m | heard 90% less far |
| 9 | 128 | 255 | 92.49% | 2.25 m | heard 92% less far |
| 10 | 256 | 511 | 94.37% | 1.69 m | heard 94% less far |

**It goes on after level 10, with no limit.** The step to level 11 takes 512 pieces. Each later step takes 2 times as many, up to 1,000,000 pieces for one step. Level 1 is what you get when you unlock it, so it doesn't need any more pieces. The unlock's one piece isn't in the total.

### Duration
The effect lasts longer once it's turned on, and the kit costs more. The prices are for `Individual`. If the host makes it `Global`, the price is also multiplied by the number of players, before it's rounded.

| Level | Pieces for this step | Total pieces | How long it lasts | Price |
|---|---|---|---|---|
| 0 | Start | 0 | One moon | 50 |
| 1 | 1 | 1 | One quota | 75 |
| 2 | 2 | 3 | 2 quotas | 100 |
| 3 | 4 | 7 | 3 quotas | 125 |
| 4 | 8 | 15 | 4 quotas | 150 |
| 5 | 16 | 31 | 5 quotas | 175 |
| 6 | 32 | 63 | 6 quotas | 200 |
| 7 | 64 | 127 | 7 quotas | 225 |
| 8 | 128 | 255 | 8 quotas | 250 |
| 9 | 256 | 511 | 9 quotas | 275 |
| 10 | 512 | 1,023 | 10 quotas | 300 |
| 11 | 1,024 | 2,047 | Permanent | 325 |

**Level 11 is the last one.** You can't research this path any further.

## How it works with other things
- **[Scare Horn](Item-Scare-Horn.md):** it makes the horn's noise quieter, but doesn't change who it stuns.
- **[Music Box Decoy](Item-Music-Box-Decoy.md):** if you're within 1.5 m of the decoy, its noise doesn't reach as far either.
- **Other players:** if several players are within 1.5 m of a noise, the mod only checks one of them. If that player doesn't have Hushed Steps, the noise isn't reduced.
- **[Low Profile](Item-Low-Profile.md):** that makes you harder to see, so the two work separately.

## Related pages
- [Wearable gear](Wearable-Gear.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
