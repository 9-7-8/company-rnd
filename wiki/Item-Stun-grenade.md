# Stun grenade

> **Spoilers:** this page explains how everything works.

## What it does
![Stun grenade, on the ground at the Company](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/stun-grenade.jpg)

*Taken in the game (v81) with an extra light. It uses the game's own model.*

It's a vanilla grenade. From effect level 2, upgrades also stun living enemies in a set range, even through walls.

## At a glance
|  | Default |
|---|---|
| Type | [Vanilla items with upgrades](Upgrading-Vanilla-Items.md) |
| To unlock upgrades | Nothing, so you can upgrade it straight away |
| Upgrades apply to | Every normal copy the crew has or finds |
| Upgrade paths | Effect |

## How to get it
Get it in the usual way for the game. `CRD STORE` doesn't sell the normal version. You don't unlock its upgrades: put one of the items below on a bench at the Company.

## What you can research it with
These are all the vanilla and Company R&D items in the mod's lists that work, with default settings and no other mods. **Any of them can be mixed.** They all work for its upgrade path.

### Scrap
| Scrap | Why it works | Works for |
|---|---|---|
| Easter egg | Named in the recipe | Effect |
| Egg | Named in the recipe | Effect |
| Homemade flashbang | Named in the recipe; tag `thrown`: it has the word "flashbang" | Effect |
| Magic 7 ball | Tag `thrown`: it has the word "ball" | Effect |
| Soccer ball | Named in the recipe; tag `thrown`: it has the word "ball" | Effect |

### Other items
| Item | Why it works | Works for |
|---|---|---|
| [Stun grenade](Item-Stun-grenade.md) | The item itself | Effect |

Other items, such as modded scrap, can also work if they have the tag `thrown`. Some modded scrap also works because its closest vanilla match is Easter egg, Egg, Homemade flashbang or Soccer ball. See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md).

## Best moons
The best moons for finding any of the scrap listed above, all counted together. They're ranked by how many useful pieces you can expect on one visit. The route cost doesn't change the order.

| Moon | Useful pieces you can expect | Route cost | Most common useful scrap |
|---|---|---|---|
| 68 Artifice | 2.25 | 1500 credits | Soccer ball |
| 85 Rend | 2.14 | 550 credits | Easter egg |
| 5 Embrion | 1.53 | 150 credits | Easter egg |
| 61 March | 1.37 | Free | Easter egg |
| 220 Assurance | 1.15 | Free | Easter egg |

**Egg** isn't on any moon's normal scrap list, so it isn't counted here. The game may place it, or make it drop, in another way. We haven't confirmed how.

These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out.

## How to use it
Throw it in the usual way. It still has its normal flash. The extra stun only checks how far away enemies are, so walls don't block it. This path doesn't change how the normal flash affects players.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

### Effect
From level 2, it adds a stun that gets bigger and lasts longer. Level 1 adds nothing, so there's no extra radius or time to show. How an enemy reacts to being stunned depends on the game.

| Level | Pieces for this step | Total pieces | Extra stun radius | Extra stun |
|---|---|---|---|---|
| 1 | Start | 0 | None (vanilla) | None (vanilla) |
| 2 | 1 | 1 | 14 m | 6.5 s |
| 3 | 2 | 3 | 16 m | 8 s |
| 4 | 4 | 7 | 18 m | 9.5 s |
| 5 | 8 | 15 | 20 m | 11 s |
| 6 | 16 | 31 | 22 m | 12.5 s |
| 7 | 32 | 63 | 24 m | 14 s |
| 8 | 64 | 127 | 26 m | 15.5 s |
| 9 | 128 | 255 | 28 m | 17 s |
| 10 | 256 | 511 | 30 m | 18.5 s |

**It goes on after level 10, with no limit.** The step to level 11 takes 512 pieces. Each later step takes 2 times as many, up to 1,000,000 pieces for one step. Level 1 is the same as vanilla.

## How it works with other things
- **[Frag Grenade](Item-Frag-Grenade.md) and [Portable Mine](Item-Portable-Mine.md):** Stun grenade upgrades don't change either one. You can use Stun grenades to research both, though. You need to unlock Portable Mine before Frag Grenade.
- **[Specimen Jar](Item-Specimen-Jar.md):** you can catch a small creature from the jar's list while it's stunned.
- **[Freeze Ray](Item-Freeze-Ray.md):** this stun doesn't make enemies take double damage.

## The (stock) version
If the host turns on `BuyStockVersion` (off by default), and the game's store sells the Stun grenade, `CRD STORE` also sells a **Stun grenade (stock)**. It's a separate item and has no upgrades of its own. It costs the game's normal price, which comes from the game. It doesn't get Stun grenade upgrades, because it has a different name. It isn't the normal Stun grenade, so the recipe doesn't include it by name.

## Related pages
- [Upgrading vanilla items](Upgrading-Vanilla-Items.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
