# Radar-booster

> **Spoilers:** this page explains how everything works.

## What it does
![Radar-booster, on the ground at the Company](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/radar-booster.jpg)

*Taken in the game (v81) with an extra light. It uses the game's own model.*

It's a vanilla radar tool. Upgrades make its flash recharge faster.

## At a glance
|  | Default |
|---|---|
| Type | [Vanilla items with upgrades](Upgrading-Vanilla-Items.md) |
| To unlock upgrades | Nothing, so you can upgrade it straight away |
| Upgrades apply to | Every normal copy the crew has or finds |
| Upgrade paths | Cooldown |

## How to get it
Get it in the usual way for the game. `CRD STORE` doesn't sell the normal version. You don't unlock its upgrades: put one of the items below on a bench at the Company.

## What you can research it with
These are all the vanilla and Company R&D items in the mod's lists that work, with default settings and no other mods. **Any of them can be mixed.** They all work for its upgrade path.

### Scrap
| Scrap | Why it works | Works for |
|---|---|---|
| Clock | Named in the recipe; tag `signal`: it has the word "clock" | Cooldown |
| Control pad | Named in the recipe | Cooldown |
| Magic 7 ball | Named in the recipe | Cooldown |
| Remote | Named in the recipe | Cooldown |
| Steering wheel | Named in the recipe | Cooldown |

### Other items
| Item | Why it works | Works for |
|---|---|---|
| [Radar-booster](Item-Radar-booster.md) | The item itself | Cooldown |

Other items, such as modded scrap, can also work if they have the tag `signal`. Some modded scrap also works because its closest vanilla match is Clock, Control pad, Magic 7 ball, Remote or Steering wheel. See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md).

## Best moons
The best moons for finding any of the scrap listed above, all counted together. They're ranked by how many useful pieces you can expect on one visit. The route cost doesn't change the order.

| Moon | Useful pieces you can expect | Route cost | Most common useful scrap |
|---|---|---|---|
| 85 Rend | 1.8 | 550 credits | Clock |
| 68 Artifice | 1.54 | 1500 credits | Clock |
| 21 Offense | 1.47 | Free | Control pad |
| 20 Adamance | 0.84 | Free | Remote |
| 220 Assurance | 0.78 | Free | Steering wheel |

These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out.

## How to use it
Use it in the usual way. Upgrades make the wait between flashes shorter. They don't change its flash or radar range. How long the wait normally is comes from the game.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

### Cooldown
It works faster. The vanilla time comes from the game, so the table shows the share of that time it takes.

| Level | Pieces for this step | Total pieces | Flash recharge time |
|---|---|---|---|
| 0 | Start | 0 | 100% of vanilla |
| 1 | 1 | 1 | 80% of vanilla |
| 2 | 2 | 3 | 64% of vanilla |
| 3 | 4 | 7 | 51.2% of vanilla |
| 4 | 8 | 15 | 40.96% of vanilla |
| 5 | 16 | 31 | 32.77% of vanilla |
| 6 | 32 | 63 | 26.21% of vanilla |
| 7 | 64 | 127 | 20.97% of vanilla |
| 8 | 128 | 255 | 16.78% of vanilla |
| 9 | 256 | 511 | 13.42% of vanilla |
| 10 | 512 | 1,023 | 10.74% of vanilla |

**It goes on after level 10, with no limit.** The step to level 11 takes 1,024 pieces. Each later step takes 2 times as many, up to 1,000,000 pieces for one step.

## How it works with other things
- **[Stun grenade](Item-Stun-grenade.md):** its upgrades don't change the Radar-booster's flash.

## The (stock) version
If the host turns on `BuyStockVersion` (off by default), and the game's store sells the Radar-booster, `CRD STORE` also sells a **Radar-booster (stock)**. It's a separate item and has no upgrades of its own. It costs the game's normal price, which comes from the game. It doesn't get Radar-booster upgrades, because it has a different name. It isn't the normal Radar-booster, so the recipe doesn't include it by name.

## Related pages
- [Upgrading vanilla items](Upgrading-Vanilla-Items.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
