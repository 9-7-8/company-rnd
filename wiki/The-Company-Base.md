# The Company base

> **Spoilers:** this page explains how everything works.

**Item pages:** [Disarmed landmine](Item-Disarmed-landmine.md), [Disarmed turret](Item-Disarmed-turret.md).

## Storage
Items you leave outside the ship at the Company are there again on your next visit.

- The host's game saves where each item is, which way it's turned, its scrap value and its battery charge. It also saves anything that item normally saves about itself, such as its uses left.
- **In 0.5.3 and later,** it makes the list when the ship leaves, and saves it in orbit when the game saves the ship's items. If you quit or crash during a visit, they should go back to the last save in orbit. **In 0.5.2, a crash could lose everything stored there, and quitting during a visit could lose or double items.** See [What you keep and lose](What-You-Keep-and-Lose.md).
- The items come back about 1.5 seconds after the Company's map loads. They appear 10 cm above where they were, then drop onto the floor or shelf below.
- Anything in the ship, or that someone is carrying, isn't included.
- If an item isn't in the game any more, such as after removing its mod, it doesn't come back. It's also removed from storage.
- By default, stored items are kept if you get fired. `KeepScrap` in [Settings](Settings.md) controls this.

This only works at the Company. On other moons, the game's normal rules apply.

## Ship furniture
While you're landed at the Company, you can use build mode (**B**) to place ship furniture outside. You need to be within 80 m of the ship.

- Furniture you place outside stays at the Company. Everywhere else, it's hidden, makes no light or sound, and can't be bumped into.
- To use it somewhere else, move it back into the ship or store it.
- You can't place furniture outside on other moons, or while the ship is leaving.

Robot stations move in a different way. See [Robots](Robots.md).

## Deliveries
At the Company, the dropship opens by itself once it has landed, unless it's delivering a vehicle. On other moons, you open it as usual. **Anything from this mod that's still on board when it leaves is lost, even at the Company.** See [Buying and making gear](Buying-and-Making-Gear.md).

## Packing up turrets and landmines
On other moons, you can turn turrets and landmines into scrap and bring them back. This doesn't work at the Company.

1. **Switch it off.** Use a Trap Jammer, or type its code on the ship's terminal. [Usable gear](Usable-Gear.md) explains the Trap Jammer.
2. **Look at it from within 3 m.** There can't be anything in the way. Something else you can interact with can also block the prompt.
3. **Hold your interact key for 1.5 seconds.** This is **E** unless you've changed it. If you let go or look at a different trap, you have to start again.
4. The trap disappears and the item takes its place. You have to wait 1.5 seconds before you can pack up another one.

| Trap | Item | Value | Item weight | Used for |
|---|---|---|---|---|
| Turret | Disarmed turret | 40-80 | 1.5 | Turret SMG |
| Landmine | Disarmed landmine | 20-45 | 1.2 | Portable Mine, and Frag Grenade once you've unlocked Portable Mine |

Both are conductive metal and need both hands. Their values are random and include both ends of the range. The game's scrap multiplier doesn't change them. You can sell them instead of researching them. *Item weight* is the game's own weight number, where 1 is weightless.

- The host's game checks that the trap is still off, and that you're alive and within 5 m of it.
- If two players pack up the same trap, only the first one works.
- You can't pack up Portable Mines, or landmines that have exploded.
- Some traps could be part of one object that holds several turrets or landmines. You can't pack those up.
- The host can turn this off for turrets, landmines or both. If you already have one of the items, you can still research it. See [Settings](Settings.md).

See [Weapons](Weapons.md) for what they make.
