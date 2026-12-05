# Passive upgrades

> **Spoilers:** this page explains how everything works.

Passive upgrades are effects that work by themselves. There are nine kinds. **Research one once at a robot and it works for the whole crew, for the rest of the game.** There's nothing to buy, carry or turn on, and they aren't sold or made by robots. Each effect level you research applies to everyone as soon as it's confirmed at the robot.

**Item pages:** [Featherfall](Item-Featherfall.md), [Float Vest](Item-Float-Vest.md), [Fog Vision](Item-Fog-Vision.md), [Headlamp](Item-Headlamp.md), [Hoarding Exoskeleton](Item-Hoarding-Exoskeleton.md), [Hushed Steps](Item-Hushed-Steps.md), [Low Profile](Item-Low-Profile.md), [Plating](Item-Plating.md), [Wayfinder](Item-Wayfinder.md).

## How to get one
1. Put an item from its recipe on an idle robot's bench at the Company, and choose the unlock. See [Research](Research.md).
2. When the research finishes on the deadline day, the robot waits for you. Walk up to it at the Company and press **E** to confirm. Anyone in the crew can do this.
3. From then on, everyone in the crew has it, including players who join later. More pieces on the **Effect** path make it stronger for everyone.

Passive upgrades only have an Effect path. They don't have a duration, so nothing runs out. Getting fired keeps them unless the host turns `KeepUpgrades` off. See [What you keep and lose](What-You-Keep-and-Lose.md).

## Recipes
| Upgrade | Items | Tag |
|---|---|---|
| Featherfall | Hairdryer, Cracked jetpack thruster | `air` |
| Plating | Metal sheet, Stop sign, Yield sign | `metal` |
| Hushed Steps | Whoopie cushion, Toilet paper, Earth Leviathan tissue sample, Forest Keeper tissue sample, Old Bird tissue sample, Eyeless dog tissue sample | `soft` |
| Low Profile | Comedy, Tragedy, Earth Leviathan tissue sample, Forest Keeper tissue sample, Old Bird tissue sample, Eyeless dog tissue sample | `disguise` |
| Headlamp | Fancy lamp | `light` |
| Wayfinder | Steering wheel | `navigation` |
| Fog Vision | Magnifying glass | `optics` |
| Hoarding Exoskeleton | Hoarding bug specimen | - |
| Float Vest | Rubber Ducky, Plastic fish | `floaty` |

The Hoarding Exoskeleton only uses Hoarding bug specimens. [Specimens](Specimens.md) explains how to get specimens and tissue samples.

## Effects at each level
*L* is the effect level. An upgrade starts at level 1 when you research it.

| Upgrade | Formula | L1 | L2 | L3 | L4 | L5 |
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

## Older saves and kits
In version 0.5.5 and earlier, passive upgrades were bought as kits and lasted for a number of moons or quotas. In a save from one of those versions:
- an effect that's still running keeps going until it ends. While it runs, the stronger of it and the researched level counts.
- a kit you still have says the crew doesn't need it once that upgrade is researched. If it isn't researched, the kit still works as before.
- passive gear a robot made that's still on its bench is cleared off the bench when someone tries to take it.

## The effects list
The list on the left of the screen shows your effects:
1. **Short effects come first**, and the ones ending soonest are at the top. These are the Stim Shot, Trap Jammer, LIDAR Pulse, Shade Cloak and Spore Bomb cover. You only see the Stim Shot, Trap Jammer and LIDAR Pulse if you used them.
2. **Passive upgrades come next.** Researched ones say *permanent*. An effect from a kit in an older save shows the moons or quotas it has left.

A Headlamp that's off says "(off)". Each passive upgrade is only listed once. Press **J** to hide or show the list.
