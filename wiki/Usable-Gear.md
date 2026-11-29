# Usable gear

> **Spoilers:** this page explains how everything works.

You carry these gadgets like any other item, and left-click to use them. This page covers seven of them. The Specimen Jar and six more gadgets are on [Specimens](Specimens.md). They follow the same rules for uses, waiting and yield.

**Item pages:** [Flare Pack](Item-Flare-Pack.md), [LIDAR Pulse](Item-LIDAR-Pulse.md), [Recall Beacon](Item-Recall-Beacon.md), [Relay Beacon](Item-Relay-Beacon.md), [Scare Horn](Item-Scare-Horn.md), [Stim Shot](Item-Stim-Shot.md), [Trap Jammer](Item-Trap-Jammer.md).

## Recipes
| Gear | Items | Tag | Base price | Needs first |
|---|---|---|---|---|
| Recall Beacon | Broken teleporter core | - | 70 | - |
| Relay Beacon | Broken teleporter core | - | 90 | Recall Beacon |
| LIDAR Pulse | Laser pointer | `optics` | 40 | - |
| Trap Jammer | Remote | `electronic` | 60 | - |
| Scare Horn | Airhorn, Clown horn | `noisy` | 45 | - |
| Stim Shot | Flask, Chemical jug | `chemical` | 30 | - |
| Flare Pack | Old phone | `light` | 20 | - |

## Effects at each level
*L* is the effect level.

| Gear | Formula | L1 | L2 | L3 |
|---|---|---|---|---|
| Recall Beacon | Two levels | You drop your items | You keep your items | - |
| Relay Beacon | Two levels | You drop your items | You keep your items | - |
| LIDAR Pulse | 15 + 5L m, for 4 + 2L s | 20 m, 6 s | 25 m, 8 s | 30 m, 10 s |
| Trap Jammer | 12 + 4L m, for 6 + 3L s | 16 m, 9 s | 20 m, 12 s | 24 m, 15 s |
| Scare Horn | 10 + 3L m, 1.5 + 0.75L s stun | 13 m, 2.25 s | 16 m, 3 s | 19 m, 3.75 s |
| Stim Shot | +15L% speed, for 6 + 2L s | +15%, 8 s | +30%, 10 s | +45%, 12 s |
| Flare Pack | Burns for 60 + 30L s | 90 s | 120 s | 150 s |

Only the two beacons have an effect limit.

### Recall Beacon
It teleports you to the ship, even from inside the facility. At level 1, you drop what you're carrying first.

### Relay Beacon
1. **Use it once** to mark where you're standing. This doesn't use up one of its uses, but **it does start the wait**.
2. **After the wait, use it again** to teleport back. At level 1, you drop what you're carrying first.

If the beacon has uses left, you can return to the same spot again. **You can't mark a different spot** with that beacon until the game loads it again. The spot isn't saved.

**Take care when you change moons.** Leaving a moon doesn't clear the spot. On another moon, the beacon would send you to the same map coordinates there. It's safer to use a new beacon.

Each player's game only knows the spot that player marked. If you pass the beacon to someone else, their first use marks their own spot.

### LIDAR Pulse
It covers the walls, floors and ceilings around you with glowing dots. Only you can see them. It checks 600 + 200L directions, up to 10,000.

### Trap Jammer
It switches off every active turret and landmine in range, including Portable Mines. When the time is up, it switches them back on. Walls don't block it. Yellow rings mark every turret and mine in range, even ones that were already off.

While they're off, you can pack up turrets and landmines, but not Portable Mines. See [The Company base](The-Company-Base.md).

### Scare Horn
It tries to stun every living enemy in range, even through walls. **It also makes a noise** that enemies can hear up to 30 m away. Hushed Steps makes the noise quieter and reduces that distance. See [Wearable gear](Wearable-Gear.md).

### Stim Shot
It fills your stamina, then stops it dropping below 60% until the effect ends. It also shakes your view and makes it wobble for a moment. **If you take another dose before the first one ends, their speed boosts multiply.**

### Flare Pack
It drops a red light 0.6 m in front of you. Everyone can see it, and its light reaches 18 m. The mod doesn't make it attract or scare enemies.

## Number of uses
| Duration level | 0 | 1 | 2 | 3 | 4 | 5 | 10 | 11 |
|---|---|---|---|---|---|---|---|---|
| Uses | 1 | 3 | 5 | 7 | 9 | 11 | 21 | Unlimited |

Up to level 10, the formula is **1 + 2 x duration level**. Level 11 takes 2,047 pieces in total by default. See [Research](Research.md).

- An item's number of uses is set when it's first used. Later upgrades don't add uses to it.
- The number of uses left is saved with the item.
- The item disappears after its last use.

## Waiting between uses
Each cooldown level makes the wait 30% shorter, but never less than 1 second. The battery bar shows how much of the wait has passed, so charging the item doesn't help. The wait isn't saved.

| Gear | Level 0 | Level 1 | Level 2 | Level 3 | Reaches 1 s at |
|---|---|---|---|---|---|
| Recall Beacon | 10 s | 7 s | 4.9 s | 3.43 s | Level 7 |
| Relay Beacon | 20 s | 14 s | 9.8 s | 6.86 s | Level 9 |
| LIDAR Pulse | 15 s | 10.5 s | 7.35 s | 5.14 s | Level 8 |
| Trap Jammer | 10 s | 7 s | 4.9 s | 3.43 s | Level 7 |
| Scare Horn | 10 s | 7 s | 4.9 s | 3.43 s | Level 7 |
| Stim Shot | 10 s | 7 s | 4.9 s | 3.43 s | Level 7 |
| Flare Pack | 10 s | 7 s | 4.9 s | 3.43 s | Level 7 |
| Specimen Jar | 2 s | 1.4 s | 1 s | 1 s | Level 2 |
| Spore Bomb | 20 s | 14 s | 9.8 s | 6.86 s | Level 9 |
| Slime Trap | 10 s | 7 s | 4.9 s | 3.43 s | Level 7 |
| Ceiling Hook | 5 s | 3.5 s | 2.45 s | 1.71 s | Level 5 |
| Shade Cloak | 30 s | 21 s | 14.7 s | 10.29 s | Level 10 |
| Stasis Mine | 5 s | 3.5 s | 2.45 s | 1.71 s | Level 5 |
| Music Box Decoy | 20 s | 14 s | 9.8 s | 6.86 s | Level 9 |

## Yield
Each yield level adds one item to each purchase without raising the price. It also adds one item to each robot's production run. There's no limit. See [Buying and making gear](Buying-and-Making-Gear.md).
