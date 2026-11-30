# Frag Grenade

> **Spoilers:** this page explains how everything works.

## What it does
![Frag Grenade, on the ground at the Company](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/frag-grenade.jpg)

*Taken in the game (v81) with an extra light. The model is [Low-Poly M67](https://sketchfab.com/3d-models/low-poly-m67-c233d27d001d4d19aab9f35bf171f1a5) by TastyTony, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), changed for this mod (see [CREDITS.md](https://github.com/9-7-8/company-rnd/blob/master/CREDITS.md)).*

It explodes instead of flashing. **The explosion can hurt enemies and players, including you.**

## At a glance
|  | Default |
|---|---|
| Type | [Weapons](Weapons.md) |
| Price | 40 credits |
| Unlock first | [Portable Mine](Item-Portable-Mine.md) |
| To unlock it | 1 accepted piece (below) |
| What you get | Frag Grenade |
| Upgrade paths | Effect, Yield |

## How to get it
1. **Unlock it.** Research one piece of anything listed under *What you can research it with*, at a bench at the Company. You need to unlock [Portable Mine](Item-Portable-Mine.md) first.
2. **Get one.** Buy it with `CRD STORE` on the ship's terminal, or have a robot make it for free. Bought items come by dropship. Robot-made ones appear at your feet when you take them from the bench.

**Price:** 40 x `PriceMultiplier` (default 1). Upgrades don't change it. See [Buying and making gear](Buying-and-Making-Gear.md).

## What you can research it with
These are all the vanilla and Company R&D items in the mod's lists that work, with default settings and no other mods. **Any of them can be mixed.** They all work for the unlock and for every upgrade path.

### Scrap
| Scrap | Why it works | Works for |
|---|---|---|
| Easter egg | Named in the recipe; tag `explosive`: "egg" is in its name | Unlock and all its paths |
| Egg | Tag `explosive`: "egg" is in its name | Unlock and all its paths |
| Egg beater | Tag `explosive`: "egg" is in its name | Unlock and all its paths |

### Other items
| Item | Why it works | Works for |
|---|---|---|
| [Disarmed landmine](Item-Disarmed-landmine.md) | Tag `explosive`: "mine" is in its name | Unlock and all its paths |
| [Stun grenade](Item-Stun-grenade.md) | Tag `explosive`: "grenade" is in its name | Unlock and all its paths |

Other items, such as modded scrap, can also work if they have the tag `explosive`. Some modded scrap also works because its closest vanilla match is Easter egg. See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md).

## Best moons
The best moons for finding any of the scrap listed above, all counted together. They're ranked by how many useful pieces you can expect on one visit. The route cost doesn't change the order.

| Moon | Useful pieces you can expect | Route cost | Most common useful scrap |
|---|---|---|---|
| 20 Adamance | 1.61 | Free | Easter egg |
| 56 Vow | 1.28 | Free | Egg beater |
| 85 Rend | 1.13 | 550 credits | Easter egg |
| 220 Assurance | 1.1 | Free | Egg beater |
| 61 March | 1.04 | Free | Easter egg |

**Egg** isn't on any moon's normal scrap list, so it isn't counted here. The game may place it, or make it drop, in another way. We haven't confirmed how.

These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out.

## How to use it
Throw it like a Stun grenade, and get well outside its damage radius. It disappears after it explodes. It uses your current effect level when it explodes, not the one from when you bought it.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

### Effect
Both radii get bigger, and the non-lethal damage goes up. The table shows the numbers the mod gives to the game's explosion function. The game decides what happens to each target, and what can block the explosion.

| Level | Pieces for this step | Total pieces | Kill radius | Damage radius | Non-lethal damage setting |
|---|---|---|---|---|---|
| 1 | Start | 0 | 2.5 m | 6 m | 50 |
| 2 | 1 | 1 | 3 m | 7 m | 60 |
| 3 | 2 | 3 | 3.5 m | 8 m | 70 |
| 4 | 4 | 7 | 4 m | 9 m | 80 |
| 5 | 8 | 15 | 4.5 m | 10 m | 90 |
| 6 | 16 | 31 | 5 m | 11 m | 100 |
| 7 | 32 | 63 | 5.5 m | 12 m | 110 |
| 8 | 64 | 127 | 6 m | 13 m | 120 |
| 9 | 128 | 255 | 6.5 m | 14 m | 130 |
| 10 | 256 | 511 | 7 m | 15 m | 140 |

**It goes on after level 10, with no limit.** The step to level 11 takes 512 pieces. Each later step takes 2 times as many, up to 1,000,000 pieces for one step. Level 1 is what you get when you unlock it, so it doesn't need any more pieces. The unlock's one piece isn't in the total.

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

## How it works with other things
- **[Stun grenade](Item-Stun-grenade.md) upgrades:** they don't change Frag Grenades, and Frag Grenade upgrades don't change Stun grenades.
- **[Freeze Ray](Item-Freeze-Ray.md):** the double damage only works on hits that use the game's normal enemy-hit function. We haven't confirmed whether explosions use it.
- **[Portable Mine](Item-Portable-Mine.md):** Frag Grenade upgrades don't change a mine's explosion.

## Related pages
- [Weapons](Weapons.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
