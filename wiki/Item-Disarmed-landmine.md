# Disarmed landmine

> **Spoilers:** this page explains how everything works.

## What it does
![Disarmed landmine, on the ground at the Company](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/disarmed-landmine.jpg)

*Taken in the game (v81) with an extra light. It uses the game's own model.*

It's a landmine you've packed up. You can use it to research the [Portable Mine](Item-Portable-Mine.md), and then the [Frag Grenade](Item-Frag-Grenade.md). You can sell it instead, or set it back down somewhere else. It can't explode while it's packed up.

## At a glance
|  | Default |
|---|---|
| Type | [Packed-up traps](The-Company-Base.md) |
| Value | 20 to 45 (random, and not changed by the game's multiplier) |
| Item weight (1 is weightless) | 1.2 |
| Needs both hands | Yes |
| Conductive metal | Yes |
| Upgrade paths | None |

## How to get it
1. Switch off a landmine with a [Trap Jammer](Item-Trap-Jammer.md), or its code on the ship's terminal.
2. Look at it from within 3 m, with nothing in the way.
3. Hold your interact key (**E** by default) for 1.5 seconds. The landmine is replaced by this item.

The host's game checks that the landmine is still off and hasn't exploded, and that you're alive and within 5 m. You can't do this at the Company, or with a Portable Mine. If one object holds more than one trap, you can't pack it up.

## What you can research it with
**You can't research or upgrade this item.** You find or collect it, then use it to research other things.

## What it researches into
| Makes | Why it works | Works for | Unlock first |
|---|---|---|---|
| [Portable Mine](Item-Portable-Mine.md) | Named in the recipe; tag `explosive`: "mine" is in its name | Unlock and yield | Nothing |
| [Frag Grenade](Item-Frag-Grenade.md) | Tag `explosive`: "mine" is in its name | Unlock and all its paths | [Portable Mine](Item-Portable-Mine.md) |
| [Shotgun Shells](Item-Shotgun-Shells.md) | Tag `explosive`: "mine" is in its name | Unlock and yield | [Company Shotgun](Item-Company-Shotgun.md) |

## Best moons
This isn't normal moon scrap, so there's no table for it. Find a landmine on a moon, switch it off and pack it up. These numbers don't cover where landmines appear.

These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out.

## How to use it
Carry it to a bench at the Company with both hands. Unlock Portable Mine before using one to unlock the Frag Grenade.

**Set it back down.** Hold it on a moon (not in the ship, not at the Company) and hold the interact key (`E`): the landmine goes down at your feet, facing where you look. It stays switched off for `SetDownDelay` seconds (default 10) so everyone can clear out, then switches on. Once it's on, monsters set it off as well as players (like a Portable Mine), so **watch your step.** Pack it up again later (switch it off first) and you get the same item back, worth the same.

## Upgrade paths
**This item has no upgrade paths.** *At a glance* shows its value and weight, and *What it researches into* shows what it's for.

## How it works with other things
- **[Trap Jammer](Item-Trap-Jammer.md):** it only switches traps off for a while. If the landmine switches back on before you finish, you can't pack it up. Move away before that happens.
- **[Portable Mine](Item-Portable-Mine.md):** you can't pack one up to get another Disarmed landmine.
- **[Hoarding Exoskeleton](Item-Hoarding-Exoskeleton.md):** it makes this feel lighter, but you still need both hands.

## Related pages
- [The Company base](The-Company-Base.md)
- [All items](All-Items.md)
- [Research](Research.md)
- [Scrap list](Scrap-List.md)
