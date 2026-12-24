# Buying and making gear

> **Spoilers:** this page explains how everything works.

You can **buy** unlocked gear with credits, or have a robot **make** it for free. Since version 0.5.1, robots don't sell gear. Only `CRD STORE` does.

**[Passive upgrades](Wearable-Gear.md) aren't bought or made.** Once researched, they work for the whole crew for good, so the store and the bench menu only list them as *permanent*.

## Buying
1. Type `CRD STORE` on the ship's terminal. It works anywhere.
2. Type `CRD STORE <name> <amount>`. You can order 1 to 10 at a time. If you leave out the amount, you order 1.
3. Type `CONFIRM` or `DENY`. You can shorten either one, even to its first letter.
4. Your order comes by dropship once you've landed on a moon.

The host's game checks the price and your credits again. If the price has changed, or you can't afford it, nothing is bought.

**From the game's own store too (since 0.11.0).** Unlocked gear is also listed on the game's `STORE` page, under its own items, marked *(Company R&D)*. Type `BUY <name> <amount>` or just the name, as with the game's items, and you get the same order page as `CRD STORE`. If the game (or another mod) has an item or word that starts the same way, the game's wins: use `CRD STORE` then. For example, `COMPANY KNIFE` on its own goes to the Company moon, but `BUY COMPANY KNIFE` orders the knife.

### Prices
| Gear | Base price (credits) | Kind |
|---|---|---|
| Ceiling Hook | 80 | Usable |
| Flare Pack | 20 | Usable |
| LIDAR Pulse | 40 | Usable |
| Music Box Decoy | 90 | Usable |
| Recall Beacon | 70 | Usable |
| Relay Beacon | 90 | Usable |
| Scare Horn | 45 | Usable |
| Shade Cloak | 120 | Usable |
| Slime Trap | 60 | Usable |
| Specimen Jar | 60 | Usable |
| Spore Bomb | 70 | Usable |
| Stasis Mine | 90 | Usable |
| Stim Shot | 30 | Usable |
| Trap Jammer | 60 | Usable |
| Arc Rifle | 200 | Weapon |
| Breaching Hammer | 80 | Weapon |
| Company Shotgun | 666 | Weapon |
| Frag Grenade | 40 | Weapon |
| Freeze Ray | 220 | Weapon |
| Company Knife | 65 | Weapon |
| Portable Mine | 50 | Weapon |
| Shotgun Shells | 20 | Weapon |
| Shrink Ray | 220 | Weapon |
| Turret SMG | 150 | Weapon |

These are the prices at duration level 0. Only **duration** upgrades change the price:

**price = base price x (1 + 0.5 x duration level) x `PriceMultiplier`**

- If the host has changed `DurationGain`, multiply the duration level by it first. See [Settings](Settings.md).
- The final price is rounded to whole credits.
- Weapons have no duration path, so upgrades never change their price.

**Example:** a Recall Beacon costs 70 credits at first, 105 at duration level 1 and 140 at level 2.

### The dropship
- Orders for this mod's gear travel with the game's own orders. If you've only ordered this mod's gear, the dropship still comes.
- In that case, it takes about 20 seconds for the crew's first order, or about 40 seconds for later ones. The ship has to be landed for the timer to run.
- At the Company, the dropship opens by itself. On other moons, you have to open it.
- **Anything left on the dropship when it leaves is lost**, and you don't get a refund.
- Getting fired cancels orders that haven't arrived.
- New orders are only saved in orbit, at the same time as your credits.

### Kits from older saves
In version 0.5.5 and earlier, passive upgrades were bought as **kits**. One you still have works as before until that upgrade is researched, then it tells you the crew doesn't need it. See [Passive upgrades](Wearable-Gear.md).

## Buying scrap
Since 0.10.0, `CRD SCRAP` on the terminal sells scrap, so you can research what you can't find.
1. Type `CRD SCRAP` for the list, then `CRD SCRAP <name> <amount>` (1 to 10), then `CONFIRM` or `DENY`.
2. **It comes by dropship the next time you land at the Company.** Ordered anywhere else, it waits for the Company.
3. Each piece has a normal value for that scrap, as if you'd found it.

**Price:** 10 times the scrap's highest normal value (`[Scrap store] PriceTimes`), so selling it back is never worth it.

**Which scrap is listed** is the host's `[Scrap store] Listed` setting:
| Listed | Sells |
|---|---|
| `PickedUp` (default) | Scrap anyone in this save has held |
| `Sold` | Scrap that's been sold to the Company |
| `Researched` | Scrap a robot has researched |
| `SoldOrResearched` | Either of those |
| `All` | Every scrap in the game, modded scrap too |
| `Off` | Nothing |

The [Broken robot](Item-Broken-robot.md) is never sold, because it repairs into a research robot. Getting fired cancels scrap orders that haven't arrived, like gear orders.

## Making
1. Go to an idle robot's bench with nothing in your hands.
2. Press **E** and choose the gear. The robot is now busy.
3. The finished gear appears on the bench on the deadline day. If you start on the deadline day, it's ready on the next one.
4. Look at the package and press **E** to take one. A bench can hold more than one kind of gear, but only offers one kind at a time.

- **How many:** one for each player in the lobby. This is counted when the gear is finished. (Before 0.20.3 the yield path added one per level; it's the price path now and lowers the store price instead.)
- The robot makes another batch every quota until you stop it. Stopping cancels the current batch, but keeps any gear already on the bench.
- Finished gear stays on the bench until someone takes it.
- Usable gear and weapons appear at your feet. The Company Shotgun comes loaded; more shells are the Shotgun Shells research.
- Robots don't make passive upgrades. One left on a bench from an older save is cleared off when someone tries to take it.

## Do upgrades change gear you already have?
| Kind | What happens |
|---|---|
| Passive upgrades | Each level applies to the whole crew as soon as it's confirmed at the robot |
| Usable gear: effect and cooldown | It uses your current research each time |
| Usable gear: number of uses | This is set when it's first used. Later upgrades don't add uses to that item. |
| Battery guns | They use your current research for each shot |
| Frag Grenades | They use your current research when they explode |
| Vanilla items | Every normal copy is upgraded. See [Upgrading vanilla items](Upgrading-Vanilla-Items.md). |
