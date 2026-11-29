# Upgrading vanilla items

> **Spoilers:** this page explains how everything works.

You can upgrade 16 of the game's own items, and you don't need to unlock them first. Put the item itself on a bench, or use scrap from its recipe. Upgrades apply to every normal copy the crew has or finds.

**Item pages:** [Boombox](Item-Boombox.md), [Extension ladder](Item-Extension-ladder.md), [Flashlight](Item-Flashlight.md), [Jetpack](Item-Jetpack.md), [Kitchen knife](Item-Kitchen-knife.md), [Lockpicker](Item-Lockpicker.md), [Pro-flashlight](Item-Pro-flashlight.md), [Radar-booster](Item-Radar-booster.md), [Shotgun](Item-Shotgun.md), [Shovel](Item-Shovel.md), [Spray paint](Item-Spray-paint.md), [Stun grenade](Item-Stun-grenade.md), [TZP-Inhalant](Item-TZP-Inhalant.md), [Walkie-talkie](Item-Walkie-talkie.md), [Weed killer](Item-Weed-killer.md), [Zap gun](Item-Zap-gun.md).

## Recipes
A tag means any item with that tag. [Scrap list](Scrap-List.md) shows which vanilla items have each one. The last column shows which upgrade paths each item has.

| Item | Use the item itself, or | Tag | Paths |
|---|---|---|---|
| Shovel | Dust pan, Garbage lid, Stop sign, Yield sign | `digging` | Effect, Cooldown |
| Kitchen knife | Teeth, Egg beater, Cookie pan, Bone | `blade` | Effect, Cooldown |
| Flashlight | Fancy lamp | `lighting` | Effect, Duration |
| Pro-flashlight | Laser pointer, Magnifying glass | `lighting` | Effect, Duration |
| Walkie-talkie | Old phone, Ear, Tongue | `speech` | Effect, Duration |
| Boombox | Bell, Airhorn, Clown horn, Cash register, Zed Dog | `music` | Duration |
| Jetpack | V-type engine, Hairdryer, Toy train, Cracked jetpack thruster | `engine` | Effect, Duration |
| Extension ladder | Large axle, Metal sheet, Knee, Foot | `climbing` | Duration |
| Lockpicker | Toy cube, Gift, Hand, Big bolt | `lock` | Cooldown |
| TZP-Inhalant | Pill bottle, Perfume bottle, Candy, Red soda, Heart | `medicine` | Duration |
| Radar-booster | Clock, Control pad, Remote, Magic 7 ball, Steering wheel | `signal` | Cooldown |
| Spray paint | Painting, Brush, Toothpaste | `paint` | Duration |
| Weed killer | Bottles, Chemical jug, Mug, Plastic cup, Tea kettle | `garden` | Duration |
| Stun grenade | Homemade flashbang, Soccer ball, Easter egg, Egg | `thrown` | Effect |
| Zap gun | Hive, Gold bar, Golden cup, Ring, Toy robot | `precious` | Effect, Duration |
| Shotgun | Homemade flashbang, Ribcage | `gun` | Effect, Duration, Cooldown |

[Research](Research.md) shows what each step costs. None of these paths has a limit.

## The formulas
Effect starts at level 1, and duration and cooldown start at level 0. At those levels, an item works as it does in vanilla.

| Path | Formula | Level 1 | Level 2 | Level 3 | Level 4 | Level 5 |
|---|---|---|---|---|---|---|
| Effect, as a percentage | 100% + 25% for each level above 1 | 100% | 125% | 150% | 175% | 200% |
| Effect, as extra damage | +1 for each level above 1 | +0 | +1 | +2 | +3 | +4 |
| Duration | 1 + 0.5 x level | 1.5x | 2x | 2.5x | 3x | 3.5x |
| Cooldown | Time x 0.8^level | 20% less | 36% less | 48.8% less | 59% less | 67.2% less |

## What each upgrade does
| Item | Effect | Duration | Cooldown |
|---|---|---|---|
| Shovel | Hit strength equals its level: 1, 2, 3 and so on | - | Shorter waits while raising it for a swing |
| Kitchen knife | +1 damage for each level above 1 | - | It can deal damage again sooner (0.43 s between hits in vanilla) |
| Flashlight | Brighter, with a longer range | Longer battery life | - |
| Pro-flashlight | Brighter, with a longer range | Longer battery life | - |
| Walkie-talkie | Picks up voices from further away | Longer battery life | - |
| Boombox | - | Longer battery life | - |
| Jetpack | More thrust | Longer battery life (the bench calls this fuel) | - |
| Extension ladder | - | Stays up longer | - |
| Lockpicker | - | - | Picks locks faster |
| TZP-Inhalant | - | Empties more slowly | - |
| Radar-booster | - | - | Its flash recharges faster |
| Spray paint | - | Empties more slowly | - |
| Weed killer | - | Empties more slowly | - |
| Stun grenade | Stuns more from level 2 (see below) | - | - |
| Zap gun | Shorter waits while scanning and locking on | Longer battery life | - |
| Shotgun | +1 damage for each level above 1 | Holds one more shell for each level | Shorter waits while reloading |

### Details
- **Stun grenade:** level 1 is the same as vanilla. From level 2, it also stuns living enemies within **12 + 2 x (level - 1)** m, for **5 + 1.5 x (level - 1)** seconds. At level 2, that's 14 m and 6.5 seconds. Only distance matters, so walls don't block this extra stun.
- **Shotgun shells:** it holds **2 + duration level** shells. There's no limit.
- **Shotgun damage:** only shots fired by players get the extra damage.
- **Zap gun:** its effect level shortens the waits, so it has no cooldown path. Each wait is divided by its effect percentage. At level 2, that means dividing by 1.25.
- **Shovel:** its upgrades don't change the Breaching Hammer. See [Weapons](Weapons.md).
- **Whole numbers:** damage and shells are always whole numbers. If the host's Gain settings give a fraction, it's rounded down. See [Settings](Settings.md).

## (Stock) copies
If the host turns on `BuyStockVersion`, `CRD STORE` also sells **(stock)** copies without your upgrades. Only items with a store price in the game get one. A copy costs that item's normal price, and `PriceMultiplier` doesn't change it.

There's one exception. Lockpicker upgrades apply to **every** lock that's being picked, so a (stock) Lockpicker is faster too.

Before you turn this on, read the warning in [Settings](Settings.md).
