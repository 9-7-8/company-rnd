# Buying and making gear

> **Spoilers:** this page explains how everything works.

You can **buy** unlocked gear with credits, or have a robot **make** it for free. Since version 0.5.1, robots don't sell gear. Only `CRD STORE` does.

## Buying
1. Type `CRD STORE` on the ship's terminal. It works anywhere.
2. Type `CRD STORE <name> <amount>`. You can order 1 to 10 at a time. If you leave out the amount, you order 1.
3. Type `CONFIRM` or `DENY`. You can shorten either one, even to its first letter.
4. Your order comes by dropship once you've landed on a moon.

The host's game checks the price and your credits again. If the price has changed, or you can't afford it, nothing is bought.

### Prices
| Gear | Base price (credits) | Kind |
|---|---|---|
| Featherfall | 40 | Wearable |
| Float Vest | 35 | Wearable |
| Fog Vision | 40 | Wearable |
| Headlamp | 35 | Wearable |
| Hoarding Exoskeleton | 70 | Wearable |
| Hushed Steps | 50 | Wearable |
| Low Profile | 70 | Wearable |
| Plating | 60 | Wearable |
| Wayfinder | 45 | Wearable |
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
| Company Shotgun | 250 | Weapon |
| Frag Grenade | 40 | Weapon |
| Freeze Ray | 220 | Weapon |
| Portable Mine | 50 | Weapon |
| Shrink Ray | 220 | Weapon |
| Turret SMG | 150 | Weapon |

These are the prices at duration level 0. Only **duration** upgrades change the price:

**price = base price x (1 + 0.5 x duration level) x `PriceMultiplier`**

- Wearable gear set to `Global` is also multiplied by `GlobalPriceMultiplier`. By default, that's the number of players. They're counted when the ship lands and when it goes into orbit, so the price stays the same in between.
- If the host has changed `DurationGain`, multiply the duration level by it first. See [Settings](Settings.md).
- The final price is rounded to whole credits.
- Weapons have no duration path, so upgrades never change their price.

**Example:** Plating costs 60 credits at first, 90 at duration level 1 and 120 at level 2.

### The dropship
- Orders for this mod's gear travel with the game's own orders. If you've only ordered this mod's gear, the dropship still comes.
- In that case, it takes about 20 seconds for the crew's first order, or about 40 seconds for later ones. The ship has to be landed for the timer to run.
- At the Company, the dropship opens by itself. On other moons, you have to open it.
- **Anything left on the dropship when it leaves is lost**, and you don't get a refund.
- Getting fired cancels orders that haven't arrived.
- New orders are only saved in orbit, at the same time as your credits.

### Kits
[Wearable gear](Wearable-Gear.md) you buy comes as a **kit**. Pick it up and left-click to turn the effect on.
- It uses the levels researched **when you use it**, not when you buy it.
- The mod won't let you waste one. If your current effect is at least as strong **and** lasts at least as long, you keep the kit.
- For `Global` gear, it checks the whole crew's effects.

## Making
1. Go to an idle robot's bench with nothing in your hands.
2. Press **E** and choose the gear. The robot is now busy.
3. The finished gear appears on the bench on the deadline day. If you start on the deadline day, it's ready on the next one.
4. Look at the package and press **E** to take one. A bench can hold more than one kind of gear, but only offers one kind at a time.

- **How many:** one for each player in the lobby, plus one for each yield level if the gear has a yield path. This is counted when the gear is finished.
- The robot makes another batch every quota until you stop it. Stopping cancels the current batch, but keeps any gear already on the bench.
- Finished gear stays on the bench until someone takes it.
- Usable gear and weapons appear at your feet. Each Company Shotgun comes with two shells.
- **Wearable gear turns on as soon as you take it.**

**Check before you take wearable gear.** If it's `Individual`, it always replaces the effect you have. Unlike kits, the mod doesn't check that the new one is better. If it's `Global`, the mod does check, and leaves the gear on the bench if it wouldn't help.

## Do upgrades change gear you already have?
| Kind | What happens |
|---|---|
| Wearable gear | An effect keeps the level and duration it had when you turned it on. Turn on a new one to get upgrades. |
| Usable gear: effect and cooldown | It uses your current research each time |
| Usable gear: number of uses | This is set when it's first used. Later upgrades don't add uses to that item. |
| Battery guns | They use your current research for each shot |
| Frag Grenades | They use your current research when they explode |
| Vanilla items | Every normal copy is upgraded. See [Upgrading vanilla items](Upgrading-Vanilla-Items.md). |
