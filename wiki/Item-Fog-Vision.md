# Fog Vision

> **Spoilers:** this page explains how everything works.

## What it does
It makes fog look thinner on your own screen, so you can see further.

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
| Magnifying glass | Named in the recipe; tag `optics`: "magnif" is in its name | Unlock and effect |

### Other items
| Item | Why it works | Works for |
|---|---|---|
| Binoculars | Tag `optics`: "binocular" is in its name. It's in the game's item list, but we don't know a normal way to get one | Unlock and effect |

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
Once it's researched, it works by itself for everyone in the crew. It updates every 2 seconds, or straight away if its level changes. It doesn't work at the Company.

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

## How it works with other things
- It only changes what each player sees on their own screen. Enemies aren't affected.
- It only changes the game's fog. It doesn't clear the glowing dots from a [Spore Bomb](Item-Spore-Bomb.md).

## Related pages
- [Passive upgrades](Wearable-Gear.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
