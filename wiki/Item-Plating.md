# Plating

> **Spoilers:** this page explains how everything works.

## What it does
It reduces the damage you take from anything that uses the game's normal damage function, including falls.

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
| Big bolt | Tag `metal`: "bolt" is in its name | Unlock and effect |
| Large axle | Tag `metal`: "axle" is in its name | Unlock and effect |
| Metal sheet | Named in the recipe; tag `metal`: "metal" is in its name and "sheet" is in its name | Unlock and effect |
| Stop sign | Named in the recipe; tag `metal`: "sign" is in its name | Unlock and effect |
| Yield sign | Named in the recipe; tag `metal`: "sign" is in its name | Unlock and effect |

Other items, such as modded scrap, can also work if they have the tag `metal`. Some modded scrap also works because its closest vanilla match is Metal sheet, Stop sign or Yield sign. See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md).

## Best moons
The best moons for finding any of the scrap listed above, all counted together. They're ranked by how many useful pieces you can expect on one visit. The route cost doesn't change the order.

| Moon | Useful pieces you can expect | Route cost | Most common useful scrap |
|---|---|---|---|
| 21 Offense | 7.3 | Free | Large axle |
| 5 Embrion | 5.07 | 150 credits | Metal sheet |
| 61 March | 4.56 | Free | Big bolt |
| 41 Experimentation | 4.03 | Free | Metal sheet |
| 220 Assurance | 2.71 | Free | Big bolt |

These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out.

## How to use it
Once it's researched, it works by itself for everyone in the crew. You don't need to hold or press anything.

## Upgrade paths
These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before.

### Effect
You take less damage. The last three columns show what some example hits would do to you without Featherfall. Damage is rounded to a whole number, and an exact half goes to the nearest even number. That's why small hits don't always change at each level.

| Level | Pieces for this step | Total pieces | Less damage | 100 damage becomes | 20 damage becomes | 5 damage becomes | What the bench says |
|---|---|---|---|---|---|---|---|
| 1 | Start | 0 | 15% | 85 | 17 | 4 | 15% less damage |
| 2 | 1 | 1 | 27.75% | 72 | 14 | 4 (no change) | 28% less damage |
| 3 | 2 | 3 | 38.59% | 61 | 12 | 3 | 39% less damage |
| 4 | 4 | 7 | 47.8% | 52 | 10 | 3 (no change) | 48% less damage |
| 5 | 8 | 15 | 55.63% | 44 | 9 | 2 | 56% less damage |
| 6 | 16 | 31 | 62.29% | 38 | 8 | 2 (no change) | 62% less damage |
| 7 | 32 | 63 | 67.94% | 32 | 6 | 2 (no change) | 68% less damage |
| 8 | 64 | 127 | 72.75% | 27 | 5 | 1 | 73% less damage |
| 9 | 128 | 255 | 76.84% | 23 | 5 (no change) | 1 (no change) | 77% less damage |
| 10 | 256 | 511 | 80.31% | 20 | 4 | 1 (no change) | 80% less damage |

**It goes on after level 10, with no limit.** The step to level 11 takes 512 pieces. Each later step takes 2 times as many, up to 1,000,000 pieces for one step. Level 1 is what you get when you unlock it, so it doesn't need any more pieces. The unlock's one piece isn't in the total.

## How it works with other things
- **[Featherfall](Item-Featherfall.md):** both reduce fall damage. They're multiplied together first, then the damage is rounded once.
- **Kits from older saves:** if you still have one running, the stronger of the kit and the researched level counts.
- It doesn't stop anything that kills you outright.

## Related pages
- [Passive upgrades](Wearable-Gear.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
