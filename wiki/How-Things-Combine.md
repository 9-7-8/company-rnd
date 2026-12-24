# How things combine

> **Spoilers:** this page explains how everything works.

This page shows how effects and upgrades work together with the default settings. Each [item page](All-Items.md) has its own numbers.

## General rules
1. **The same passive upgrade doesn't stack.** Everyone has the researched level. If a kit from an older save is still running, the stronger of the two counts.
2. **Different effects can work together.** They only change the same number if this page says so.
3. **The limits and rounding on an item's page still apply.** Damage, shells, uses, items and quotas are whole numbers.
4. **Exact halves:** damage, prices, pieces, the Shrink Ray's time and the number of directions the LIDAR Pulse checks are rounded to the nearest whole number. An exact half goes to the nearest **even** number, so 67.5 becomes 68 and 112.5 becomes 112. Most numbers that come from Gain are rounded **down** instead.
5. **Upgrades for one item don't change another item,** unless both use the same item, such as the Shotgun and Company Shotgun.
6. **Text rounding doesn't change how something works.** For example, the bench rounds the Scare Horn's 2.25-second stun to 2.3 seconds.

Other mods can change the same numbers in a different order. This page doesn't cover that.

## Damage to you
| What you have | How the damage is worked out |
|---|---|
| [Plating](Item-Plating.md) | Damage x Plating's multiplier |
| [Featherfall](Item-Featherfall.md) | Fall damage x Featherfall's multiplier. It doesn't change other damage. |
| Both, when you fall | Damage x Featherfall x Plating, then it's **rounded once** and can't go below 0 |

**Example:** a 100-damage fall with both at effect level 1 does 100 x 0.6 x 0.85 = **51 damage**. Featherfall reduces the damage by 40% and Plating by 15%, but you don't add them to get 55%. At Featherfall effect level 5, you don't take any fall damage. Neither one stops something that kills you outright.

## Damage to enemies
| What you have | What happens |
|---|---|
| [Shovel](Item-Shovel.md) | Its effect level is its hit strength. It doesn't stack with the Breaching Hammer. |
| [Kitchen knife](Item-Kitchen-knife.md) | Its extra damage is added to its normal damage |
| [Shotgun](Item-Shotgun.md) | Its extra damage is added to each hit's damage. A Company Shotgun gets this too. |
| [Turret SMG](Item-Turret-SMG.md) | Always 1 damage, before any double damage |
| [Arc Rifle](Item-Arc-Rifle.md) | Its effect upgrades set its damage |
| [Freeze Ray](Item-Freeze-Ray.md) | While an enemy is frozen, hits that use the game's normal enemy-hit function do double damage. Any extra damage from the mod that's already in the hit is doubled too. |
| [Frag Grenade](Item-Frag-Grenade.md) or [Portable Mine](Item-Portable-Mine.md) | The game works out the explosion's damage. We haven't confirmed whether the Freeze Ray's double damage works on it. |

**Example:** an Arc Rifle at effect level 2 does 3 damage. A frozen enemy takes 6, before anything in the game that changes damage. Freezing the enemy again doesn't double the damage twice. Being chilled, or stunned by something else, doesn't give you double damage. The mod's notes say it works with the Shovel, Kitchen knife and guns, but we haven't confirmed how all the game's own weapons do their damage.

The [Breaching Hammer](Item-Breaching-Hammer.md)'s hit strength is always 2. Shovel upgrades don't change it.

## Being heard or seen
| What you have | What happens |
|---|---|
| [Hushed Steps](Item-Hushed-Steps.md) with any noise within 1.5 m | It multiplies the noise's range and loudness once. The mod only checks one nearby player, even if others have better Hushed Steps. |
| Hushed Steps with a [Scare Horn](Item-Scare-Horn.md) or [Music Box Decoy](Item-Music-Box-Decoy.md) | Both can make the noise quieter and reduce its range. The Scare Horn's stun doesn't change. |
| [Low Profile](Item-Low-Profile.md) | It multiplies the range of four sight checks. It doesn't change sound. |
| Low Profile with a [Shade Cloak](Item-Shade-Cloak.md) or [Spore Bomb](Item-Spore-Bomb.md) | The cloak or cloud hides you from those checks **at any distance**, so Low Profile doesn't add anything until it ends |
| Shade Cloak and Spore Bomb together | You're still hidden in the same way. Their times aren't added together. |
| Hushed Steps and Low Profile together | One works on sound and the other on sight. You don't multiply their numbers together. |

Enemies can still find you in other ways. Whether sound makes an enemy come after you depends on the game.

## Moving and carrying
| What you have | What happens |
|---|---|
| [Hoarding Exoskeleton](Item-Hoarding-Exoskeleton.md) | Feels like = 1 + (real carry weight - 1) x 0.85^level. This uses the game's own weight numbers, and only changes the weight you're carrying. |
| Exoskeleton and heavy or two-handed items | They feel lighter, but you still need both hands. Their real weight doesn't change. |
| More than one [Stim Shot](Item-Stim-Shot.md) | Their speed boosts **multiply**, and each ends at its own time. Two level 1 doses make you 1.15 x 1.15 = 1.3225 times as fast. |
| Stim Shot and Exoskeleton | One changes movement speed, and the other changes how heavy your items feel. The game works out how they affect your final speed. |
| [Ceiling Hook](Item-Ceiling-Hook.md) and Featherfall | The hook resets your falling speed while it pulls you. If you fall and take damage afterwards, Featherfall can reduce it. |
| [Jetpack](Item-Jetpack.md) upgrades and Featherfall | They work separately. Featherfall only helps if the game counts the damage as a fall, or as caused by gravity. |
| [Float Vest](Item-Float-Vest.md) and other gear | It works separately. None of the mod's other gear changes how fast you sink or lose air. |
| [Recall Beacon](Item-Recall-Beacon.md) and [Relay Beacon](Item-Relay-Beacon.md) | You can go to the ship, then return to your marked spot after the Relay Beacon's wait. Each beacon uses its own effect level to decide whether you keep your items. |

**Exoskeleton example:** if your carry weight is 2 and you have level 1, it feels like 1 + 1 x 0.85 = **1.85**. At level 2, it feels like about **1.72**.

## Light and sight
- [Headlamp](Item-Headlamp.md), [Flashlight](Item-Flashlight.md), [Pro-flashlight](Item-Pro-flashlight.md) and [Flare Pack](Item-Flare-Pack.md) upgrades are all separate. You can use more than one light at once. How bright they look together depends on the game.
- [Fog Vision](Item-Fog-Vision.md) multiplies the game's own fog distance. It's always worked out from the original number, so it doesn't build up each time it updates.
- [Wayfinder](Item-Wayfinder.md) and [LIDAR Pulse](Item-LIDAR-Pulse.md) don't change each other.

## Slowing, stunning and catching creatures
| What you use | What happens |
|---|---|
| [Slime Trap](Item-Slime-Trap.md), [Shrink Ray](Item-Shrink-Ray.md) and Freeze Ray chill | Each one only ever lowers an enemy's speed. They don't replace a lower limit with a higher one. |
| Freeze Ray hits | The chill slows an enemy by 20% of its starting speed **for each hit**. These are added together, not multiplied. The slow never sets a speed limit below 0.5. When a chill begins, it uses the speed the enemy has then. If something else has already slowed it, its starting speed can be lower. |
| Shrinking an enemy again | The timer starts again. The times aren't added together, and the enemy doesn't get smaller. |
| More than one stun | The mod asks the game to use each new stun, even just after another one. The game decides how long the enemy stays stunned. The mod doesn't add the times together. |
| A stun and a [Specimen Jar](Item-Specimen-Jar.md) | You can catch a small creature from the jar's list during any stun the game counts, including one from a [Scare Horn](Item-Scare-Horn.md), [Stasis Mine](Item-Stasis-Mine.md), upgraded [Stun grenade](Item-Stun-grenade.md), [Arc Rifle](Item-Arc-Rifle.md) or frozen enemy |
| A shrunk creature and a Specimen Jar | You can catch a small one from the list. You can't catch a big one. |

## Traps
- A [Trap Jammer](Item-Trap-Jammer.md) only starts a timer for traps that are **active** when you use it. It won't make a longer timer for a trap that's already off. When the first timer ends, that trap switches back on.
- If you use the ship's terminal to switch a jammed trap on or off, the jammer's timer still runs. When it ends, it tries to switch the trap on.
- The jammer also works on [Portable Mines](Item-Portable-Mine.md). **If a new mine hasn't armed yet, the jammer doesn't count it as active.** It can still arm while the jammer's effect is running.
- You can pack up turrets and landmines that have been switched off, but not Portable Mines.

## Vanilla items and similar gear
| Vanilla item | Similar gear | Do its upgrades change both? |
|---|---|---|
| [Shovel](Item-Shovel.md) | [Breaching Hammer](Item-Breaching-Hammer.md) | No |
| [Stun grenade](Item-Stun-grenade.md) | [Frag Grenade](Item-Frag-Grenade.md) and [Portable Mine](Item-Portable-Mine.md) | No |
| [Shotgun](Item-Shotgun.md) | [Company Shotgun](Item-Company-Shotgun.md) | **Yes,** because it gives you the same Shotgun |
| Shotgun | [Turret SMG](Item-Turret-SMG.md) | No |
| [Flashlight](Item-Flashlight.md) | [Pro-flashlight](Item-Pro-flashlight.md) or [Headlamp](Item-Headlamp.md) | No |
| [Zap gun](Item-Zap-gun.md) | The mod's battery guns | No |
| [TZP-Inhalant](Item-TZP-Inhalant.md) | [Stim Shot](Item-Stim-Shot.md) | No |
| [Lockpicker](Item-Lockpicker.md) | Breaching Hammer | No |
| Any upgraded item | Its (stock) version | No, except for Lockpicker speed and Shotgun shells. A (stock) Shotgun only exists if the game's store sells the Shotgun. |

## Upgrade paths
- **Duration and price:** each duration level adds 50% of the gear's **base** price. These are added together, not multiplied. `PriceMultiplier` then multiplies the total. It's rounded once at the end.
- **Price path:** one purchase is always one item, and each level makes it cheaper: half the price at level 1, a third at level 2, never under a third. A longer-lasting item's higher price is lowered by the same share. Robot batches give one for each player, whatever the price level.
- **Cooldown:** each usable gear level multiplies the wait by 0.7, but never below 1 second. Each vanilla cooldown level multiplies its time by 0.8. Each battery gun level multiplies the battery each shot uses by 0.75.
- **Vanilla duration:** each level adds 50% of the normal time. For the Shotgun, it adds one shell instead.
- **Duration and cooldown on usable gear:** duration gives you more uses, and cooldown makes the wait between them shorter. Neither one makes the effect itself last longer.
- **More than one of the same usable item:** each one has its own uses and wait, so you can use another while you wait for the first. If both have the same timed effect, its item page says what happens.
- **Gain and cost curves:** Gain changes how much a level does. The cost curve changes how many pieces its step needs. See [Settings](Settings.md).
