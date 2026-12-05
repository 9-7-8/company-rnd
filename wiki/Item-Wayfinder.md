# Wayfinder

> **Spoilers:** this page explains how everything works.

## What it does
It shows a bar at the top of your screen that points towards entrances and exits.

## At a glance
|  | Default |
|---|---|
| Type | [Passive upgrades](Wearable-Gear.md) |
| Unlock first | Nothing |
| To unlock it | 1 accepted piece (below) |
| Once researched | Works for the whole crew, for the rest of the game |
| Sold or made by robots | No: researching it is enough |
| Upgrade paths | Effect |

## How to get it
Research one piece of anything listed under *What you can research it with*, at a robot's bench at the Company. When the research is finished, walk up to the robot and confirm it. From then on it works for everyone in the crew, for the rest of the game. There's nothing to buy, carry or turn on, and each effect level you research applies to everyone straight away. It isn't sold, and robots don't make it. See [Passive upgrades](Wearable-Gear.md).

## What you can research it with
These are all the vanilla and Company R&D items in the mod's lists that work, with default settings and no other mods. **Any of them can be mixed.** They all work for the unlock and for its upgrade path.

### Scrap
| Scrap | Why it works | Works for |
|---|---|---|
| Steering wheel | Named in the recipe; tag `navigation`: "wheel" is in its name | Unlock and effect |

### Other items
| Item | Why it works | Works for |
|---|---|---|
| Mapper | Tag `navigation`: "map" is in its name. It's in the game's item list, but we don't know a normal way to get one | Unlock and effect |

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

## How it works with other things
- Distances don't include height, or how far you'd have to walk. They're flat, straight lines.
- **[LIDAR Pulse](Item-LIDAR-Pulse.md):** that shows the shape of the rooms around you. It doesn't change the bar.

## Related pages
- [Passive upgrades](Wearable-Gear.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
