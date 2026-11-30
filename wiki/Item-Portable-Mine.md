# Portable Mine

> **Spoilers:** this page explains how everything works.

## What it does
![Portable Mine, on the ground at the Company](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/portable-mine.jpg)

*Taken in the game (v81) with an extra light. The model is [Little Explosives - C4](https://sketchfab.com/3d-models/little-explosives-c4-81c7ab09410046f09fac6e660f2816b9) by AJVFX, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), changed for this mod (see [CREDITS.md](https://github.com/9-7-8/company-rnd/blob/master/CREDITS.md)).*

You throw it like a Stun grenade. When its timer ends, it becomes a real landmine instead of exploding. **Players and enemies can both set it off.**

## At a glance
|  | Default |
|---|---|
| Type | [Weapons](Weapons.md) |
| Price | 50 credits |
| Unlock first | Nothing |
| To unlock it | 1 accepted piece (below) |
| What you get | Portable Mine |
| Upgrade paths | Yield |

## How to get it
1. **Unlock it.** Research one piece of anything listed under *What you can research it with*, at a bench at the Company.
2. **Get one.** Buy it with `CRD STORE` on the ship's terminal, or have a robot make it for free. Bought items come by dropship. Robot-made ones appear at your feet when you take them from the bench.

**Price:** 50 x `PriceMultiplier` (default 1). Upgrades don't change it. See [Buying and making gear](Buying-and-Making-Gear.md).

## What you can research it with
These are all the vanilla and Company R&D items in the mod's lists that work, with default settings and no other mods. **Any of them can be mixed.** They all work for the unlock and for its upgrade path.

### Scrap
| Scrap | Why it works | Works for |
|---|---|---|
| Easter egg | Named in the recipe; tag `explosive`: "egg" is in its name | Unlock and yield |
| Egg | Tag `explosive`: "egg" is in its name | Unlock and yield |
| Egg beater | Tag `explosive`: "egg" is in its name | Unlock and yield |

### Other items
| Item | Why it works | Works for |
|---|---|---|
| [Disarmed landmine](Item-Disarmed-landmine.md) | Named in the recipe; tag `explosive`: "mine" is in its name | Unlock and yield |
| [Stun grenade](Item-Stun-grenade.md) | Tag `explosive`: "grenade" is in its name | Unlock and yield |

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
Throw it and move away.
- **If it's more than 2 m from you** (not counting height) when the timer ends, the mine appears where it is.
- **If it's closer, or still in your hands,** the mine appears up to 2.5 m ahead of you. Walls can bring it closer, but it's always placed at least 1.3 m away.
- **When it arms:** it stays off for at least 1 second, then waits for every living player to be at least 1.6 m away. After waiting up to 10 more seconds, **it arms even if someone is still close**.
- An enemy within 1.3 m sets it off once it's armed. Players can set it off in the same way as the game's landmines.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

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
- **[Trap Jammer](Item-Trap-Jammer.md):** it can switch off an armed mine for a while.
- **[Disarmed landmine](Item-Disarmed-landmine.md):** you can use one for this mine's research. You can't pack up a Portable Mine to get one, though.
- **[Frag Grenade](Item-Frag-Grenade.md):** you need to unlock Portable Mine first.
- The explosion comes from the game, so the game decides how much damage it does.

## Related pages
- [Weapons](Weapons.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
