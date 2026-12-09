# Weapons

> **Spoilers:** this page explains how everything works.

There are ten weapons, and more with WiseWeapons or SCPWeapons installed (below). Once you've unlocked one, you can buy it or have a robot make it. See [Buying and making gear](Buying-and-Making-Gear.md).

**Item pages:** [Arc Rifle](Item-Arc-Rifle.md), [Breaching Hammer](Item-Breaching-Hammer.md), [Company Shotgun](Item-Company-Shotgun.md), [Frag Grenade](Item-Frag-Grenade.md), [Freeze Ray](Item-Freeze-Ray.md), [Company Knife](Item-Company-Knife.md), [Portable Mine](Item-Portable-Mine.md), [Shotgun Shells](Item-Shotgun-Shells.md), [Shrink Ray](Item-Shrink-Ray.md), [Turret SMG](Item-Turret-SMG.md).

## Recipes
| Weapon | Items | Tag | Base price | Needs first | Paths |
|---|---|---|---|---|---|
| Breaching Hammer | Large axle, Big bolt | `metal` | 80 | - | Yield |
| Portable Mine | Easter egg, Disarmed landmine | `explosive` | 50 | - | Yield |
| Frag Grenade | Easter egg | `explosive` | 40 | Portable Mine | Effect, Yield |
| Company Shotgun | Shotgun, Ammo | - | 666 | - | Yield |
| Company Knife | Kitchen knife, Cookie pan | `blade` | 65 | - | Yield |
| Shotgun Shells | Ammo | `explosive` | 20 | Company Shotgun | Yield |
| Turret SMG | Shotgun, Disarmed turret | `electronic` | 150 | - | Cooldown |
| Arc Rifle | Apparatus | - | 200 | - | Effect, Cooldown |
| Shrink Ray | Apparatus, Magnifying glass | `optics` | 220 | Arc Rifle | Effect, Cooldown |
| Freeze Ray | Apparatus, Chemical jug | `chemical` | 220 | Arc Rifle | Effect, Cooldown |

The Apparatus, Shotgun and Kitchen knife are never used as the closest match for modded scrap. Modded scrap with the right tag can still be used for these weapons. See [Other mods](Other-Mods.md).

## How weapon prices are worked out
A weapon's price comes from how much damage it does a second (its damage per hit, divided by the seconds between hits). Two weapons set the scale: the Shovel (1 damage every 0.78 s, $30) and Buyable Shotgun Plus's shotgun (5 damage every 0.35 s, $666, or the price in its own settings file if you changed it). The price is the curve through both, so a weapon that does twice the damage a second costs more than twice as much. Things that get used up (shells, grenades) cost the shells' price per point of damage ($20 for 5 damage) times their damage. Every price is at least $5, and `PriceMultiplier` applies on top.

| Weapon | Damage | Seconds between hits | Price |
|---|---|---|---|
| Shovel (for scale) | 1 | 0.78 | 30 |
| Company Shotgun | 5 (close up) | 0.35 | 666 |
| Company Knife (the game's Kitchen knife) | 1 | 0.43 | 65 |
| Shotgun Shells | 5 | used up | 20 |
| Crowbar, Metal Pipe, Wooden Axe (WiseWeapons) | 1 | 0.78 | 30 |
| Hand Grenade (WiseWeapons) | 6 | used up | 24 |
| Chef's Knife (SCPWeapons) | 1 | 0.43 | 65 |
| Invincible Katana (SCPWeapons) | 0.1 on average | 0.78 | 5 |

## Weapons from other mods
If **WiseWeapons** is installed, its Crowbar, Metal Pipe, Wooden Axe and Hand Grenade become research projects too. If **SCPWeapons** is installed, so do its Chef's Knife and Invincible Katana. They're only added when their items are in the game, and they're research projects without pages of their own here. WiseWeapons' melee weapons are researched with `metal` scrap, the knives and the katana with `blade` scrap, and the Hand Grenade with `explosive` scrap. Once researched, CRD STORE sells them with no limit, like the rest.

## Breaching Hammer
- Its hit strength is 2. A Shovel without upgrades has a hit strength of 1.
- Shovel upgrades don't change it, so a Shovel at effect level 3 or above hits harder.
- If your swing reaches a locked door, the door unlocks. It checks up to 2.2 m ahead of you.
- Its item weight is at least 1.12, where 1 is weightless. The mod doesn't change how fast it swings.

## Portable Mine
Throw it like a Stun grenade. When its timer ends, it doesn't explode. It becomes a landmine instead.

**Where it goes:**
- If it's more than 2 m from you (ignoring height), the mine appears where it landed.
- If it's closer, or still in your hands, the mine appears 2.5 m ahead of you. If there's a wall in the way, it appears closer, but always at least 1.3 m away.

**When it arms:**
1. It stays off for at least 1 second.
2. It then waits until every living player is at least 1.6 m away.
3. After waiting up to 10 seconds, it arms **even if someone is still next to it**.

An enemy within 1.3 m sets it off. Players can set it off too, like any landmine. A Trap Jammer can switch it off for a while. You can't pack it up.

## Frag Grenade
It explodes instead of flashing. The explosion can affect enemies and players, **including you**. *L* is the effect level.

| | Formula | L1 | L2 | L3 |
|---|---|---|---|---|
| Kill radius | 2 + 0.5L m | 2.5 m | 3 m | 3.5 m |
| Damage radius | 5 + L m | 6 m | 7 m | 8 m |
| Non-lethal damage | 40 + 10L | 50 | 60 | 70 |

These numbers are given to the game's own explosion function. The game decides exactly what happens to each target. There's no effect limit.

## Company Shotgun
You get the game's Shotgun and two Ammo. Each yield level adds another set to each purchase. Your Shotgun upgrades apply to it. See [Upgrading vanilla items](Upgrading-Vanilla-Items.md).

## Battery guns
These four guns use battery charge and don't have a limited number of uses. Recharge them on the ship's charger. They don't have duration or yield paths.

| Gun | Wait between shots | Range |
|---|---|---|
| Turret SMG | 0.15 s | 30 m |
| Arc Rifle | 0.8 s | 25 m |
| Shrink Ray | 1 s | 25 m |
| Freeze Ray | 0.8 s | 25 m |

Each shot picks the closest living enemy along your aim. Your aim is 0.3 m wide on each side, and walls block it.

Cooldown upgrades don't make these guns shoot faster. Instead, each level makes a shot use 25% less battery. There's no limit. This table shows how many shots you get from a full charge (0.5.3 or later; see each gun's page):

| Gun | Battery used per shot at level 0 | Level 0 | Level 1 | Level 2 | Level 3 | Level 4 | Level 5 |
|---|---|---|---|---|---|---|---|
| Turret SMG | 4% | 25 | 33 | 44 | 59 | 79 | 105 |
| Arc Rifle | 12% | 8 | 11 | 14 | 19 | 26 | 35 |
| Shrink Ray | 20% | 5 | 6 | 8 | 11 | 15 | 21 |
| Freeze Ray | 15% | 6 | 8 | 11 | 15 | 21 | 28 |

Small rounding differences in the battery charge could cost you the last shot.

### Turret SMG
Each hit does 1 damage and stuns for 0.5 seconds. You can't upgrade its damage. Its model is copied from the game's turret. It can look see-through or sit at an odd angle.

### Arc Rifle
| | Formula | L1 | L2 | L3 |
|---|---|---|---|---|
| Damage | 1 + L | 2 | 3 | 4 |
| Stun | 1.5 + 0.5L s | 2 s | 2.5 s | 3 s |

This is the only battery gun whose effect path increases its **damage**. There's no limit.

### Shrink Ray
It shrinks an enemy to half size for **15 + 10L seconds**. That's 25 seconds at L1, 35 at L2 and 45 at L3. While it's shrunk, the mod limits its speed to 2.5 in the game's own speed units. Small creatures from the list on [Specimens](Specimens.md) can be caught while they're shrunk.

If you hit a shrunk enemy again, its timer **starts again**. The times aren't added together. There's no effect limit.

### Freeze Ray
| | Formula | L1 | L2 | L3 | L4 |
|---|---|---|---|---|---|
| Hits needed to freeze | 5 - L, but at least 2 | 4 | 3 | 2 | 2 |
| Freeze lasts | 2 + L s | 3 s | 4 s | 5 s | 6 s |

- **Chill:** each hit before the freeze chills the enemy for 6 seconds, and turns it bluer. The enemy loses 20% of its speed for each hit. This is based on its speed when the chill began. The slow never sets a speed limit below 0.5, in the game's own units.
- **Keep hitting it:** each hit starts the 6 seconds again. If they run out, the hit count starts again too.
- **Freeze:** the last hit you need stuns it.
- **Double damage:** while it's frozen, hits that use the game's normal enemy-hit function do double damage. Damage that doesn't use that function isn't doubled.

From L3, it always takes two hits, but the freeze keeps getting longer. There's no effect limit.
