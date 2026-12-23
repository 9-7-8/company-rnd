# Messages and tips

> **Spoilers:** this page explains how everything works.

This page explains the mod's messages and what to do about them. The real messages use your own names, items and numbers instead of the words in brackets. [Keys and prompts](Keys-and-Prompts.md) covers prompts, bench menus and short labels.

Every tip pops up under the header **Company R&D**. Tips about one item start with that item's name, such as *Recall Beacon: Recharging: 4 s.*

**A message might not appear every time.** The mod skips a notice if it's exactly the same as the last one it showed, and other tips can replace it.

## Research
| Message | Why it appears, and what to do |
|---|---|
| *Research this!* *This can be used for* (projects) | You picked up scrap at the Company: these are the projects it can still start (two, then how many more). With `PickupTipProjects` off: *This can be researched.* `PickupTip` off: no tip. See [Getting started](Getting-Started.md). |
| (Robot) *started researching...* | Someone started this project. Look at the scrap to check or change it before the ship leaves. |
| (Robot) *will research...* | Someone switched the project. Check it's the one you want. |
| (Robot) *stopped researching and returned...* | Someone took back the item and cancelled its research. They should have the item, or it should be on the bench. |
| (Robot) *finished its research! Walk up to it at the Company to see the result.* | A research is finished, and waits at its robot. Walk up to it at the Company and press **E** to confirm it. Nothing changes until then. |
| (Robot) *has finished research. Walk up to it and confirm...* | The ship landed at the Company, and a finished research is waiting at that robot. Walk up to it and press **E**. |
| (Robot) *finished!* (gear) *is unlocked* | You can now buy the gear, have a robot make it or upgrade it. See [Buying and making gear](Buying-and-Making-Gear.md). If this is the second time it's been unlocked, that piece was wasted. |
| (gear) *is researched: ... for the whole crew, for the rest of the game* | A passive upgrade is unlocked. It works for everyone now. |
| *effect is now level...* or *is now level ... for the whole crew, for good* | This effect step is finished. Passive upgrades and usable gear use the new level straight away. |
| *now lasts...* or *now has...* | This duration step is finished. Use an item that hasn't been used yet. Vanilla items use the new level straight away. **For vanilla items, this message can give the wrong time,** because it uses moons and quotas. Check the bench or [item page](All-Items.md) instead. |
| *now comes (number) at a time* | This yield step is finished. Your next purchase uses the new amount. The next robot batch to finish gets the extra too. |
| *now gets (number) shots per charge* | This step is finished. Battery guns use less charge for their next shot. |
| *now recharges in...* | This cooldown step is finished. Usable gear uses the new time the next time you use it. **For vanilla items, this time isn't right,** so check the bench or item page instead. |
| *(number)/(number) samples toward...* | That piece counted, but the step needs more. Use any item that the gear accepts. For vanilla duration, the next level described here can be wrong too, so check the bench. |
| (Robot) *repaired the broken robot! Meet...* | You have a new robot at the Company. See [Robots](Robots.md). |

### What a project says it'll change
When you look at scrap on a bench, the project shows what it does **now**, then what it'll do **after** the step. Some projects show something else:
- For robot repair, it says the Broken robot becomes a new research robot. For an unlock, it says what the gear does.
- *(number)/(number) copies so far* shows how many pieces you've used for this step. "Copies" means any accepted items, so they don't have to be the same.
- *after (number) steps* means one step won't change the number it shows. With a low Gain, you need more steps to see a difference. A change might still be too small for the bench to show.
- *(a very small step)* means nothing it can show changes in the next 49 steps it checks. Other limits or numbers on the [item page](All-Items.md) might still matter.
- It can show uses, shells, shots, waiting times, how long an effect lasts, how much you get, or how much longer or faster something is. The item page explains these numbers.
- If the mod can't show a number, it might just show the level, such as *level 2*.

Project names say *unlock*, *stronger*, *lasts longer*, *more uses*, *more at a time*, *recharges faster*, *faster*, *holds more shells*, *more damage* or *more shots per charge*. A Broken robot's project says it's for repairing the robot. Some messages use *improve* followed by the path's name, or just *repair*. **Shrink Ray and Freeze Ray effect projects say "more damage", but they don't do more damage.** Their item pages show what really improves.

## Making, taking and turning on gear
| Message | Why it appears, and what to do |
|---|---|
| (Robot) *is making (gear): (number) ready on the deadline day.* | A batch has started. The amount depends on the players and yield when it finishes, so it can change. If you start it on a deadline day, it's ready on the **next** one. |
| (Robot) *made (number) (gear). They're on its bench.* | Go to the Company to take them. The robot starts another batch unless someone stops it. |
| *You took (gear)...* | The host let you take it. Look for the item at your feet. If the host can't recognise you, an item can appear in the ship instead. The time at the end of the message doesn't make sense for every item, such as weapons, so check the item page. |
| (gear) *is permanent for the whole crew now. Nothing to take.* | Passive gear a robot made in an older save. Researched passive upgrades work for everyone, so it's cleared off the bench. |
| *Researched upgrades are permanent for the whole crew now. You don't need the kit.* | A kit from an older save, for an upgrade the crew has researched. You keep it, but it isn't needed. |
| *You already have this... Keep the kit for later.* | A kit from an older save wouldn't make your effect stronger or last longer, so it isn't used up. |
| *The host has turned this item off.* | Ask the host to turn it on if the crew wants to use it. See [Settings](Settings.md). |

## Buying and deliveries
| Message | Why it appears, and what to do |
|---|---|
| *Nothing for sale yet...* | Unlock some gear first, at a bench. |
| *You can order 1 to 10 at a time.* | Choose an amount from 1 to 10. You can place more than one order. |
| *Nothing for sale matches...* | Type `CRD STORE` and check the gear's name. It needs to be unlocked and turned on. |
| *Which one?* | More than one name matches. Type more of the name. |
| *You can't afford that...* | Choose a smaller amount, or get more credits. |
| *Order (number) x (gear)? ... Please CONFIRM or DENY.* | Check the price, what the gear does and how many items you'll get. Type `CONFIRM` to buy it, or `DENY` to cancel. |
| *Order cancelled.* | You denied the order, so you haven't paid for it. |
| *Order sent...* | The request has been sent to the host. **Wait for a notice that says it was ordered.** You haven't paid for it until the host's game accepts it. |
| *No scrap for sale matches...* | `CRD SCRAP` found nothing by that name in its list. Type `CRD SCRAP` for the list. |
| *Ordered (number) x (gear)...* | You've paid. Land on a moon and wait for the dropship. |
| *the price has changed...* or *not enough credits...* | Something changed before the host accepted your order, so nothing was bought. Check the store and order again. |
| *The dropship left with (number) Company R&D item(s)...* | Nobody took those items in time. They're lost, and you can't get a refund. Open the dropship and collect everything next time. |

The store also says passive upgrades aren't sold, and lists the ones the crew has researched. *Without your upgrades* means a (stock) item. See [Buying and making gear](Buying-and-Making-Gear.md) for prices and deliveries.

## Usable gear and weapons
| Message | Why it appears, and what to do |
|---|---|
| *Recharging: (number) s.* | Wait for the battery bar to fill. Charging usable gear doesn't help. |
| *Battery empty. Charge it on the ship.* | This battery gun hasn't got enough charge for another shot. Use the ship's charger. This can appear when there's still a little charge left. |
| *Spot marked...* | Your [Relay Beacon](Item-Relay-Beacon.md) has marked this spot. Wait before you use it again, and don't use the same beacon on another moon. |
| *Enemies can't see you for (number) s.* | Your [Shade Cloak](Item-Shade-Cloak.md) is working on four sight checks. Enemies can still find you in other ways. The message rounds the time, so use the effects list. |
| *Used up.* | You've used its last use, so the item is gone. |
| *Nothing in reach to hook onto.* | There was nothing for the [Ceiling Hook](Item-Ceiling-Hook.md) to hook onto. **You still lost a use,** so look at a closer surface next time. |
| *The lock gives way.* | Your [Breaching Hammer](Item-Breaching-Hammer.md) unlocked a door. Now open it in the usual way. |

## Specimens
A failed try doesn't use up one of the jar's uses. You can try again after 0.5 seconds.

| Message | Why it appears, and what to do |
|---|---|
| *Nothing close enough to catch.* | Get closer, and point the jar at the creature. |
| *The jar doesn't know what that is.* | The **closest** creature isn't on the jar's list. If you want another one, move so it's the closest. See [Specimens](Specimens.md). |
| *The host has turned this specimen off.* | Ask the host to turn it on, or use a different creature. See [Settings](Settings.md). |
| *Samples have to come from a living one.* | Find the same kind of big creature, but alive. |
| *You already took a sample from this one.* | Find another one. You also see this if someone else in the crew took the sample. |
| *It's too lively...* | Stun, shrink or kill this small creature, or use a jar at effect level 3 or above. |
| *Caught a (creature)!* | The specimen is at the feet of the player who used the jar. |
| *Got a (tissue sample)!* | The sample is at that player's feet. **The creature is still there,** so be careful. |

## Packing up a trap
*Switch it off first* and *Portable Mines can't be packed up* can appear as prompts, or as messages from the host. If the trap switched back on while you were packing it up, the host can refuse. See [The Company base](The-Company-Base.md).

## Information pages on the terminal
| Message | Why it appears, and what to do |
|---|---|
| *Nothing made and waiting yet.* | There's no finished gear on a bench. Have a robot make some, or wait for the deadline day. |
| *Research and making are started at a bench...* | These pages only show information. Go to the Company to start a job. |
| *done this quota's deadline day*, or *in (number) deadline days* | This shows when a project is due, using the number of quotas you've met. **On a deadline day, a new project can say "in 2 deadline days",** because today is counted too. It's due on the next quota's deadline day. |
| *Nothing yet. Bring scrap to a research bench.* | You haven't unlocked or upgraded anything. |
| *(upgraded)* | This vanilla item has at least one upgrade. The line below says what its upgrades do now. |
| *(number) ready, free* | That many are waiting on benches. You can take them for free. |
| *Nothing discovered yet.* | Put some scrap on a bench. You can take it straight back, and it still counts. |
| *(number) more to discover...* | Some items on recipes haven't been put on a bench in this save. The game says to **hold** one at a bench, but you need to **place** it. Then you can take it back. |
| *You've found them all.* | You've discovered everything named in a recipe. Other scrap can still be added to the list later. |
| *not found on any moon's scrap list* | This item isn't in the normal scrap on your game's moons. That doesn't mean you can't get it, because it might be placed separately, dropped, sold or made. See its [item page](All-Items.md), if it has one, or [Scrap list](Scrap-List.md). |
| *a turret on a moon...* or *a landmine on a moon...* | Switch off this kind of trap, then pack it up to get its item. |
| *(number) undiscovered* | This moon has research scrap that hasn't been put on a bench in this save. |
| *No unlocked entry matches...* | Check the name on `CRD CODEX`. Without `Spoilers`, you can only read about robot repair and gear you've unlocked. |
| *(number)/(number) researched* on `CRD COLLECTION` | This really counts specimens and samples that have been **put on a bench**, even if you took them back. Creatures the host has turned off aren't counted. A complete collection gets an extra message, but not a reward. |
| `???` on `CRD COLLECTION` | You haven't put that kind of specimen or sample on a bench yet. Turn on `Spoilers` to see its name. |

The other lines on these pages list gear, its price and what it does, scrap and moons, or the page's commands. Percentages on `CRD MOONS` show each item's share of the moon's scrap. They aren't the chance of finding at least one. [Terminal commands](Terminal-Commands.md) explains every page.

## Settings descriptions
The settings file has its own explanations, including what each Gain setting changes. [Settings](Settings.md) explains them all. The mod can also add warnings to the log. They aren't shown in the game, so check [Problems and fixes](Problems-and-Fixes.md) if something isn't working.
