# Wearable gear

> **Spoilers:** this page explains how everything works.

Wearable gear is an effect that stays on you, so it doesn't use an item slot. There are nine kinds. If you buy one, it comes as a kit. If a robot makes one, it turns on when you take it. See [Buying and making gear](Buying-and-Making-Gear.md).

**Item pages:** [Featherfall](Item-Featherfall.md), [Float Vest](Item-Float-Vest.md), [Fog Vision](Item-Fog-Vision.md), [Headlamp](Item-Headlamp.md), [Hoarding Exoskeleton](Item-Hoarding-Exoskeleton.md), [Hushed Steps](Item-Hushed-Steps.md), [Low Profile](Item-Low-Profile.md), [Plating](Item-Plating.md), [Wayfinder](Item-Wayfinder.md).

## Recipes
| Gear | Items | Tag | Base price |
|---|---|---|---|
| Featherfall | Hairdryer, Cracked jetpack thruster | `air` | 40 |
| Plating | Metal sheet, Stop sign, Yield sign | `metal` | 60 |
| Hushed Steps | Whoopie cushion, Toilet paper, Earth Leviathan tissue sample, Forest Keeper tissue sample, Old Bird tissue sample, Eyeless dog tissue sample | `soft` | 50 |
| Low Profile | Comedy, Tragedy, Earth Leviathan tissue sample, Forest Keeper tissue sample, Old Bird tissue sample, Eyeless dog tissue sample | `disguise` | 70 |
| Headlamp | Fancy lamp | `light` | 35 |
| Wayfinder | Steering wheel | `navigation` | 45 |
| Fog Vision | Magnifying glass | `optics` | 40 |
| Hoarding Exoskeleton | Hoarding bug specimen | - | 70 |
| Float Vest | Rubber Ducky, Plastic fish | `floaty` | 35 |

The Hoarding Exoskeleton only uses Hoarding bug specimens. [Specimens](Specimens.md) explains how to get specimens and tissue samples.

## Effects at each level
*L* is the effect level. Gear starts at level 1 when you unlock it.

| Gear | Formula | L1 | L2 | L3 | L4 | L5 |
|---|---|---|---|---|---|---|
| Featherfall: less fall damage | Damage x 0.6^L, then none from L5 | 40% | 64% | 78.4% | 87% | 100% |
| Plating: less damage | Damage x 0.85^L | 15% | 27.8% | 38.6% | 47.8% | 55.6% |
| Hushed Steps: heard from less far away | Range and loudness x 0.75^L | 25% | 43.8% | 57.8% | 68.4% | 76.3% |
| Low Profile: seen from less far away | Range x 0.8^L | 20% | 36% | 48.8% | 59% | 67.2% |
| Headlamp: light range | 14 + 5 x L m | 19 m | 24 m | 29 m | 34 m | 39 m |
| Fog Vision: thinner fog | 1 + 1.5 x L | 2.5x | 4x | 5.5x | 7x | 8.5x |
| Hoarding Exoskeleton: less weight | Extra weight x 0.85^L | 15% | 27.8% | 38.6% | 47.8% | 55.6% |
| Float Vest: slower sinking and air loss | Rate x 0.6^L | 40% | 64% | 78.4% | 87% | 92.2% |

**Wayfinder** has three levels. Level 1 shows the main entrance, level 2 adds fire exits and level 3 adds distances.

Only Featherfall and Wayfinder have an effect limit.

## How each one works
- **Featherfall** reduces fall damage. It stacks with Plating. The two are multiplied together, then the damage is rounded to a whole number.
- **Plating** reduces all damage that uses the game's normal damage function, including falls. It doesn't affect anything that kills you outright.
- **Hushed Steps** affects noises made within 1.5 m of you, if enemies would hear them using the game's normal noise function. That isn't just footsteps. If several players are that close, the mod only checks one of them. If that player doesn't have Hushed Steps, the noise isn't reduced.
- **Low Profile** changes four of the game's line-of-sight checks. It doesn't help if a creature finds you in another way.
- **Headlamp** is a light that everyone can see. Press **H** to turn it on or off. Its angle is 55 + 8 x L degrees, up to 90. You can change the key in [Settings](Settings.md).
- **Wayfinder** shows a bar at the top of the screen. Outside, it points to ways in. Inside, it points to ways out. It only shows doors within 90 degrees of where you're facing. `MAIN` is the main entrance and `EXIT` is a fire exit. The bar doesn't show in orbit or at the Company.
- **Fog Vision** only changes the fog you see. It updates every 2 seconds and doesn't work at the Company.
- **Hoarding Exoskeleton** makes what you carry feel lighter. The items' real weight doesn't change.
- **Float Vest** makes you sink more slowly, and makes your air run out more slowly.

## How long it lasts
| Duration level | How long it lasts |
|---|---|
| 0 | One moon |
| 1 | One quota |
| 2 to 10 | That many quotas |
| 11 | Permanent |

Level 11 takes 2,047 pieces in total by default. See [Research](Research.md).

- **One moon** ends when the ship leaves a moon. Leaving the Company doesn't count.
- **Quotas are counted in deadline days.** If you turn it on before the deadline day, that day is the first one counted. If you turn it on *on* the deadline day, the first one counted is in the next quota.
- The effect ends when the **last deadline day it counts starts**. If it lasts one quota and you turn it on the day before the deadline, it ends the next day.
- An effect keeps the level and duration it had when you turned it on. Turn on a new one to get upgrades.

## Individual or Global
The host chooses one of these for each kind of gear:
- **Individual** (the default): it only works for the player who turned it on.
- **Global:** it works for the whole crew. If more than one player has turned on the same gear, the strongest counts. It keeps working if the player who turned it on leaves the lobby.

The mod remembers who turned on each effect. If the host changes it back to Individual, only those players keep it. Each player can still turn their own Headlamp off. Global kits cost more by default. See [Buying and making gear](Buying-and-Making-Gear.md).

## The effects list
The list on the left of the screen shows your effects and how long each one has left:
1. **Short effects come first**, and the ones ending soonest are at the top. These are the Stim Shot, Trap Jammer, LIDAR Pulse, Shade Cloak and Spore Bomb cover. You only see the Stim Shot, Trap Jammer and LIDAR Pulse if you used them.
2. **Wearable gear comes next:** moons, then quotas, then permanent.

Global effects say "(crew)", and a Headlamp that's off says "(off)". Each kind of wearable gear is only listed once. The list shows the strongest one. If there's a tie, it shows the one that lasts longest. Press **J** to hide or show the list.
