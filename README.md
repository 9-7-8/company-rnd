# Company R&D

A BepInEx/Harmony mod for Lethal Company **v81** that turns the Company moon (Gordion) into a home base. Research robots stand at benches outside the ship; scrap handed to a bench researches gear that the game doesn't have, upgrades vanilla gear, or repairs broken robots into more robots. Research finishes on the next quota deadline day, so every Company visit is a checkpoint and specific scrap matters.

This README is for developers, modpack makers and reviewers: what the mod does, how it's built, every game method it patches, and how it has been tested.

- **Thunderstore page text:** [release/README.md](release/README.md) (the player-facing page, shipped in the package)
- **Thunderstore:** [9_7_8-CompanyRnD](https://thunderstore.io/c/lethal-company/p/9_7_8/CompanyRnD/)
- **Changelog:** [release/CHANGELOG.md](release/CHANGELOG.md)
- **Wiki (spoilers, every mechanic and item):** [wiki/Home.md](wiki/Home.md)
- **Design:** [TECH-TREE.md](TECH-TREE.md) (gear, tracks, specimens), [STYLEBOOK.md](STYLEBOOK.md) (interface)

| | |
|---|---|
| Version | 0.6.1 (`CompanyRnD.csproj`, `Plugin.Version`) |
| Plugin GUID | `nine78.companyrnd` |
| Config file | `BepInEx/config/nine78.companyrnd.cfg` |
| Hard dependencies | BepInExPack, [LethalLib](https://thunderstore.io/c/lethal-company/p/Evaisa/LethalLib/) (`evaisa.lethallib`) |
| Soft dependencies | [LethalConfig](https://thunderstore.io/c/lethal-company/p/AinaVT/LethalConfig/) (`ainavt.lc.lethalconfig`), [Store Sections](https://github.com/9-7-8/LC_StoreSections) (`nine78.storesections`, 0.2.0+; 0.3.0+ for the three weapon sections) |
| Who needs it | Everyone in the lobby, same version (items and network prefabs are registered) |
| Authority | Host-authoritative: the host's save, research and settings are what count |
| Status | Early development. Single-player tested only; no human multiplayer test yet (see [Testing](#testing)) |

## Contents
- [Design rules](#design-rules)
- [What the mod does](#what-the-mod-does)
- [Terminal commands](#terminal-commands)
- [Configuration](#configuration)
- [How it works](#how-it-works)
- [Patched game methods](#patched-game-methods)
- [Integrations and API for other mods](#integrations-and-api-for-other-mods)
- [Building](#building)
- [Testing](#testing)
- [Known limits and compatibility](#known-limits-and-compatibility)
- [Robot colours](#robot-colours)
- [Licence and credits](#licence-and-credits)

## Design rules
The owner's standing rules. Every change keeps to them.
- **Money buys gear, scrap buys progression (0.20.0).** Credits buy items; research needs found scrap. Nothing bought in a store can be researched (`Research/Bought.cs`), money scrap never counts, and ship upgrades are researched instead of bought. Details under "Research at the Company".
- **Nothing CRD makes is ever used up (0.20.7).** Her words: "no item made by crd should ever be used up to the point of being useless-- all items should either be reacharabale, or take ammo you buy from the store". Every limited-use item either recharges on the ship's charger or reloads from an ammo item bought on the STORE (`Items/Ammo.cs`). An empty item stays in your hand, usable again after a charge or a reload; nothing is despawned for running out. New gear must pick one of the two.
- **Keys research any started project (0.20.6).** A key found on a moon is a sample for every project with a level (`Research/KeyResearch.cs`).

## What the mod does

### Research at the Company
- **Stations:** each research robot has a station (robot + bench) on the ground outside the ship at the Company. A new save starts with one robot; new robots line up to the left. Stations are there from the start of the landing, not only after touchdown: the first robot's spot at the vanilla Company is built in (`Stations.BuiltInSpot`), so even a brand-new install or mod profile has it there on its first landing. Stations are moved like ship furniture: look at one empty-handed and press **B**, **R** rotates, **B** or click places; they snap into an even row.
- **Starting research:** hold a piece of scrap (or any item a recipe asks for, such as vanilla gear or a specimen), look at an idle bench and press **E** to put it down. Looking at the scrap on the bench shows which project it's going to and what that changes; if it can go to more than one, **R** switches the project until the ship leaves that day. **E** takes it back off the bench before you leave that day (cancel).
- **Timing:** research finishes on the next **100% buying day** (the quota deadline day: `TimeOfDay.daysUntilDeadline <= 0` and `timeUntilDeadline < totalTime`; the game leaves `daysUntilDeadline` at 0 after a new quota starts until the next day ends, so the day count alone would finish things in orbit right after the quota screen).
- **Confirming at the robot:** finished research doesn't apply by itself. The robot stands and waves (`Project.Done`), everyone is told to go and see it, and the next player to look at its bench at the Company and press **E** confirms it: then the result is applied, the notice shows and the robot celebrates for everyone. The robot stays busy until then. When the ship lands at the Company with finished research waiting, every player gets a vanilla tip (`ConfirmReminder`, the user's answer 2026-12-05). If the crew is fired first, finished but unconfirmed research counts as research in progress (the user's answer 2026-12-05): it is never applied by the firing, and `ResearchInProgress` decides (`Keep`: it still waits at the robot; `Restart`: back in progress, due on the first deadline day; `Delete`: removed). `Research.ConfirmAtRobot = false` goes back to applying results straight away.
- **Cost:** the scrap itself. There's no credit fee; you give up the scrap instead of selling it.
- **Tracks:** researching the same gear again improves one track: **effect** (stronger), **duration** (more uses for usable gear; longer battery, fuel or contents for vanilla gear; passive upgrades have no duration track because they're permanent), **price** (config name `Yield`; 0.20.3: one purchase is always one item, and each level lowers its price to 1/(1+n) of the list price, never under a third) or **cooldown** (shorter wait between uses, never under 1 s). Step *n* of a track needs `CostCurveBase^(n-1)` copies (1, 2, 4, 8… by default; per-track curves in the config).
- **Making gear:** with empty hands, **E** on a bench opens the bench menu (terminal-styled, `TerminalMenu`). A robot can **make** unlocked gear for free: by the deadline day there's one per player, wrapped on its bench, and it keeps making more each quota until stopped. A robot does one job at a time (research or making).
- **Money buys gear, scrap buys progression (0.20.0, the owner's rule):** nothing bought from a store can be researched. Each bought item is marked by itself, not by its kind (`Research/Bought.cs`): a shovel from the store can't go on a bench, a shovel found on a moon can. The host marks everything the dropship brings (a `Priority.Last` postfix on `ItemDropship.OpenShipDoorsOnServer` marks every item that wasn't there in its `Priority.First` prefix: the game's store, CRD STORE, other mods' store items such as the Gold Store's scrap) and gear a robot made (`Research.Give`); scrap from `CRD SCRAP` is left unmarked on purpose (the owner: a "frustration stopper", so a run doesn't die for one missing piece). The marks (`SaveState.Bought`, network ids) go to every player with the research state, are kept with the ship's items when the game saves (a `GameNetworkManager.SaveItemsInShip` prefix notes the places of the bought items in the game's own list, built the same way in the same frame; a `StartOfRound.LoadShipGrabbableItems` prefix and finalizer, with a `NetworkObject.Spawn` postfix, match them back in order, only if the count and every name agree), in Company storage (`StoredItem.Bought`) and through ShipInventoryUpdated's chute (by name and value). Gone items are forgotten every 2 s (before the game reuses their number). **Money scrap** can never be researched, found or bought: `[Money and research] MoneyScrap` (Silver Bars' bars, gold nuggets and ore, the Credits Card, Lethal Casino's chip bags, matched by item name, item asset name or object name, `*` as a wildcard) and `Api.AddMoneyScrap`. The bench says why ("Bought items can't be researched", "... is money: it can't be researched"), and the host checks the exact item again on `start`. Items bought before 0.20.0 aren't marked. Code only, not run in the game yet.
- **Every scrap has a use,** modded scrap included: each one has at least one project that never runs out (unless the settings turn all of those off). Players' bodies can't be researched. See [Modded scrap](#modded-scrap-tags-and-matching).
- **Research hints:** each time a player picks up scrap at the Company (not on switching slots; on moons only if `PickupTipOnlyAtCompany` is off), a tip titled "Research this!" says "This can be used for <project>, <project> and N more." (the projects it can still start, `Runner.Options`). `PickupTip` turns it off; `PickupTipProjects` off makes it say only "This can be researched." Holding scrap at an idle robot, the prompt is "Research <projects> with <item> : [E]".
- **Robots have personality:** idle robots watch the nearest player; working robots look up when someone comes close; they wave while finished research waits to be confirmed, and celebrate when it is.

### Getting gear
- **`CRD STORE`** on the ship's terminal sells all unlocked carried gear (not passive upgrades) for ship credits, from anywhere; it comes by the game's **dropship**. Items left on the dropship when it leaves are lost; being fired cancels undelivered orders.
- **Keys research any started project (0.20.6, the owner's rule):** a key (the game's Key, or any item whose prefab is a `KeyItem`, collected by name from `allItemsList`) feeds every project with at least one level (unlocked gear, or a vanilla item with any upgrade above its base) on top of what it feeds by name or tag (`Research/KeyResearch.cs`: `KeyResearch.FedBy`/`Feeds`, used by the bench options, the host's `start` and `retarget` checks and `CRD PICK`). One key is one sample, like any scrap. The robot repair and level-0 projects are left out; caps (`Research.CanResearch`) and the bought rule (`Bought.Refusal`) apply as for any item. `Catalog.Feeds` and the even spread are unchanged, so the projects page and wiki don't list keys under every project. Door unlocking isn't touched. Code only, not run in the game yet.
- **Passive upgrades are permanent (2026-12-05):** once a passive upgrade is researched at a robot (and confirmed there), it works for the **whole crew for the rest of the save**, at its researched effect level; researching its effect again raises it for everyone. Nothing is bought, made or turned back on (`Effects.ResearchedLevel`, read from the shared save, so clients and late joiners get it with the host's state). They aren't sold in `CRD STORE`, robots don't make them, and they have no duration track. **Old saves:** researched passives become permanent; timed effects already running from kits keep counting (the stronger of the two wins) until they run out; a robot that was making one stops and its ready copies are cleared; a leftover kit (the item stays registered so saves load) says the crew already has it.
- **Effects list:** the left of the screen lists the mod's effects on you and how long each has left (seconds, moons or quotas), each with a smaller line under it saying what it means for you: what changes, with the numbers at your level (from the gear's own `DescribeLevel`, so they can't drift from the effect), and what happens when it ends (`Ui/EffectText.cs`; `ShowEffectDetails = false` hides those lines). **J** toggles the list (`EffectsKey`; ignored while a text box or the pause menu has the keyboard, and it says so on screen); loading or joining a game always shows it again; `ShowEffects = false` turns it off. The list is read from the save every 0.25 s, so it shows researched effects straight after a load (host) or as soon as the host's research arrives (a player who joins asks every 4 s until it does). The log says `Research in force after loading this save: ...` on the host and `Research in force (the host's, just arrived): ...` on the others.
- **Robot names (0.19.3):** look at a research robot at the Company (crosshair on its body or bench, within 4 m, nothing in between) and its name fades in above its head, with what it's doing under it (researching, finished, making, idle). Each player's own screen; it fades out when you look away (`Ui/RobotNames.cs`, a screen-space label placed from the gameplay camera's viewport point; `RobotNames = false` turns it off). The log says `Robot name shown: <name> (<status>)` once per robot per visit.
- **Uses left** for usable gear show in the top-right tips (`ShowUsesLeft`); the battery bar shows the cooldown refilling.

### Gear (passive)
Permanent for the whole crew once researched (see above). These nine are the mod's non-gear upgrades (`Catalog.IsPassive`: not the robot repair, not vanilla upgrades, no item to carry).
| Gear | Effect | Researched from |
|---|---|---|
| Featherfall | Less fall damage (none at effect 5) | Hairdryer, Cracked jetpack thruster, `air` |
| Plating | Less damage taken | Metal sheet, Stop sign, Yield sign, `metal` |
| Hushed Steps | Enemies hear you from less far away | Whoopie cushion, Toilet paper, tissue samples, `soft` |
| Low Profile | Enemies have to be closer to see you | Comedy, Tragedy, tissue samples, `disguise` |
| Headlamp | Hands-free light; **H** toggles it (`HeadlampKey`) | Fancy lamp, `light` |
| Wayfinder | Compass bar to the exits: main entrance, then fire exits, then distances | Steering wheel, `navigation` |
| Fog Vision | See further in fog | Magnifying glass, `optics` |
| Float Vest | Sink more slowly, hold your breath longer | Rubber Ducky, Plastic fish, `floaty` |
| Hoarding Exoskeleton | Carried weight feels lighter (`0.85^level` of the extra weight) | Hoarding bug specimen |
| Safe Landmines (0.16.0) | Landmines no longer go off under players, and their blast spares players; monsters set them off (host, a monster inside the mine's trigger). Every landmine since 0.17.0 (0.16.0: only ones the crew set down) | Disarmed landmine, `explosive` |
| Safe Turrets (0.16.0) | Turrets never aim at a player; they turn toward the nearest monster in their swing and shoot it (1 damage every 0.5 s, host). Every turret since 0.17.0 (0.16.0: only ones the crew set down) | Disarmed turret, `electronic` |
| Safe Spike Traps (0.17.0) | Spike roof traps never crush a player (monsters and bodies as in the game); a laser-triggered one ignores players and slams when a monster crosses its laser (host); timed ones keep their timer | `metal` |

### Usable gear
Carried like any item (in hand, not on the utility belt); **LMB** uses it. **0.20.7: none is ever used up.** An empty one stays in your hand: the Recall Beacon, Relay Beacon, LIDAR Pulse, Trap Jammer, Scare Horn, Ceiling Hook, Shade Cloak and Music Box Decoy **recharge** on the ship's charger (`ItemCharger.ChargeItem` prefix, `Ammo.ChargerPatch`: the host sets its uses back to full); the Stim Shot, Flare Pack, Specimen Jar, Spore Bomb, Slime Trap and Stasis Mine **reload** from store ammo (Stim Refill $10, Flare Cartridge $5, Spare Specimen Jar $15, Spore Canister $20, Slime Refill $15, Stasis Charge $25; times `PriceMultiplier`), carried in a slot and used up by LMB on the empty item (`PlayerControllerB.DestroyItemInSlotAndSync`, then the host sets the uses). The **duration** track is uses per charge or per refill: 1, 3, 5, ...; gear that recharges is unlimited at 11 steps, gear that takes ammo stops at 21 a refill (a save past that gets 21). Ammo is on the STORE and CRD STORE once its gear is researched, in its gear's Store Sections section; it is bought, so it can't be researched. Ammo items are registered last (after kits), so older saves keep their item places.
| Gear | Looks like | Does | Researched from |
|---|---|---|---|
| Recall Beacon | a big old brick phone | Teleports you to the ship. Level 1 drops what you carry; level 2 keeps it | Broken teleporter core (new scrap) |
| Relay Beacon | a little radio | First use marks the spot; the next teleports you back to it. Needs Recall Beacon | Broken teleporter core |
| LIDAR Pulse | a camera | Covers every surface around you in glowing dots for a few seconds (only you see them; one mesh, one draw call) | Laser pointer, `optics` |
| Trap Jammer | an MP3 player | Shuts off nearby turrets and mines for a while | Remote, `electronic` |
| Scare Horn | a megaphone | Stuns nearby enemies for a moment | Airhorn, Clown horn, `noisy` |
| Stim Shot | a green bottle | Full stamina and a burst of speed | Flask, Chemical jug, `chemical` |
| Flare Pack | a road flare | Drops a bright flare that everyone can see | Old phone, `light` |
| Specimen Jar | a jar | Catches small creatures (dead, stunned or shrunk; at effect 3 even awake); takes one tissue sample from each living big creature | Jar of pickles |
| Spore Bomb | — | Spore cloud; enemies can't see anyone inside it | Spore lizard specimen |
| Slime Trap | — | Sticky puddle that slows enemies | Hygrodere specimen |
| Ceiling Hook | a grapple gun | Pulls you up to the ledge or ceiling you're looking at | Snare flea specimen |
| Shade Cloak | — | Enemies can't see you for a few seconds | Bracken specimen |
| Stasis Mine | — | Freezes the first enemy that steps on it | Coil-head specimen |
| Music Box Decoy | — | Plays the Jester's tune and draws enemies to it | Jester specimen |

Big creatures (Earth Leviathan, Forest Keeper, Old Bird, Eyeless dog) give **tissue samples**, which feed Hushed Steps and Low Profile. `CRD COLLECTION` lists what has been collected (there are no specimen displays).

### Weapons
| Weapon | Implementation | Does | Researched from |
|---|---|---|---|
| Breaching Hammer | clone of the Shovel prefab, own model | Hits twice as hard as a shovel; breaks locked doors open | Large axle, Big bolt, `metal` |
| Portable Mine | clone of the Stun grenade | Thrown like a stun grenade; when its timer runs out it quietly arms a real `Landmine` 1.5 m past where it landed (away from the thrower). Enemies trigger it too. 0.20.7: the empty casing stays and reloads from a **Mine Charge** ($20) | Easter egg, Disarmed landmine, `explosive` |
| Frag Grenade | clone of the Stun grenade | Explodes (`Landmine.SpawnExplosion`) instead of flashing. Needs Portable Mine. 0.20.7: the casing stays (`DestroyGrenade` off) and reloads from a **Frag Refill** ($15) | Easter egg, `explosive` |
| Company Shotgun | the vanilla Shotgun | A loaded shotgun, $666 | Shotgun, Ammo |
| Company Knife | the vanilla Kitchen knife | The Butler's knife, $65 | Kitchen knife, Cookie pan, `blade` |
| Shotgun Shells | the vanilla Ammo | One shell, $20. Needs Company Shotgun | Ammo, `explosive` |

**Weapon prices (0.8.0, `Weapons/WeaponResearch.cs`):** the user's rule: use the shovel and the buyable shotgun to get credits per damage, then price the rest by damage and attack speed. Worth is damage per second; price = a x dps^k through the Shovel (1 / 0.78 s, $30) and Buyable Shotgun Plus's shotgun (5 / 0.35 s, $666, or `ShotgunPrice` in `Entity378.BuyableShotgunPlus.cfg`): k = 1.286, a = 21.8. Used-up weapons cost the shell's price per damage (`ShotgunShellPrice`, $20 / 5) x damage. At least $5. **Weapon mods:** at `StartOfRound.Start` (low priority) each weapon whose item exists is added to `Catalog.Gear`: WiseWeapons' Crowbar, Metal Pipe, Wooden Axe ($30) and Hand grenade ($24); SCPWeapons' Chef's Knife ($65) and Invincible Katana ($5). They're found by item name (WiseWeapons has no DLL of its own). Unlocked, they're sold in CRD STORE with no limit like any gear.
| Turret SMG | our item using the map turret's gun model | 1 damage a shot, enemies flinch back; battery | Shotgun, Disarmed turret, `electronic` |
| Arc Rifle | our item | Damages and stuns; kills small enemies; battery | Apparatus |
| Shrink Ray | our item | Shrinks an enemy to half size for a while; battery. Needs Arc Rifle | Apparatus, Magnifying glass, `optics` |
| Freeze Ray | our item | Each hit chills and slows; enough hits (4, fewer with upgrades) freeze it solid; frozen enemies take **double damage** from anything. Needs Arc Rifle | Apparatus, Chemical jug, `chemical` |

**0.20.7, empty casings (`Weapons/Weapons.Spent.cs`):** a casing that went off has `hasExploded` set; LMB on it (a `StunGrenadeItem.ItemActivate` prefix) uses a carried refill, and the host tells every game to rearm it (pin back in, timer reset). Whether a casing is empty is kept in the R&D save beside the bought marks (`SaveState.SpentSaved`, by the same places as `BoughtSaved`), not in the game's item data, which would shift every other item's saved number in older saves; a player who joins is told which casings are empty. The hammer, knife and shotgun never run out (the shotgun takes the game's shells).

The four battery guns recharge on the ship's charger; **effect** raises damage, the **cooldown** track gives more shots per charge.

### Vanilla gear upgrades
Every vanilla store item has an upgrade path. Researched from the item itself, its listed scrap, or any scrap with its tag; no unlock needed. Upgrades apply to **every** copy the crew has or buys (each level: effect +25%, or +1 damage for shovel/knife/shotgun; duration +50%; cooldown 20% faster). There is no maximum.

| Item | Scrap | Tag | Tracks | How it's applied |
|---|---|---|---|---|
| Shovel | Dust pan, Garbage lid, Stop sign, Yield sign | `digging` | effect, cooldown | `shovelHitForce` set every 2 s; swing waits via transpiler |
| Kitchen knife | Teeth, Egg beater, Cookie pan, Bone | `blade` | effect, cooldown | `knifeHitForce`; `HitKnife` postfix |
| Flashlight / Pro-flashlight | Fancy lamp / Laser pointer, Magnifying glass | `lighting` | effect, duration | bulb range and intensity; `Item.batteryUsage` |
| Walkie-talkie | Old phone, Ear, Tongue | `speech` | effect, duration | `recordingRange`; `batteryUsage` |
| Boombox | Bell, Airhorn, Clown horn, Cash register, Zed Dog | `music` | duration | `batteryUsage` |
| Jetpack | V-type engine, Hairdryer, Toy train, Cracked jetpack thruster | `engine` | effect, duration | `jetpackAcceleration`; `batteryUsage` |
| Extension ladder | Large axle, Metal sheet, Knee, Foot | `climbing` | duration | `ladderTimer` slowed |
| Lockpicker | Toy cube, Gift, Hand, Big bolt | `lock` | cooldown | `DoorLock.Update` postfix |
| TZP-Inhalant | Pill bottle, Perfume bottle, Candy, Red soda, Heart | `medicine` | duration | the held can drains more slowly |
| Spray paint | Painting, Brush, Toothpaste | `paint` | duration | the held can drains more slowly |
| Weed killer | Bottles, Chemical jug, Mug, Plastic cup, Tea kettle | `garden` | duration | the held bottle drains more slowly |
| Radar-booster | Clock, Control pad, Remote, Magic 7 ball, Steering wheel | `signal` | cooldown | `RadarBoosterItem.Update` postfix |
| Stun grenade | Homemade flashbang, Soccer ball, Easter egg, Egg | `thrown` | effect | extra stun on every enemy within `12 + 2(l-1)` m for `5 + 1.5(l-1)` s |
| Zap gun | Hive, Gold bar, Golden cup, Ring, Toy robot | `precious` | effect, duration | scan/lock-on waits via transpilers; `batteryUsage` |
| Shotgun | Homemade flashbang, Ribcage | `gun` | effect, duration, cooldown | transpilers: damage, shells held (2 + duration steps; no cap in code), reload waits |

With `[Upgrades] BuyStockVersion = true`, `CRD STORE` also sells an un-upgraded "(stock)" clone of each.

### New scrap and items
- **Broken robot** (two-handed): at least one on every moon each landing (host adds one if the moon's scrap has none; not at the Company; off if broken robots or repair are off). **One near the entrance (2026-12-05):** one broken robot per moon is placed a short walk inside the main entrance: one of the facility's own scrap spots 4 to 30 m along the walkable path from the inside of the door, picked at random from the nearest five (`NearEntrance`). The user: "only one needs to spawn close, and 4-30m is fine. The rest can spawn anywhere." So the first one the game spawns by chance is moved there (swapped for a copy with the same value, since a spawned item can't be moved for other players) and any others stay where the game put them; if the game spawned none, the guaranteed one goes there. If the facility has no entrance or no such spot, the old placement is used. **In the mines (0.8.0, 5ho):** the main entrance leads to the elevator's top room, so spots and the walk start from the elevator's bottom, and no broken robot is left in the first room (above the game's own line, `elevatorTopPoint.y - 4`, as in `EnemyAI.IsInMineshaftStartRoomWithPlayer`): one spawned there by chance is moved below too. Research it (**Repair into a new robot**) and by the deadline it's another research robot in the same colour.
- **Broken teleporter core** and **Cracked jetpack thruster**: scrap on all moons (LethalLib `RegisterScrap`, `LevelTypes.All`).
- **Specimens and tissue samples:** items with value, never spawned as scrap.
- **Disarmed turret / Disarmed landmine:** switch a turret or mine off (Trap Jammer or terminal code), look at it from within ~3 m and hold interact for 1.5 s; the host checks it's off and you're close, despawns the trap and spawns the heavy item. Portable Mines can't be packed up.

### The Company as a base
- **Storage Shelves (0.20.8, `Company/CompanyShelves.cs`):** bought on the STORE (`shelf`, $60, UTILITY, at most 30), copies of the ship's cupboard (`StorageCloset`) standing at the Company. The copy is a network prefab cloned from the cupboard at `GameNetworkManager.Start` with its `PlaceableShipObject` and `AutoParentToShip` removed and each `PlaceableObjectsSurface.parentTo` pointed at itself, plus a thin floor (layer Colliders) under each surface so items Company storage puts back drop onto the shelf. The host spawns `SaveState.Shelves` of them as the Company loads (before Company storage restores items, 1.5 s later), sends their network ids to everyone (`SaveState.ShelfIds`), and despawns them in a `RoundManager.DespawnPropsAtEndOfRound` postfix (after Company storage has written the items down). Every game registers each as a movable (`crd.shelf.N`, `Stations/Movables.cs`), so B moves it and its spot is saved like the benches'. Code only, not run in the game yet.
- **Items left at the Company stay there** (on the ground or a shelf), restored next visit, even after quitting. Since 0.19.10 each is kept by the prefab it was made from (its network hash) as well as its name, so items with a name made at run time (Extermination Crew's monster bodies, "Urchin body") come back as themselves; an item that can't be put back stays on the list for a later visit; an item whose prefab isn't in the game's item list (Lethal Casino's bar mugs, which the casino makes itself on every visit) isn't kept, with one log line. Lists saved before 0.19.10 (names only) find a body by Extermination Crew's listed "Monster body" item and its saved kind. Code only, not run in the game yet.
- **Ship furniture can go outside at the Company only:** build mode works outside the ship there; placed pieces are remembered at their Company position and hidden (no collision) on other moons. While placing there, the ship's inside box (`shipInnerRoomBounds`) is stretched so the game accepts the spot, and put back to the size it had just before (0.12.0: so a bigger ship from Wider Ship or 2 Story Ship keeps its size; tested with both).
- **ShipInventoryUpdated's chute stays inside the ship (0.20.0, the owner: "ship chute should not be allowed to be placed outside the ship on gordion"):** it can still be moved inside the ship. While it's the piece being moved, the ship's inside box isn't stretched, so the game's own check refuses a spot outside (red ghost); it's never recorded as Company decor; and a chute an older version left outside goes back to its spot in the ship (`CompanyDecor.InsideOnly`, known by its `ShipInventoryUpdated.Scripts.Chute...` scripts; `ResetShipObjectToDefaultPosition`). This was Company R&D's doing: the stretched box is what let furniture out at the Company.
- **The dropship opens by itself** at the Company.

## Terminal commands
`CRD` is the terminal word for every command below; `RND` (the word before 0.19.1) still works the same way for all of them. Since 0.20.0 (the owner: "CRD should have just one entry on the main menu ... and the other entries should be under it") only `CRD` is added to `HELP` (and to the start screens if another mod makes them list the commands); the `CRD` page lists every command, and all of them still work when typed directly. Apart from the store and `CRD PICK`, pages are read-only.
| Command | Shows |
|---|---|
| `CRD STORE` | Everything you can buy from the mod, with prices and how many items are on the way; also lists the passive upgrades already researched (permanent, not sold) |
| `CRD STORE <name> <amount>` | Order gear (part of the name is enough; 1 if left out, up to 10), then `CONFIRM` or `DENY` |
| `STORE`, `BUY <name> <amount>`, `<name>` | 0.11.0 (queue 5ec): unlocked gear (since 0.20.1 the (stock) copies too: everything CRD STORE sells) is listed on the game's STORE page (`Terminal.TextPostProcess` prefix: our lines go after the `[buyableItemsList]` token, marked "(Company R&D)"; since 0.19.6, with Store Sections 0.2.0+, `Integration/StoreSectionsLink.cs` gives each line a section through its `Api.SetSection`: our gear by a fixed map (weapons and stunning gear WEAPONS, Flare Pack and Elite Flashlight LIGHTS, Ceiling Hook, Specimen Jar, Trap Jammer, Stim Shot TOOLS, Recall and Relay Beacon and LIDAR Pulse UTILITY, Spore Bomb and Slime Trap EXPLOSIVES, Shade Cloak and Music Box Decoy UTILITY (0.20.1; they were COMPANY R&D); other mods' weapons in `WeaponResearch` WEAPONS), other mods' gear by `Api.SectionOf` of its item, then ARMOR for armor words (armor, vest, helmet, plate, shield, boots, ward, harness, gorget ...); since 0.19.8 gear from Company Armor (an id with "armor", or item parts from an assembly named like "armor") is ARMOR before anything else, or TOOLS with a tool word (cutter, tool, wrench, pliers, kit, repair), then Store Sections' own answer (OTHER when nothing fits; 0.20.1: there is no COMPANY R&D section any more, and a mod's `Api.SetStoreSection` choice comes first); ARMOR is added at order 150, hidden while empty; since 0.19.7 a `Terminal.Start` postfix sets the section of all sellable gear, locked or not, under its line name and its item name, and logs each once as `Store Sections plan: NAME (id) in SECTION`), and typing its name, with or without `buy`, opens CRD STORE's confirm page and order path (never the game's `buyableItemsList` indexes). Only when nothing of the game's matches: after `buy` and our line's whole name (0.20.1), no buyable item or `buy` noun has exactly that name; after `buy` and part of a name, no buyable item or `buy` noun starts like it; without `buy`, no keyword at all (0.20.10: a moon-tag FILTER word of LethalLevelLoader's, such as FREE, doesn't count when the typed word only starts with it: `freeze` is the Freeze Ray, `free` is still the filter). Since 0.19.9 (`Integration/StoreDoubles.cs`, the owner: "Keep Company R&D's"), another mod's store item that our gear also delivers (same Item or prefab, same item name or our gear's name, or for the shotgun and shells the same game part, `ShotgunItem`/`GunAmmo`; never the game's own 15 store items) is taken off the STORE page (`TextPostProcess` postfix, first, before Store Sections) and a `ParsePlayerSentence` postfix turns its buy node into our order (researched) or a "research it" message; logged once per item as `Store: "NAME" ... is taken off the game's store`. With Store Sections 0.3.0+ the map uses MELEE (hammer), GUNS (shotgun, SMG, arc, shrink, freeze) and EXPLOSIVES (mine, frag, stasis, scare); with an older one those read WEAPONS. |
| `CRD SCRAP` / `CRD SCRAP <name> <amount>` | 0.10.0 (queue 5hf): buy scrap for research at `PriceTimes` (10) x its top value (`maxValue` x the game's 0.4); the list is `[Scrap store] Listed` (PickedUp default / Sold / Researched / SoldOrResearched / All / Off; the host notes held scrap every 2 s, sold scrap in a `DepositItemsDesk.SellItemsOnServer` prefix, researched scrap when a robot starts on it, all saved per save). `Shop/ScrapShop.cs`; orders wait in `Delivery.ScrapOrders` and only board the dropship at the Company, with a normal value roll. The Broken robot is never sold |
| `CRD` | Every Company R&D command: STORE, SCRAP, STATUS, PROJECTS, PICK, UNLOCKED, ITEMS, MOONS, CODEX, COLLECTION |
| `TELEPORTER`, `INVERSE`, `SIGNAL`, `HORN`, the Gold Store's `DIRECTORY-LOG`, `CAT O' GOLD`, `SAFE BOX` | 0.20.0 (`Integration/ShipUnlocks.cs`): ship upgrades are research projects (`[Money and research] ShipUpgradesAreResearch`, `GoldStoreUpgradesAreResearch`). A `Terminal.LoadNewNodeIfAffordable` prefix (`Priority.High`; every terminal purchase goes through it, the Gold Store's too) answers "isn't sold: it's a Company R&D research project" while the ship doesn't have it; an installed one still comes out of storage and says "already have it" as usual. A `TextPostProcess` postfix (`Priority.Last`, after LCGoldScrapMod) takes their `* Name // ...` lines off the store pages (STORE, GOLD STORE) and leaves one line, "Upgrades: researched with Company R&D". Projects `ship_teleporter`, `ship_inverse`, `ship_translator`, `ship_horn`, `gold_dlog`, `gold_catogold`, `gold_safebox` (one level, section GEAR, not on the effects list). The host installs a researched one the game's way, `BuyShipUnlockableServerRpc(id, groupCredits)` (credits unchanged, the call KeepUnlocks makes), every 2 s while the ship is idle in orbit or landed, not during a firing. One the ship already has counts as researched (older saves; KeepUnlocks putting it back after a firing keeps the research too) |
| `CRD PROJECTS` | 0.19.0 (the owner, play night 2026-12-12: around 100 projects in a big modpack was overwhelming): one short screen, the three sections with how many projects each has, how many the crew's scrap can research now (`RESEARCH NOW`), and with `Spoilers` off how many are undiscovered (`???`); then the commands below |
| `CRD PROJECTS OFFENSE`, `DEFENSE`, `GEAR` [page] | 0.19.0: one line per project: the name to type, `level/most` (effect level; vanilla items count upgrades above the base; `-` = no top), `NOW` if the crew's scrap can research it now, `ACTIVE` if a robot is researching it. `ProjectsPage.PageSize` (12) a page; `CRD PROJECTS OFFENSE 2` is page 2, and the footer says so |
| `CRD PROJECTS NOW` [page] | 0.19.0: only projects the scrap the crew has now can research: scrap in the ship (`isInShipRoom`/`isInElevator`), held or pocketed, and on a bench whose project can still change, checked with the bench's own `Runner.Researchable` and `Runner.Options` (so caps, requirements and turned-off projects count). Paged the same way; the last column is the section |
| `CRD PICK` / `CRD PICK <name> [stat] [bench]` | 0.19.0 (`Ui/ProjectPick.cs`): changes a bench's project from the terminal, like **R** at the bench, with its rules: only scrap on a bench whose project can still change (`Project.CancelAllowed`: the day it went down, until the ship leaves the Company), only projects that scrap can research now, only if `AnyoneCanUse` is on or you're the host. It sends the bench's own `retarget` request, so the host checks it again and everyone gets the same notice ("X will research Y (improve effect)."). `<name>` is the name the lists show (part of it is enough); `[stat]` is a column of the item's table (`DAMAGE`, `SPEED`, `USES`, `UNLOCK`... or `effect`/`duration`/`cooldown`/`yield`), else unlocks come first; `[bench]` is a robot's name, needed only when two benches could take it. Alone, it lists each bench whose project can change and what it could be. Refusals say why: no bench can change today (and which are locked in), the scrap can't research it (and what it can), needs another project first, at its limit, host only |
| `CRD PROJECTS <name>` | 0.18.0 (queue item 20, `Ui/ProjectsPage.cs`); since 0.19.0 only the per-item page (until then it was the whole list too). Projects sit in three sections by what they improve (offense hurts monsters; defense keeps the crew alive or holds monsters off without hurting them; gear is neither, like the TZP-Inhalant, walkie-talkie or flashlight). A heading per item, and under it a table: a row per kind of scrap that researches it (from the game's loaded item list, modded scrap included, matched the way the bench does: `Catalog.GearFedBy`), a column per stat (DAMAGE, SPEED, USES, AMOUNT, UNLOCK...), `X` where that scrap improves that stat. Capped stats are named above the table; before an unlock the other stats show `.`. Since 0.18.1 it follows `Spoilers` the way `CRD ITEMS`, the bench and the codex do: on, every scrap and every project; off (the default), only scrap the crew has held at a bench is named (the save's seen list, the host's, sent to everyone) and only projects such scrap feeds or that have been researched; the rest show as `??? N more scrap to discover.` under a table and `??? N more projects to discover.` at the end of a section, and a hidden project can't be looked up by name. `Spoilers` is each player's own setting, not one of the host's rules. Other mods' projects go in the section they set with `Api.SetSection`, else one guessed from their name and effect. If a name matches so many projects that their tables pass what the terminal's text can draw (about 12,000 letters), it lists the matching names instead |
| `CRD STATUS` | Robots, what each is researching or making, and gear ready to take |
| `CRD UNLOCKED` | Researched gear with level, duration, price and how many are ready; passive upgrades show as permanent |
| `CRD ITEMS` | Which scrap researches into what, and which moons it turns up on (only scrap used at a bench, unless `Spoilers = true`) |
| `CRD MOONS` | Each moon's research scrap and its share of that moon's scrap (computed from the game's spawn lists, so modded moons count) |
| `CRD CODEX` / `CRD CODEX <name>` | Notes on every unlocked piece of gear |
| `CRD COLLECTION` | Creatures and tissue samples researched |

**Debug builds only** (`dotnet build -c Debug`, with `[Debug] Commands = true`, host only): `crd ...` chat commands (`crd test`, `crd scrap`, `crd limited`, `crd turn`, `crd enemy`, `crd brokenbot`, `crd company`, `crd finish`, `crd credits`, `crd unlock`, `crd gear`, `crd robot`, `crd lineup`, `crd paint`, `crd here`, `crd where`, `crd help`) in `DebugCommands.cs`. None of this is compiled into Release builds.

## Configuration
Generated from the `Bind` calls in `Config/Cfg.cs` (`Cfg`) and `Rules.Bind` (per-item sections, built from `Catalog.Gear`). **The host's settings apply to everyone:** the per-item rules (`RuleSet`) are sent to clients on join and whenever they change.

### General settings
| Section | Key | Type | Default | What it does |
|---|---|---|---|---|
| `Getting fired` | `KeepGear` | bool | `true` | Keep players' timed gear effects (from kits used in older versions) when the crew is fired |
| `Getting fired` | `KeepScrap` | bool | `true` | Keep items stored at the Company when fired |
| `Getting fired` | `KeepUpgrades` | bool | `true` | Keep research unlocks and levels when fired, including the permanent passive upgrades |
| `Getting fired` | `ResearchInProgress` | enum | `Keep` | `Keep`, `Restart` (timer starts again) or `Delete` |
| `Interface` | `HeadlampKey` | string | `H` | Key that toggles the Headlamp |
| `Interface` | `ShowEffects` | bool | `true` | Show the effects list at all |
| `Interface` | `EffectsKey` | string | `J` | Key that hides/shows the effects list (`None` for no key) |
| `Interface` | `RobotNames` | bool | `true` | A robot's name (and what it's doing) above its head while you look at it |
| `Interface` | `ShowEffectDetails` | bool | `true` | Under each effect, a short line on what it does for you (at your level) and what happens when it ends |
| `Interface` | `PickupTip` | bool | `true` | Picking up scrap shows a "Research this!" tip |
| `Interface` | `PickupTipProjects` | bool | `true` | The pick-up tip names the projects (else only "This can be researched.") |
| `Interface` | `PickupTipOnlyAtCompany` | bool | `true` | The pick-up tip shows only at the Company (Gordion); false shows it on moons too |
| `Interface` | `ShowUsesLeft` | bool | `true` | Show uses left of held gear in the top-right tips |
| `Interface` | `Spoilers` | bool | `false` | Bench and `CRD ITEMS`/`COLLECTION`/`PROJECTS` list everything from the start |
| `Upgrades` | `BuyStockVersion` | bool | `false` | Also sell un-upgraded "(stock)" vanilla gear in `CRD STORE`. Restart to apply |
| `Multiplayer` | `AnyoneCanUse` | bool | `true` | If false, only the host can start, cancel or rename research (anyone can still buy) |
| `Balance` | `CostCurveBase` | float | `2` | Step *n* of any track costs `CostCurveBase^(n-1)` pieces unless the track has its own curve |
| `Balance` | `PriceMultiplier` | float | `1` | Multiplies every `CRD STORE` gear price (not (stock) copies) |
| `Balance` | `StartingRobots` | int 1–50 | `1` | Research robots a new game starts with (host's value; a save that already exists keeps its robots) |
| `Money and research` | `RefuseBoughtItems` | bool | `true` | 0.20.0: items bought from any store (all dropship deliveries) and robot-made gear can't be researched; CRD SCRAP's scrap still can. Host's setting |
| `Money and research` | `MoneyScrap` | string | `Silver bar*, Silver bars*, Gold Nugget, Silver Nugget, Bronze Nugget, Gold Ore, Silver Ore, Bronze Ore, Credits Card, ChipBag*, Chip bag*` | 0.20.0: never researchable, wherever they came from; comma-separated, `*` = anything, case ignored. Host's setting |
| `Money and research` | `ShipUpgradesAreResearch` | bool | `true` | 0.20.0: Teleporter, Inverse Teleporter, Signal translator, Loud horn are research projects, not store items. Restart to apply |
| `Money and research` | `GoldStoreUpgradesAreResearch` | bool | `true` | 0.20.0, with LCGoldScrapMod: Directory-LOG, Cat o' Gold and Safe Box the same way. Restart to apply |
| `Modded scrap` | `ExtraTags` | string | `""` | Extra research tags, e.g. `Golden Spoon=metal; Leaf Blower=air,noisy` |
| `Other mods` | `SCPequipmentJailbird`, `EliteFlashlight`, `ReservedItemSlots`, `SafeModdedTraps` | bool | `true` | 0.15.0 (queue 5hs; `SafeModdedTraps` 0.17.0, queue 5ib): research for those mods when they're installed (see Integrations). Host's setting applies to everyone |
| `Debug` | `TestLog`, `Commands` | bool | `false` | **Debug builds only** (`#if DEBUG`); absent from Release builds |

Up to 0.3.x the plugin GUID differed; `Plugin.MoveOldConfig` copies the old `*.companyrnd.cfg` over once and renames it `.old`.

### Per-item settings (for modpack makers)
One section per entry in `Catalog.Gear` (48). Passive gear has only the effect track (removed on 2026-12-05 with `Scope` and `[Balance] GlobalPriceMultiplier`: passives are permanent once researched, so there's nothing to buy, scope or price; old entries left in a config file are ignored). Each `<Track>Gain` is a float 0–100, default `1` (multiplies what each level gives; `0` turns the track off). Each `<Track>CostCurve` is a float 0–100, default `0` (= use `CostCurveBase`; values below 1 count as 1). One-level gear (`MaxEffect = 1`) has no effect track.

| Section | Gear id | Settings |
|---|---|---|
| `[Gear - Robot repair]` | `robot` | `Enabled` |
| `[Gear - Featherfall]` | `featherfall` | `Enabled`, `EffectGain`, `EffectCostCurve` |
| `[Gear - Plating]` | `plating` | `Enabled`, `EffectGain`, `EffectCostCurve` |
| `[Gear - Hushed Steps]` | `hushed` | `Enabled`, `EffectGain`, `EffectCostCurve` |
| `[Gear - Low Profile]` | `lowprofile` | `Enabled`, `EffectGain`, `EffectCostCurve` |
| `[Gear - Headlamp]` | `headlamp` | `Enabled`, `EffectGain`, `EffectCostCurve` |
| `[Gear - Wayfinder]` | `wayfinder` | `Enabled`, `EffectGain`, `EffectCostCurve` |
| `[Gear - Fog Vision]` | `fogvision` | `Enabled`, `EffectGain`, `EffectCostCurve` |
| `[Gear - Recall Beacon]` | `recall` | `Enabled`, `EffectGain`, `EffectCostCurve`, `DurationGain`, `DurationCostCurve`, `YieldGain`, `YieldCostCurve`, `CooldownGain`, `CooldownCostCurve` |
| `[Gear - Relay Beacon]` | `relay` | `Enabled`, `EffectGain`, `EffectCostCurve`, `DurationGain`, `DurationCostCurve`, `YieldGain`, `YieldCostCurve`, `CooldownGain`, `CooldownCostCurve` |
| `[Gear - LIDAR Pulse]` | `lidar` | `Enabled`, `EffectGain`, `EffectCostCurve`, `DurationGain`, `DurationCostCurve`, `YieldGain`, `YieldCostCurve`, `CooldownGain`, `CooldownCostCurve` |
| `[Gear - Trap Jammer]` | `jammer` | `Enabled`, `EffectGain`, `EffectCostCurve`, `DurationGain`, `DurationCostCurve`, `YieldGain`, `YieldCostCurve`, `CooldownGain`, `CooldownCostCurve` |
| `[Gear - Scare Horn]` | `scare` | `Enabled`, `EffectGain`, `EffectCostCurve`, `DurationGain`, `DurationCostCurve`, `YieldGain`, `YieldCostCurve`, `CooldownGain`, `CooldownCostCurve` |
| `[Gear - Stim Shot]` | `stim` | `Enabled`, `EffectGain`, `EffectCostCurve`, `DurationGain`, `DurationCostCurve`, `YieldGain`, `YieldCostCurve`, `CooldownGain`, `CooldownCostCurve` |
| `[Gear - Flare Pack]` | `flare` | `Enabled`, `EffectGain`, `EffectCostCurve`, `DurationGain`, `DurationCostCurve`, `YieldGain`, `YieldCostCurve`, `CooldownGain`, `CooldownCostCurve` |
| `[Vanilla - Shovel]` | `v_shovel` | `Enabled`, `EffectGain`, `EffectCostCurve`, `CooldownGain`, `CooldownCostCurve` |
| `[Vanilla - Kitchen knife]` | `v_knife` | `Enabled`, `EffectGain`, `EffectCostCurve`, `CooldownGain`, `CooldownCostCurve` |
| `[Vanilla - Flashlight]` | `v_flashlight` | `Enabled`, `EffectGain`, `EffectCostCurve`, `DurationGain`, `DurationCostCurve` |
| `[Vanilla - Pro-flashlight]` | `v_proflashlight` | `Enabled`, `EffectGain`, `EffectCostCurve`, `DurationGain`, `DurationCostCurve` |
| `[Vanilla - Walkie-talkie]` | `v_walkie` | `Enabled`, `EffectGain`, `EffectCostCurve`, `DurationGain`, `DurationCostCurve` |
| `[Vanilla - Boombox]` | `v_boombox` | `Enabled`, `DurationGain`, `DurationCostCurve` |
| `[Vanilla - Jetpack]` | `v_jetpack` | `Enabled`, `EffectGain`, `EffectCostCurve`, `DurationGain`, `DurationCostCurve` |
| `[Vanilla - Extension ladder]` | `v_ladder` | `Enabled`, `DurationGain`, `DurationCostCurve` |
| `[Vanilla - Lockpicker]` | `v_lockpicker` | `Enabled`, `CooldownGain`, `CooldownCostCurve` |
| `[Vanilla - TZP-Inhalant]` | `v_tzp` | `Enabled`, `DurationGain`, `DurationCostCurve` |
| `[Vanilla - Radar-booster]` | `v_radar` | `Enabled`, `CooldownGain`, `CooldownCostCurve` |
| `[Vanilla - Spray paint]` | `v_spray` | `Enabled`, `DurationGain`, `DurationCostCurve` |
| `[Vanilla - Weed killer]` | `v_weed` | `Enabled`, `DurationGain`, `DurationCostCurve` |
| `[Vanilla - Stun grenade]` | `v_stun` | `Enabled`, `EffectGain`, `EffectCostCurve` |
| `[Vanilla - Zap gun]` | `v_zap` | `Enabled`, `EffectGain`, `EffectCostCurve`, `DurationGain`, `DurationCostCurve` |
| `[Vanilla - Shotgun]` | `v_shotgun` | `Enabled`, `EffectGain`, `EffectCostCurve`, `DurationGain`, `DurationCostCurve`, `CooldownGain`, `CooldownCostCurve` |
| `[Gear - Breaching Hammer]` | `hammer` | `Enabled`, `YieldGain`, `YieldCostCurve` |
| `[Gear - Portable Mine]` | `mine` | `Enabled`, `YieldGain`, `YieldCostCurve` |
| `[Gear - Frag Grenade]` | `frag` | `Enabled`, `EffectGain`, `EffectCostCurve`, `YieldGain`, `YieldCostCurve` |
| `[Gear - Company Shotgun]` | `shotgun` | `Enabled`, `YieldGain`, `YieldCostCurve` |
| `[Gear - Company Knife]` | `knife` | `Enabled`, `YieldGain`, `YieldCostCurve` |
| `[Gear - Shotgun Shells]` | `shells` | `Enabled`, `YieldGain`, `YieldCostCurve` |
| `[Gear - Turret SMG]` | `smg` | `Enabled`, `CooldownGain`, `CooldownCostCurve` |
| `[Gear - Arc Rifle]` | `arc` | `Enabled`, `EffectGain`, `EffectCostCurve`, `CooldownGain`, `CooldownCostCurve` |
| `[Gear - Shrink Ray]` | `shrink` | `Enabled`, `EffectGain`, `EffectCostCurve`, `CooldownGain`, `CooldownCostCurve` |
| `[Gear - Freeze Ray]` | `freeze` | `Enabled`, `EffectGain`, `EffectCostCurve`, `CooldownGain`, `CooldownCostCurve` |
| `[Gear - Hoarding Exoskeleton]` | `exo` | `Enabled`, `EffectGain`, `EffectCostCurve` |
| `[Gear - Specimen Jar]` | `jar` | `Enabled`, `EffectGain`, `EffectCostCurve`, `DurationGain`, `DurationCostCurve`, `YieldGain`, `YieldCostCurve`, `CooldownGain`, `CooldownCostCurve` |
| `[Gear - Spore Bomb]` | `sporebomb` | `Enabled`, `EffectGain`, `EffectCostCurve`, `DurationGain`, `DurationCostCurve`, `YieldGain`, `YieldCostCurve`, `CooldownGain`, `CooldownCostCurve` |
| `[Gear - Slime Trap]` | `slimetrap` | `Enabled`, `EffectGain`, `EffectCostCurve`, `DurationGain`, `DurationCostCurve`, `YieldGain`, `YieldCostCurve`, `CooldownGain`, `CooldownCostCurve` |
| `[Gear - Ceiling Hook]` | `hook` | `Enabled`, `EffectGain`, `EffectCostCurve`, `DurationGain`, `DurationCostCurve`, `YieldGain`, `YieldCostCurve`, `CooldownGain`, `CooldownCostCurve` |
| `[Gear - Shade Cloak]` | `cloak` | `Enabled`, `EffectGain`, `EffectCostCurve`, `DurationGain`, `DurationCostCurve`, `YieldGain`, `YieldCostCurve`, `CooldownGain`, `CooldownCostCurve` |
| `[Gear - Stasis Mine]` | `stasis` | `Enabled`, `EffectGain`, `EffectCostCurve`, `DurationGain`, `DurationCostCurve`, `YieldGain`, `YieldCostCurve`, `CooldownGain`, `CooldownCostCurve` |
| `[Gear - Music Box Decoy]` | `decoy` | `Enabled`, `EffectGain`, `EffectCostCurve`, `DurationGain`, `DurationCostCurve`, `YieldGain`, `YieldCostCurve`, `CooldownGain`, `CooldownCostCurve` |
| `[Gear - Float Vest]` | `floatvest` | `Enabled`, `EffectGain`, `EffectCostCurve` |

`[Scrap and specimens]` has one bool per item the mod adds, default `true`: `Broken robot`, `Broken teleporter core`, `Cracked jetpack thruster`, the seven specimens (`Hoarding bug specimen`, `Spore lizard specimen`, `Hygrodere specimen`, `Snare flea specimen`, `Bracken specimen`, `Coil-head specimen`, `Jester specimen`), the four tissue samples (`Earth Leviathan tissue sample`, `Forest Keeper tissue sample`, `Old Bird tissue sample`, `Eyeless dog tissue sample`), `Disarmed turret` and `Disarmed landmine`. Off means: the scrap doesn't spawn (rarity set to 0 per moon), the jar can't collect that specimen, or that trap can't be packed up. Items already owned can still be researched.

Rules for these settings:
- **Nothing changes what is registered.** Disabled items stay registered with LethalLib and the network, because saves store ship items by their index in the game's item list and network prefabs must match on every client.
- **Saves keep plain researched levels;** gains are applied when a level is read, so changing a setting never damages a save, and turning an item back on brings its progress back.
- **Whole numbers** (damage, shells, quotas, uses, items) round down; values are snapped to 0.001 so `1 + 40 × 0.1` is 5.
- **Caps** (Featherfall 5, Recall/Relay 2, Wayfinder 3) stay the best result; gain only changes how many levels it takes.
- **Requirements** on gear that is off are skipped (Shrink Ray without Arc Rifle). Dead ends (everything an item is researched from is off) are logged as a warning at startup.
- **Live changes:** `Rules` listens to `ConfigFile.SettingChanged`, so in-game editors (LethalConfig) apply per-item and `[Balance]` changes immediately on the host and re-broadcast them. Hand-edited files need a restart.

## How it works

### Load (`Plugin.Awake`)
1. `MoveOldConfig`, then bind `Cfg` and `Rules.Bind` (several hundred entries, written once).
2. `LethalConfigSupport.TryRegister` (only if LethalConfig is loaded).
3. `Catalog.LoadExternalTagFiles` reads every `CompanyRnD.json` under `BepInEx/plugins`.
4. `Stations.LoadBundle` loads the `companyrnd` asset bundle next to the DLL (station prefab, broken robot model, gear/scrap prop models `CompanyRnD_Prop_*`, the robot's factory material, textures and palette list for `PaintShop`). Without it, placeholder boxes are used and a warning logged. Since 0.20.12 `PaintShop` reads the three paint pictures' pixels (12 MB) only when a colour is first asked for and lets them go when the last colour is painted or on leaving the Company; the paint-area map (`Robot_PaintMask`, never drawn) is loaded for that read and unloaded again (`Resources.UnloadAsset`; the bundle stays open, so it loads again by name). The log line `Robot paint data read: 1024x1024, 12 MB held while painting (N ms)` shows each read.
5. Item registration through LethalLib, in a fixed order (saves store items by list index): `BrokenRobotItem`, `UsableItems` (usable gear, teleporter core, thruster, specimens), `Specimens`, `TrapItems`. Weapon clones (`Weapons.MakeCopies`), kits (`Kits.Register`) and (stock) copies are made later, in a `GameNetworkManager.Start` prefix, once the vanilla prefabs exist and before LethalLib hands its prefab list to the network.
6. `Harmony.PatchAll` on the assembly (the only Harmony entry point; no manual `Patch` calls, no MonoMod hooks).
7. A hidden `DontDestroyOnLoad` object with the `Runner` component: per-frame input at benches, station display, effects, HUD, vanilla upgrade refresh, and the host's research tick.

Every prefab the mod makes gets a `Findable` component that clears `HideAndDontSave` (LethalLib sets it, and `FindObjectsOfType` would otherwise skip our items in the game's own save, end-of-round clean-up and scrap totals).

### Lobby / session (`StartOfRound.Start` postfix)
The host loads `%USERPROFILE%\AppData\LocalLow\ZeekerssRBLX\Lethal Company\CompanyRnD\<save slot>.json` (`Application.persistentDataPath`); a slot whose game save no longer exists starts fresh. Clients start with an empty state and receive the host's. Storage, rules and delivery are reset; named message handlers are registered; a client sends `hello` and gets rules then state.

### Round
- **Landing:** on moons, the host moves one Broken robot in the freshly spawned scrap near the main entrance (the rest stay where the game put them) and makes sure there is at least one (`waitForScrapToSpawnToSync`), and per-item scrap rarities are re-applied before `SpawnScrapInLevel`. At the Company the stations show as soon as the Company scene is loaded, during the landing.
- **At the Company:** stations are local GameObjects on every client, positioned from the shared save (no network prefabs). `Runner` handles looking at benches and sends requests to the host. Company storage is restored; placed furniture is shown.
- **Leaving:** before `DespawnPropsAtEndOfRound` at the Company the host records every item outside the ship (name, value, pose, item data such as gear uses). `ShipHasLeft` closes the cancel window and, after a non-Company moon, counts down one-moon effects.
- **Deadline day:** `Research.Tick` (host, every couple of seconds) marks projects whose `FinishQuota` has been reached as done (waiting to be confirmed at the robot, the `confirm` request) and completes production runs, then saves and broadcasts.
- **Handing items in:** the `start` and `usekit` requests carry the item's network id. The host's `consume` reply names it; the player's game takes that exact item out of its own slot (not the game's `DestroyItemInSlotAndSync`, which lets the host delete whatever its own copy has in that slot number) and sends `consumed`; the host tells every game to take that item out of whichever player's slots hold it (`unslot`) and deletes it half a second later.
- **Fired:** `playersFiredGameOver` prefix applies the `[Getting fired]` settings; end dates are re-based once the game's quota count resets.

### Save
`GameNetworkManager.SaveGame`: a prefix writes Company storage, a postfix (host) writes the R&D JSON and pending `CRD STORE` orders. Orders are only written in orbit, matching the game's own credit saving. Deleting a save in the menu deletes its R&D file.

### Networking
Host-authoritative, using Netcode `CustomMessagingManager` **named messages** with JSON payloads (`ReliableFragmentedSequenced`); no extra network prefabs for state.

| Message | Direction | Payload |
|---|---|---|
| `CompanyRnD.State` | host → all / joining client | The whole `SaveState` (robots, gear progress, player effects, storage, orders). Ignored on the host |
| `CompanyRnD.Rules` | host → all / joining client (sent before State) | The `RuleSet`: only what differs from defaults |
| `CompanyRnD.Req` | client → host | `Request`: `hello`, `start`, `retarget`, `cancel`, `rename`, `move`, `make`, `stopmake`, `take`, `buy`, `usekit`, `use`, `packup`, `beam`, `lamp`, `spend`, `consumed`, `confirm`, `despawn` |
| `CompanyRnD.Reply` | host → one / all | `Reply`: `notice`, `consume`, `unslot`, `grab`, `flare`, `placed`, `placedgone`, `stun`, `shrink`, `chill`, `frozen`, `cloak`, `jam`, `sampled`, `uses`, `value`, `beam`, `lamp` |

On the host, `Net.Send` calls `Research.Handle` directly. `AnyoneCanUse = false` makes the host refuse research management from clients. Items are spawned and despawned by the host with Netcode as usual; the dropship delivery spawns our items the same way the game spawns its own. Effects that hit enemies (stun, shrink, freeze, frag) run where the game runs that enemy or, like landmines, in every game for its own player.

### Source files (`src/CompanyRnD/`)
One namespace (`CompanyRnD`) throughout; folders are only for finding things, so moving a file never changes a type name, a Harmony patch, a setting, a save key or a network message. One class per file, except small Harmony patch classes kept beside the code they call. A class too big for one file is a `partial` class split by topic into `<Class>.<Part>.cs` (for example `Research.Requests.cs`); `tools/wiki_items.py` reads those as part of `<Class>.cs`. File names are unique across folders.

| Folder | Files | Job |
|---|---|---|
| `Core/` | `Plugin.cs` | Entry point (`Plugin.Awake`), old-config migration |
| | `Runner.cs`, `Runner.BenchMenu.cs`, `Runner.Replies.cs` | Per-frame driver (keys, bench prompts, host tick); what a bench offers and the bench menu rows; replies from the host |
| | `SessionPatches.cs` | Lobby start, save, delete save, ship landed/left, fired: hands each game event to the code that owns it |
| | `Findable.cs` | Clears `HideAndDontSave` on our prefabs |
| `Config/` | `Cfg.cs` | General settings (`[Getting fired]`, `[Interface]`, `[Balance]`, …) |
| | `Rules.cs` | Per-item settings, `RuleSet`, levels → values (gain, caps, snapping), scrap rarity on/off, sync |
| | `LethalConfigSupport.cs` | Soft LethalConfig registration |
| `Data/` | `GearDef.cs`, `Catalog.cs`, `TrackId.cs` | One gear definition; the names of the research tracks (`unlock`, `effect`, `duration`, `yield`, `cooldown`, `repair`); the gear table (all gear, vanilla upgrade paths, weapons, specimen gear), tags, tag guessing, external `CompanyRnD.json` |
| | `ScrapMatch.cs` | Matching any scrap to the closest vanilla scrap |
| `Save/` | `State.cs` | Save model (`SaveState`, `Robot`, `Project`, `Production`, `GearProgress`, `ActiveEffect`) |
| | `Store.cs`, `Names.cs` | Loading and saving the R&D file per save slot; robot names |
| `Research/` | `Research.cs` | Rules of research: requirements, copies needed, prices, yields, explanations |
| | `Research.Requests.cs` | Host-side request handling (`Handle`) and giving gear effects |
| | `Research.Progress.cs` | Time passing: finishing projects and production, leaving a moon, firing |
| | `ResearchHints.cs` | Pick-up hints |
| `Net/` | `Net.cs`, `Messages.cs` | Named messages; the `Request` and `Reply` payloads |
| `Stations/` | `Stations.cs` | Station objects, asset bundle, shader fix |
| | `Stations.Placement.cs`, `Stations.Display.cs` | Default spots at the Company; head turning, animations, scrap and gear shown on the bench |
| | `Mover.cs`, `Movables.cs`, `PaintShop.cs` | Moving a station; moving other mods' things (0.19.11, `Api.AddMovable`); in-game robot painting |
| `Company/` | `CompanyStorage.cs`, `CompanyDecor.cs` | Items and furniture kept at the Company |
| `Shop/` | `Shop.cs`, `Delivery.cs`, `Kits.cs` | `CRD STORE` orders; dropship delivery; kit items for passive gear (no longer sold since 2026-12-05; kept registered so old saves load) |
| `Ui/` | `TerminalCommands.cs`, `ProjectsPage.cs`, `ProjectPick.cs`, `Codex.cs` | Terminal pages (CRD PROJECTS and CRD PICK in their own files), codex and moon tables |
| | `TerminalMenu.cs`, `Keys.cs`, `MenuInputPatches.cs` | Bench menu UI, key labels from the player's bindings, Esc/jump/crouch while it's open |
| | `HoverTipPatch.cs`, `EffectsHud.cs`, `RobotNames.cs` | Crosshair prompt; effects list; robot names |
| `Effects/` | `Effects.cs`, `GearEffects.cs` | Effect levels per player, damage patch; passive gear effects run each frame |
| | `StealthPatches.cs`, `Exoskeleton.cs`, `Lidar.cs`, `Wayfinder.cs` | Hushed Steps and Low Profile patches; Hoarding Exoskeleton; LIDAR Pulse; Wayfinder compass |
| `Items/` | `UsableItems.cs`, `UsableItems.Looks.cs` | Usable gear prefabs and spawning; borrowed and tinted vanilla looks |
| | `GearItem.cs`, `GearUse.cs` | The usable-gear item component; what each gadget does when used |
| | `Specimens.cs`, `Specimens.Gear.cs`, `Specimens.Hook.cs` | Specimen Jar and specimens; specimen gear; Ceiling Hook |
| | `TrapItems.cs`, `SafeTraps.cs`, `BrokenRobotItem.cs`, `SpawnedHeightPatch.cs` | Packed-up traps (and setting them back down, 0.9.0: the client despawns the held item with `DespawnHeldObject` and sends `setdown`; the host spawns the game's own trap prefab at the player's feet with their camera yaw, switches it off with `ToggleTurretServerRpc`/`ToggleMineServerRpc`, and on again after `SetDownDelay`; a landmine gets `EnemyTripsMine`; a `SetDownTrap` marker keeps the scrap value for the next pack-up); the Safe trap research for the game's and other mods' traps (`SafeTraps.cs`); the Broken robot scrap; resting height of spawned items |
| `Weapons/` | `Weapons.cs`, `Weapons.Hammer.cs`, `Weapons.Grenades.cs`, `Weapons.BatteryGuns.cs` | Weapon clones; Breaching Hammer; Frag Grenade, Stun grenade upgrade and Portable Mine; battery guns |
| | `ExactCharge.cs`, `FreezeRay.cs` | A battery gun's exact charge between syncs; freeze and shatter |
| `Upgrades/` | `VanillaUpgrades.cs`, `VanillaUpgrades.Cooldowns.cs`, `VanillaUpgrades.Shotgun.cs` | Vanilla upgrade levels, refresh and (stock) copies; cooldown patches and transpilers; shotgun shells and damage |
| `Integration/` | `Api.cs` | Public API for other mods |
| `Testing/` | `NoTestLogInRelease.cs` | Release-only no-op `TestLog` so shared code compiles without test code |
| | `SelfTest*.cs`, `TestLog.cs`, `DebugCommands.cs` | **Debug builds only** (removed from Release by the csproj) |

### Modded scrap: tags and matching
All scrap can be researched. Tags are resolved in this order, stopping at the first source that has any:
1. Other mods' `CompanyRnD.json` files and the `ExtraTags` setting.
2. Built-in patches for popular scrap mods: `src/CompanyRnD/Resources/scrap_patches.json` (embedded; item names and tags only; `tools/check_scrap_patches.py` checks them).
3. Guesses from the item's name (word lists in `Catalog`).

Any item a recipe names is matched by name. If that gives a piece of scrap no project that never runs out, it also counts as the **closest vanilla scrap** (`Data/ScrapMatch.cs`: name words and spelling, conductive metal, two-handed). It's never matched to the Apparatus, Shotgun or Kitchen knife. The result is deterministic for the same mods and tags.

Mods can choose their scrap's uses by shipping `CompanyRnD.json` anywhere in their plugin folder:
```json
{ "items": { "Golden Spoon": ["metal"], "Leaf Blower": ["air", "noisy"] } }
```
Built-in gear tags: `air`, `metal`, `soft`, `disguise`, `light`, `navigation`, `optics`, `floaty`, `electronic`, `noisy`, `chemical`, `explosive`, plus one per vanilla gear item (`digging`, `blade`, `lighting`, `speech`, `music`, `engine`, `climbing`, `lock`, `medicine`, `signal`, `paint`, `garden`, `thrown`, `precious`, `gun`).

### Assets
- `companyrnd` (AssetBundle, ~9.8 MB) ships next to the DLL. Built headlessly by `unity-project/Assets/Editor/BundleBuilder.cs` (Unity **2022.3.62f2**, the game's version) from `unity-assets/`.
- Robot colours are painted at runtime from the factory texture and a paint mask (R panels, G trim, B metal), with the same maths as `tools/robot_palettes.py`; 164 built in.
- Items without their own model borrow a vanilla item's model, tinted, once the game's items exist.

## Patched game methods
Generated from the **Release** DLL (0.5.5) with a Mono.Cecil inventory of Harmony attributes, and cross-checked by hand against every `[HarmonyPatch]` in the non-test source files (55 patch methods in both; 54 since `ShipLandedPatch` was removed with `GlobalPriceMultiplier` on 2026-12-05, not yet re-inventoried from a DLL). The rebuilt DLL gives the same inventory as the one in `release/CompanyRnD-0.5.5.zip`. There are **no MonoMod hooks** and no manual `Harmony.Patch` calls. Patches use default priority except where noted. "Can skip original" means the prefix returns `bool`; each one returns `false` only in the case described.

**52 game methods, 59 patches** (0.17.0 added 2 for Safe Spike Traps; 0.16.0 added 4 for Safe Landmines and Safe Turrets; 54 before 0.14.1), plus the patches on other mods' traps listed under Integrations, made only when that mod is installed. `PlayerControllerB` is `GameNetcodeStuff.PlayerControllerB`. Coroutine targets are patched on their compiler-generated `MoveNext` (`AccessTools.EnumeratorMoveNext`).

| # | Game method | Patch | Patch method (`CompanyRnD.`) | Why |
|---|---|---|---|---|
| 1 | `DeleteFileButton::DeleteFile` | Postfix | `DeleteSavePatch.Postfix` | Delete R&D data files whose game save was deleted in the menu |
| 2 | `DoorLock::Update` | Postfix | `VanillaUpgrades/LockPickPatch.Postfix` | Lockpicker cooldown track: run `lockPickTimeLeft` down faster |
| 3 | `EnemyAI::CheckLineOfSightForClosestPlayer` | Postfix | `LowProfilePatch.Closest` | Low Profile / Shade Cloak / spore cloud: null the closest player if hidden or beyond the reduced range |
| 4 | `EnemyAI::CheckLineOfSightForPlayer` | Postfix | `LowProfilePatch.One` | Low Profile / Shade Cloak / spore cloud: return null if the seen player is hidden or beyond the reduced range |
| 5 | `EnemyAI::GetAllPlayersInLineOfSight` | Postfix | `LowProfilePatch.All` | Low Profile / Shade Cloak / spore cloud: remove hidden players from the returned array |
| 6 | `EnemyAI::GetAllPlayersInLineOfSightNonAlloc` | Postfix | `LowProfilePatch.AllNonAlloc` | Low Profile / Shade Cloak / spore cloud: compact hidden players out of the caller's array and lower the count |
| 7 | `EnemyAI::HitEnemyOnLocalClient` | Prefix | `FreezeRay/ShatterPatch.Prefix` | Double `force` on hits against a frozen enemy (Freeze Ray shatter) |
| 8 | `GameNetworkManager::SaveGame` | Prefix | `StorageSavePatch.Prefix` | Write Company storage alongside the game's save, so a crash or quit can't lose or double stored items |
|  | `GameNetworkManager::SaveGame` | Postfix | `SavePatch.Postfix` | Host: save R&D state (and pending dropship orders) whenever the game saves |
| 9 | `GameNetworkManager::Start` | Prefix | `Weapons/MakeCopiesPatch.Prefix` | Clone the shovel/stun grenade prefabs into Breaching Hammer, Frag Grenade and Portable Mine and register kits, before LethalLib hands its prefab list to the network |
| 10 | `GrabbableObject::FallToGround` | Postfix | `SpawnedHeightPatch.Postfix` | Add the 4 cm the game adds on a player drop, also for our items that fall after spawning |
| 11 | `GrabbableObject::LateUpdate` | Postfix | `BrokenRobotHoldHigher.Postfix` | Lift a held Broken robot 0.18 m (world up) after the game positions held items |
| 12 | `ItemDropship::LandShipOnServer` | Postfix | `Delivery/LandPatch.Postfix` | Host: move queued `CRD STORE` orders aboard the landing dropship |
| 13 | `ItemDropship::OpenShipDoorsOnServer` | Prefix | `Delivery/OpenPatch.Prefix` | Remember whether this call really opens the doors (`__state`) |
|  | `ItemDropship::OpenShipDoorsOnServer` | Postfix | `Delivery/OpenPatch.Postfix` | Host: spawn our ordered items at the dropship's item spots, as the game does for its own |
| 14 | `ItemDropship::ShipLeave` | Postfix | `Delivery/LeavePatch.Postfix` | Host: items nobody collected are lost (as vanilla); tell everyone |
| 15 | `ItemDropship::Update` | Postfix | `Delivery/UpdatePatch.Postfix` | Host: run the vanilla dropship timer when only `CRD STORE` orders are waiting |
| 16 | `KnifeItem::HitKnife` | Postfix | `VanillaUpgrades/KnifePatch.Postfix` | Kitchen knife cooldown track: move `timeAtLastDamageDealt` back so the next damaging hit comes sooner |
| 17 | `Landmine::Detonate` | Prefix (can skip original) | `SafeTraps.SparePlayers.Prefix` | Safe Landmines (0.16.0): a researched mine plays the game's sound and shake and hurts monsters and chains to other mines like the game's blast, but skips players; returns false only for those mines |
| 18 | `Landmine::OnTriggerEnter` | Prefix (can skip original) | `SafeTraps.NoPlayerTrigger.Prefix` | Safe Landmines: players, bodies and dropped items don't press a researched mine (monsters do: `SafeTraps.Tick` on the host, and `Weapons.EnemyTripsMine` on set-down ones) |
| 19 | `Landmine::OnTriggerExit` | Prefix (can skip original) | `SafeTraps.NoPlayerTrigger.Prefix` | Same, for stepping off |
| 20 | `PatcherTool::ScanGun` (coroutine `MoveNext`) | Transpiler | `VanillaUpgrades/ZapScanPatch.Transpiler` | Zap gun effect track: scan waits shortened via `VanillaUpgrades.Wait` |
| 21 | `PatcherTool::beginShockGame` (coroutine `MoveNext`) | Transpiler | `VanillaUpgrades/ZapLockOnPatch.Transpiler` | Zap gun effect track: lock-on waits shortened via `VanillaUpgrades.Wait` |
| 22 | `PlayerControllerB::Crouch_performed` | Prefix (can skip original) | `MenuCrouchPatch.Prefix` | No crouching while the bench menu is open (skips original) |
| 23 | `PlayerControllerB::DamagePlayer` | Prefix | `DamagePatch.Prefix` | Local player only: scale `damageNumber` by Featherfall (fall/gravity damage) and Plating (researched passives count for every player, see `Effects.ResearchedLevel`) |
| 24 | `PlayerControllerB::Jump_performed` | Prefix (can skip original) | `MenuJumpPatch.Prefix` | No jumping while the bench menu is open (skips original) |
| 25 | `PlayerControllerB::SetHoverTipAndCurrentInteractTrigger` | Postfix | `HoverTipPatch.Postfix` | Show the bench/trap prompt in the game's own crosshair hover tip |
| 26 | `PlayerControllerB::Update` | Prefix | `Exoskeleton.Prefix` | Owner only: temporarily lower `carryWeight` for the Hoarding Exoskeleton during the update |
|  | `PlayerControllerB::Update` | Postfix | `Exoskeleton.Postfix` | Restore the real `carryWeight`, carrying over any pick-up/drop made during the update |
| 27 | `QuickMenuManager::OpenQuickMenu` | Prefix (can skip original) | `MenuEscPatch.Prefix` | While the bench menu is open, Esc closes it instead of opening the pause menu (skips original) |
| 28 | `RadarBoosterItem::Update` | Postfix | `VanillaUpgrades/RadarFlashPatch.Postfix` | Radar-booster cooldown track: run `flashCooldown` down faster |
| 29 | `RoundManager::DespawnPropsAtEndOfRound` | Prefix | `StorageDespawnPatch.Prefix` | Host: before the game deletes items outside the ship at the Company, record each one (name, prefab network hash since 0.19.10, value, pose, item data) for `CompanyStorage` |
| 30 | `RoundManager::PlayAudibleNoise` | Prefix | `HushedStepsPatch.Prefix` | Shrink `noiseRange`/`noiseLoudness` of noises made within 1.5 m of a player with Hushed Steps |
| 31 | `RoundManager::SpawnScrapInLevel` | Prefix | `Rules/ScrapPatch.Prefix` | Re-apply per-item scrap spawn rules (our scrap on/off) right before scrap is placed, in case another mod rebuilt the moon's lists |
| 32 | `RoundManager::waitForScrapToSpawnToSync` | Prefix | `BrokenRobotOnEveryMoon.Prefix` | Host, `Priority.Last`, before the scrap is synced: the first Broken robot the game spawned is despawned and respawned with the same value at a scrap spot 4 to 30 m (walking) inside the main entrance (`NearEntrance`), replacing its entry in the array (any others are left where they are); if there's none, one is spawned by the main entrance and appended (skipped at the Company; the guaranteed one also when repair is off) |
| 33 | `ShipBuildModeManager::PlaceShipObject` | Postfix | `BuildModePatches.Placed` | Record furniture placed outside the ship at its Company position (`CompanyDecor`) |
| 34 | `ShipBuildModeManager::PlayerMeetsConditionsToBuild` | Postfix | `BuildModePatches.Conditions` | Allow build mode outside the ship while landed at the Company (within 80 m of the ship) |
| 35 | `ShipBuildModeManager::StoreShipObjectClientRpc` | Postfix | `BuildModePatches.Stored` | Forget the Company position of furniture that was put in storage |
| 36 | `ShotgunItem::ItemInteractLeftRight` | Transpiler | `VanillaUpgrades/ShellsReloadCheck.Transpiler` | Shotgun: `shellsLoaded < 2` reload check becomes `< MaxShells()` |
| 37 | `ShotgunItem::ReloadGunEffectsClientRpc` | Transpiler | `VanillaUpgrades/ShellsReloadRpc.Transpiler` | Shotgun: the 2-shell clamp in the reload RPC becomes `MaxShells()` |
| 38 | `ShotgunItem::ShootGun` | Transpiler | `VanillaUpgrades/ShellsShoot.Transpiler` | Shotgun: replace the hard-coded 2-shell clamp with `MaxShells()` and route `IHittable.Hit` through `HitHarder` (+1 damage per effect level, player-held guns only) |
| 39 | `ShotgunItem::reloadGunAnimation` (coroutine `MoveNext`) | Transpiler | `VanillaUpgrades/ShellsReloadAnim.Transpiler` | Shotgun: the 2-shell clamp in the reload coroutine becomes `MaxShells()` |
|  | `ShotgunItem::reloadGunAnimation` (coroutine `MoveNext`) | Transpiler | `VanillaUpgrades/ShotgunReloadPatch.Transpiler` | Shotgun cooldown track: each `new WaitForSeconds(t)` becomes `VanillaUpgrades.Wait(t, this, "v_shotgun")` |
| 40 | `Shovel::HitShovel` | Postfix | `Weapons/HammerPatch.Postfix` | Breaching Hammer (local holder): sphere-cast ahead and unlock a locked door it hit |
| 41 | `Shovel::reelUpShovel` (coroutine `MoveNext`) | Transpiler | `VanillaUpgrades/ShovelSwingPatch.Transpiler` | Shovel cooldown track: swing waits shortened via `VanillaUpgrades.Wait` ((stock) copies stay vanilla) |
| 42 | `SpikeRoofTrap::OnTriggerStay` | Prefix (can skip original) | `SafeTraps.NoCrush.Prefix` | Safe Spike Traps (0.17.0): a researched spike trap's slam skips players; monsters and bodies as in the game |
| 43 | `SpikeRoofTrap::Update` | Prefix (can skip original) | `SafeTraps.LaserForMonsters.Prefix` | Safe Spike Traps: a researched laser-triggered trap skips the game's player laser; on the host, a monster in the laser (enemy layer, 4.4 m, as the game's) slams it through the game's own `SpikeTrapSlam` + `SpikeTrapSlamServerRpc`. Timed traps run the game's code |
| 44 | `StartOfRound::ShipHasLeft` | Postfix | `ShipLeftPatch.Postfix` | Host: close the cancel window on bench research, count down one-moon effects (not when leaving the Company), save and broadcast |
| 45 | `StartOfRound::Start` | Postfix | `StartPatch.Postfix` | One postfix since 0.14.1 (was three), each part in its own try: session start (host loads the R&D save, clients start empty and wait for the host's state; storage/rules/delivery reset; named messages); the stations' shader swap and the Broken robot's borrowed look; usable gear without its own model borrows (and tints) a vanilla item's model |
| 46 | `StartOfRound::SyncShipUnlockablesClientRpc` | Prefix + Finalizer | `JoinSyncPatch.Prefix` / `.Finalizer` | On a joining player's game (not the host): mark the host's join sync, so the `PlaceShipObject` calls inside it don't count as moves and furniture standing at the Company keeps its record and stays hidden while away; the finalizer always clears the mark |
| 47 | `StartOfRound::playersFiredGameOver` | Prefix | `FiredPatch.Prefix` | Apply the `[Getting fired]` settings (gear, upgrades, research in progress, orders) |
| 48 | `StunGrenadeItem::ExplodeStunGrenade` | Prefix (can skip original) | `Weapons/MineArmsPatch.Prefix` | `Priority.First`; Portable Mine only: skip the explosion, host places a real landmine where it lies, and the empty casing stays to be reloaded (`Weapons.Spent`; returns false). Other grenades run normally |
|  | `StunGrenadeItem::ExplodeStunGrenade` | Prefix | `Weapons/GrenadePatch.Prefix` | Note whether this is the real explosion; flag a Frag Grenade so the flash is suppressed |
|  | `StunGrenadeItem::ExplodeStunGrenade` | Finalizer | `Weapons/GrenadePatch.Finalizer` | Always clear the frag flag, even if the original throws |
|  | `StunGrenadeItem::ExplodeStunGrenade` | Postfix | `Weapons/GrenadePatch.Postfix` | Frag Grenade: `Landmine.SpawnExplosion` scaled by level, then the empty casing stays to be reloaded (`Weapons.Spent`). Vanilla Stun grenade: upgraded wider/longer stun |
| 49 | `StunGrenadeItem::StunExplosion` | Prefix (can skip original) | `Weapons/NoFlashPatch.Prefix` | Skip the stun flash while a Frag Grenade is exploding (returns false only then) |
| 50 | `Terminal::ParsePlayerSentence` | Prefix (can skip original) | `TerminalCommands.Parse` | Handle `CRD` commands (and `RND`, the old word, kept as another name) and our own CONFIRM/DENY page; returns false (skips the original) only for those, true for everything else Since 0.15.0 it runs before Reserved Item Slot Core (`HarmonyBefore`): while slots are researched, its RESERVED page/purchase is answered here. |
| 51 | `Terminal::Start` | Postfix | `TerminalCommands.AddToHelp` | Add one `CRD` line to the terminal's HELP page (0.20.0; before, three lines), and to the start screens (`specialNodes[1]`, `[13]`) when they list commands |
| 52 | `Turret::CheckForPlayersInLineOfSight` | Prefix (can skip original) | `SafeTraps.NoPlayerTarget.Prefix` | Safe Turrets (0.16.0): a researched turret never finds a player, so it neither targets nor hurts one. `SafeTraps.Tick` (every frame, not a patch) aims it at monsters and, on the host, switches it to firing and hits the monster |

**0.20.4 added** (not yet in the numbered inventory above): `Turret::Update` prefix + finalizer (`SafeTraps.GuardTurretUpdate`, priority First, before Fair AI) and `PlayerControllerB::DamagePlayer` / `KillPlayer` prefixes (`SafeTraps.NoTurretDamage`): while a Safe Turret's Update runs, the local player can't be hurt, in any turret mode. With Fair AI installed, a prefix on its `TurretAIPatch.CheckForPlayersInLOS` (`SafeTraps.FairAiNoPlayer`, by reflection) so its turrets see no players.

**0.20.0 added** (not yet in the numbered inventory above): `GameNetworkManager::SaveItemsInShip` prefix (`Bought.SavePatch`); `StartOfRound::LoadShipGrabbableItems` prefix + finalizer (`Bought.LoadPatch`); `Unity.Netcode.NetworkObject::Spawn` postfix (`Bought.SpawnPatch`, does nothing outside the ship-item load); `ItemDropship::OpenShipDoorsOnServer` prefix (`Priority.First`) + postfix (`Priority.Last`) (`Bought.DropshipPatch`); `Terminal::LoadNewNodeIfAffordable` prefix, can skip original (`ShipUnlocks.BuyPatch`: returns false only for a ship upgrade that is research and not on the ship yet); `Terminal::TextPostProcess` postfix (`ShipUnlocks.PagePatch`). With ShipInventoryUpdated installed, two manual patches made at the first lobby: `ShipInventoryUpdated.Scripts.ChuteStore::StoreHeldItem` prefix and `ChuteRetrieve::SpawnItemServer` postfix (`Bought.Chute`).

**Also patched** (not yet in the numbered inventory above): `PlayerControllerB::Update` postfix (`UsedUp.WatchPatch`: the local player's twice-a-second check for hands left holding nothing); `StartOfRound::ReviveDeadPlayers` and `StartOfRound::OnShipLandedMiscEvents` postfixes (`UsedUp.RevivePatch`, `UsedUp.LandPatch`: the same check for every player on revive and on landing); `StunGrenadeItem::ItemActivate` prefix (`Weapons.SpentUsePatch`, priority First: an empty casing reloads from a carried refill and is never thrown) and `StunGrenadeItem::SetControlTipForGrenade` prefix (`Weapons.SpentTipPatch`: an empty casing's tip says what it takes).

Not in Release builds: `Testing/TestLog.cs` adds logging postfixes/prefixes on `EnemyAI.HitEnemyOnLocalClient`, `EnemyAI.KillEnemy`, `EnemyAI.SetEnemyStunned`, `PlayerControllerB.DamagePlayer`, `PlayerControllerB.KillPlayer`, `Landmine.Detonate`, `Landmine.ToggleMineEnabledLocalClient`, `Turret.ToggleTurretEnabledLocalClient`, `DoorLock.UnlockDoor`, `ShotgunItem.ShootGun` and `ShotgunItem.ReloadGunEffectsClientRpc`, and `Testing/DebugCommands.cs` patches `HUDManager.SubmitChat_performed`. These exist only in Debug builds.

Value changes that are **not** patches: `VanillaUpgrades.Refresh` (every 2 s from `Runner`) writes `Shovel.shovelHitForce`, `KnifeItem.knifeHitForce`, flashlight bulb range/intensity, `JetpackItem.jetpackAcceleration`, `WalkieTalkie.recordingRange` and `Item.batteryUsage`, keeping the vanilla base values to restore when an upgrade is turned off; ladders and the held TZP/spray/weed-killer can are slowed in `Tick`.

## Integrations and API for other mods
- **LethalLib (hard):** network prefabs, scrap and item registration.
- **Fair AI (soft, 0.20.4):** Fair AI runs turrets with its own `Turret.Update` and its own player check, which skipped the Safe Turrets patch on `CheckForPlayersInLineOfSight`. `SafeTraps.FairAi` patches its `TurretAIPatch.CheckForPlayersInLOS` so a Safe Turret sees no players, and the `Turret.Update` guard stops any damage to players whichever mod runs the turret.
- **Extermination Crew (soft, 0.20.5):** while its `Api.SafeTrapsSpareMasked` is true (EC 0.4.44, `Masked like players/SafeTrapsSpareMasked`, the host's value), every safe trap spares the Masked (`MaskedPlayerEnemy` and its subclasses) as it spares players: `SafeTraps.Spared` takes them out of the monsters safe turrets aim at and that set off safe mines, modded mines, corrosion and peels; the safe mine blast and safe spike slam skip them; a prefix on `EnemyAI.HitEnemyOnLocalClient` stops hits on them while a Safe Turret runs or a safe modded mine blows; Fair AI's `CheckForEnemiesInLineOfSight` and its mine triggers (`MineAIPatch`, `SurfacedMinePatch`) skip them at safe traps. Without EC 0.4.44 the Masked are monsters to the safe traps, as before.
- **Extermination Crew (soft, 0.19.5):** `ExterminationCrew.Api.IsTrap(EnemyType)`, found by reflection on first use. A mob it calls a trap (can't move at all: Vile Vending Machine, Spark Tower, Tour Bus) is left out of `SafeTraps.Living()`, so safe turrets never target it and it never sets off a safe trap.
- **LethalConfig (soft):** `LethalConfigSupport` adds every entry with the matching control (sliders for ranged floats, dropdowns for enums, checkboxes, text fields). LethalConfig types are only touched inside a `NoInlining` method after checking `Chainloader.PluginInfos`, so the mod runs the same without it. `Plugin.Awake` passes every key as live except `Upgrades/BuyStockVersion` and `Modded scrap/ExtraTags`, the only two read once at start (since 0.5.6, unreleased); everything else is read each time it is used, so LethalConfig doesn't ask for a restart.
- **`CompanyRnD.Api`** (public, stable names, safe to call by reflection; the read-only calls on the host after a save is loaded):
  - **Moving a store unlock to research (for Pegasus, Swimming Lessons and the like):** what a mod needs is two calls, both here since 0.6.3. In its plugin's `Awake`, with `[BepInDependency("nine78.companyrnd", BepInDependency.DependencyFlags.SoftDependency)]` so Company R&D has loaded first, call `CompanyRnD.Api.AddUnlock("pegasus.flyback", "Ship homing", "Your horse flies itself back to the ship.", new[] { "navigation" })`; then, wherever the feature checks whether it's unlocked, call `CompanyRnD.Api.IsResearched("pegasus.flyback")` (every game: on a client it's the host's research as last sent). Keep the calls in a separate class or a `NoInlining` method so the mod still loads without Company R&D, or call them by reflection (`Type.GetType("CompanyRnD.Api, CompanyRnD")`; the names won't change). Take the unlock out of your own store while it's research. Optional: `Api.SetSection(id, "gear")` for its `CRD PROJECTS` section, `Api.HasProject(id)` to see it was added, `Api.GetLevel(id)` (1 once researched) if it should grow later with `AddLevels`. Nothing else is needed: the project is saved, synced, shown on the terminal and researched at the benches like Company R&D's own.
  - `bool AddUnlock(string id, string name, string effect, string[] tags, string[] items = null)`: another mod adds a one-level research project for the whole crew (call in its Awake, with Company R&D as a soft dependency). Scrap with one of the tags, or one of the items by name, feeds it. False if the id is taken. One of the two calls here that change anything (since 0.6.3, for our mods' "research it with Company R&D" options).
  - `bool AddItemGear(string id, string name, string effect, string[] tags, string[] items, string spawnItem, int basePrice, string requires)` (0.12.0): another mod adds a research project that, once done, sells one of its items in CRD STORE (`spawnItem` = the item's name, at `basePrice` credits). `requires` names a project that must be researched first (or null). False for an empty id, name or item, a negative price, a taken id or an unknown `requires`. It doesn't take the item off the game's own store: the calling mod does that.
  - `bool AddItemGear(..., string requires, int maxLevel)` (0.13.0): the same, but the project can be researched further after the unlock, up to `maxLevel`; read the level with `GetLevel`.
  - `bool SetStoreSection(string id, string section)` (0.20.1, optional): the Store Sections section for an item-gear project's line on the game's STORE page (`TOOLS`, `ARMOR`, `WEAPONS`, which Store Sections splits into MELEE, GUNS or EXPLOSIVES by name, or a section your mod added with Store Sections' `AddSection`). Without it the line goes where Store Sections sorts the item (its parts, its name, your own `SetSection` for that item name). Every researched `AddItemGear` project is on the STORE page and `BUY <name>` works on it either way; this only picks the heading. Null or empty takes the choice back. False for an unknown id. Projects added with `AddUnlock` or `AddLevels` are crew-wide and never bought, so they aren't store lines.
  - `bool AddLevels(string id, string name, string effect, string[] tags, string[] items, int maxLevel, string requires)` (0.13.0): a crew project with no item, researched in levels up to `maxLevel` (Company Armor's wards). False if the id is taken or something needed is missing. Call it from your plugin's `Awake`.
  - `int GetLevel(string id)` (0.13.0): 0 if the project isn't researched (or is turned off), else its level, never above the cap. On a client, the host's research as last sent.
  - `bool SetMaxLevel(string id, int maxLevel)` (0.14.0): changes the cap of a project added with `AddLevels` (0 = no cap; `AddLevels` takes 0 too). Levels already researched stay in the save.
  - `bool TurnOff(string id, bool off)` (0.14.0): turns any project off (or back on) as if its setting were off; the host's call counts and is sent to the clients. Progress comes back when it's on again. `bool IsOn(string id)` reads it.
  - `bool HideProject(string id, string reason)`, `bool ShowProject(string id, string reason)`, `string[] HiddenBecause(string id)` (0.19.2): hide a project the way `TurnOff` does, but with a reason per mod. The project stays hidden while any mod still has a reason, so another mod turning the same project back on (`TurnOff(id, false)`, or `ShowProject` with its own reason) can't undo it; `TurnOff` is one switch shared by every mod. The id may be a project added later. Kept in `Rules.hiddenByMods` and added to the rule set's turned-off gear, so it reaches the clients the same way. Used by No Locked Doors (the lockpicker upgrades).
  - A project added with no tags and no items gets its share of scrap from the even spread (0.14.0): the average number of kinds of scrap per project.
  - `bool IsResearched(string id)`: has the crew researched that project (on a client, the host's research as last sent).
  - `bool HasProject(string idOrName)` (0.18.0): is there a project with that id, or that name (letters and digits, case ignored)? Turned-off projects count, unlike `IsOn`.
  - `string[] ProjectsFedBy(string itemName)` (0.18.0): the ids of the projects (turned on) that item can research at a bench, the same list the bench offers.
  - `bool SetLevel(string id, int level)` (0.18.0, host only): 0 = locked, 1 = unlocked, higher = effect level (capped); saved and sent to everyone. False on clients, for unknown ids, robot repair and vanilla upgrades. For admin/debug commands and other mods' self-tests.
  - `bool SetSection(string id, string section)` (0.18.0): `offense`, `defense` or `gear`, the section `CRD PROJECTS` lists another mod's project in.
  - **Company storage** (0.18.0, for mods that keep their own things at the Company, like Pegasus): `bool AtCompany`; `bool KeepsItemsAtCompany` (always true for now: read it rather than assume it); `bool KeepsStorageWhenFired` (the `Getting fired` / `KeepScrap` setting); `event Action StorageRestored` (host only, once a visit, after the stored items are put back about 1.5 s after the Company loads, also when there was nothing to put back or putting back failed); `event Action<bool> StorageFired` (host only, when the crew is fired, after the storage is dealt with; the argument says whether it was kept). Each handler is called on its own, so one mod's error doesn't stop the others.
  - **Things moved with B at the Company** (0.19.11): `bool AddMovable(string id, GameObject obj, string name)`, called on every game each time the object is made at the Company (it needs a collider). Players move it like a bench (`Stations/Movables.cs`: look at it empty-handed within 3 m, B; it follows the look, R rotates 45 degrees, B or a click places, Tab or Esc cancels; `AnyoneCanUse` applies). Placing sends `moveother` (the id in `Name`, x, y, z, yaw in `Pos`); the host keeps it in `SaveState.Movables` and sends the state to everyone, and `Movables.Tick` puts every game's copy there each frame at the Company. Never moved: it stays where its mod put it. `void RemoveMovable(string id)` stops it (destroyed objects are forgotten by themselves; the saved spot stays); `bool GetMovedSpot(string id, out Vector3 position, out float yaw)` reads the saved spot. Used by Cosmetics As Scrap's re-roll machine.
  - **Bought items and money scrap** (0.20.0): `bool IsBought(Object item)` (a GrabbableObject, or its GameObject or a component on it; every game); `bool MarkBought(Object item)` (host: for an item your mod sold for credits and spawned itself, not through the dropship, which is marked already); `void AddMoneyScrap(string itemName)` (from your Awake: an item that is money, never researchable); `bool IsMoneyScrap(string itemName)`.
  - `string[] GetCarriedGear(bool includeLocked)`: item names of carried gear as `CRD STORE` sells it (turned on; unlocked unless `includeLocked`).
  - `int GetPrice(string itemName)`: current `CRD STORE` price, 0 if not carried gear.
  - `bool HasCharge(string itemName)`: false for our gear whose battery bar shows cooldown; true for battery guns and anything not ours.
  Used by [Crew Expendable](https://github.com/9-7-8/LC_CrewExpendable).
- **`CompanyRnD.json`** (scrap tags) and **`CompanyRnD.colours.json`** (robot colours): any plugin can ship them.
- **Other creators' mods (0.15.0, queue 5hs; `Integration/OtherMods.cs`, `Integration/ReservedSlots.cs`):** each only when installed, each with its own `[Other mods]` setting (on by default; the host's value rides in the rule set as turned-off gear). No extra game patches.
- **Other mods' traps (0.17.0, queue 5ib; `Items/SafeTraps.cs`, `SafeTraps.Modded`):** a Safe research project per trap, each only when its mod is installed (found by plugin GUID and type name in that mod's own assembly, reached by reflection), all under `[Other mods] SafeModdedTraps`:
  - **Surfaced** (`Surfaced`): Safe Big Berthas (`Bertha`) and Safe Seamines (`Seamine`). Patches: `OnTriggerEnter` prefix (skipped while safe: these only react to players, bodies and items), `CreateExplosion` prefix + postfix (while a safe one explodes, the local player's `PlayerControllerB::DamagePlayer` is skipped by a prefix and their `externalForces` are put back). The host sets them off when a monster is inside their trigger (`ExplodeMineServerRpc`). Monsters are hit by Surfaced's own blast, so with Surfaced's `Kill Enemies` off a safe one hurts nobody.
  - **Bozoros** (`LethalMatt.Bozoros`, its traps built from itolib): Safe Banana Peels (`BozorosBananaPeel`) and Safe Gullible Writing (`GullibleWriting`). No patches: every client calls itolib's own `PlayerAttachable.EnableAttaching(false)` on the trap's parts and switches off its other itolib behaviours (not the placer). A monster on a safe peel slips: stunned for 2 s by the client that owns it, the peel's sound, and the host takes the peel away a second later.
  - **PSCP106** (`project_scp.scp_106`): Safe Corrosion (`SCP106.Scripts.SCP106Trap`). Patch: `OnTriggerEnter` prefix (skipped while safe). On the host, another monster (not SCP-106) walking into it takes 1 damage, once per trap.
  - **SCPequipment's Jailbird:** an entry in `WeaponResearch.All` (3 damage per charged hit, a swing of 0.93 s: $98 at the default calibration).
  - **Elite Flashlight:** project `eliteflashlight` (`Requires = "v_proflashlight"`; a vanilla upgrade as a requirement counts once any step of it is researched, `Research.RequirementMet`), sold in CRD STORE at the item's own price. While on, LethalLib's `Items.RemoveShopItem` takes it off the game's store at every lobby start (LethalLib re-adds removed items whenever a terminal wakes).
  - **Reserved Item Slots:** project `ris_<slot>` ("Utility belt: <slot>") per slot in `ReservedItemSlotData.allReservedItemSlotData`. The host sets Reserved Item Slot Core's `EnablePurchasingItemSlots` to true in memory only (`SaveOnConfigSet` off around it), so its slots start locked; `Runner` ticks `ReservedSlots.Tick` every 2 s and the host unlocks each researched slot with the mod's own `SendUnlockItemSlotUpdateToServer`. The terminal's RESERVED page (`[[[reservedItemSlotsSelectionList]]]`) and `RESERVED <slot>` are handled in our existing `TextPostProcess` and `ParsePlayerSentence` prefixes, which now run `HarmonyBefore` that mod.
- **LCGoldScrapMod (soft dependency, 0.20.0, `Integration/ShipUnlocks.cs`):** loads first (`BepInDependency` soft), so its plugin is known in `Plugin.Awake`. Its Directory-LOG, Cat o' Gold and Safe Box become research projects (above); their unlockable ids are read from its `StoreAndTerminal.directoryLogID`, `catOGoldID`, `safeBoxID` (set when its Gold Store is built, at the first terminal). Its scrap sold for credits (Gold Nugget, Gold Ore, Credits Card) comes by dropship, so it's marked bought; those three are also on the MoneyScrap list, so ones found on moons don't count either. Its tools, cosmetics and furniture are untouched.
- **KeepUnlocks (no code integration, checked 0.20.0):** it keeps ship upgrades through a firing by calling `BuyShipUnlockableServerRpc` itself after the reset; that never goes through the terminal, so the refusal doesn't touch it, and an upgrade it puts back counts as researched. With Company R&D's `[Getting fired] KeepUpgrades` on (the default), Company R&D puts researched upgrades back by itself anyway.
- **ShipInventoryUpdated (no dependency, 0.20.0):** bought items keep their mark through its chute (see above), and its chute can't go outside the ship at the Company.
- **Coroner:** no integration. The mod adds no new cause of death of its own; the Frag Grenade and Portable Mine use the game's landmine explosion.
- **Lategame Upgrades / More Company:** no code integration; tested alongside them (see the run table). Researched passive upgrades work crew-wide and for good, much like Lategame Upgrades' own upgrades; similar effects stack.

## Building
Requirements: .NET SDK 8; a Lethal Company install; a Thunderstore Mod Manager profile with BepInEx and LethalLib; LethalConfig.dll for the soft reference.

- `src/CompanyRnD/CompanyRnD.csproj` targets `netstandard2.1`, publicizes `Assembly-CSharp` (BepInEx.AssemblyPublicizer.MSBuild), and has no debug symbols (no local paths in the DLL).
- Reference paths at the top of the csproj: `GameManaged` (the game's `Managed` folder), `Profile` (read-only reference profile for BepInEx/Harmony/LethalLib), `LethalConfigDll` (override with an environment variable or `-p:LethalConfigDll=...`).
- **Configurations:** `Debug` compiles the self-test (`Testing/SelfTest*.cs`), `Testing/TestLog.cs`, `Testing/DebugCommands.cs` and `#if DEBUG` blocks. `Release` (what ships) removes those files and uses `Testing/NoTestLogInRelease.cs`.
- **Auto-deploy:** every build runs the `DeployToProfile` target, which copies the DLL and bundle into the `TestProfile` (`RnD-SelfTest`) profile unless `Lethal Company.exe` is running. Redirect it with `-p:TestProfile=<folder>` if you don't want that.
- `dotnet build -c Release` in `src/CompanyRnD`.
- `python tools/package_release.py` builds Release, decompiles the DLL with `ilspycmd` and **refuses to package** if any test class or marker string (`SelfTest`, `TestLog`, `[RNDTEST]`, `--rnd-selftest`, `crd help`, the `Debug` config section…) is found, then writes `release/CompanyRnD-<version>.zip` (manifest, icon, `release/README.md`, changelog, licence, credits, DLL and bundle). `--check` only builds and checks; `--dll PATH` checks a given DLL (pointing it at a Debug build must fail).
- **Models:** Blender 4.4 and Unity 2022.3.62f2. Unity-ready models are in `unity-assets/`; originals with source and licence in [`model-sources/`](model-sources/README.md). `tools/blender_robot_anim.py` poses robot animations and the curled-up broken robot; `tools/blender_bake_prop.py` bakes props (one mesh, small triangle budget, one small texture); `tools/glb_old_colours.py` and `tools/recolour_prop.py` prepare textures. `sh tools/build_all.sh` does props → bundle → mod (Unity Hub must be running; it won't install into a profile while the game runs).

## Testing
**Help test it with two players:** [how to test](https://9-7-8.github.io/company-rnd/test-logs/HOW-TO-TEST.html) gives the mods to install, who does what, and where to send the logs.

- **Played by hand:** early builds (0.1 to 0.2), by one player.
- **Our automated checks:** an in-game self-test on Lethal Company **v81**, one Windows PC, one player (the host). The last full self-test was on **0.14.0** (2026-12-09, a Debug build with Modpack Builder's Core essentials and Blame Finder installed): 233 of 233. The 0.14.0 release DLL is the same code without the test code; it passed the packaging check (no test code found) and the automated two-copy LAN smoke test.
- **Automated two-client LAN check of our items, 0.6.2 (2026-12-07, 5gj):** two copies of the game on one PC, with the Core essentials, Modpack Harmonizer 0.1.20 and Blame Finder, `--rnd-mp-items`: the host lays out one of each kind of our item; the client picks each up, carries it into the ship and drops it, and both sides check it's on the ship before and after take-off. With parent syncing left on, as in 0.6.1, the client logged 16 "Only the server can reparent NetworkObjects" errors; with 0.6.2: host 19 of 19, client 39 of 39, 0 errors. [Logs](test-logs/2026-12-07-5gj-items-lan/).
- **Automated two-client LAN check of Company furniture, 0.6.1 (2026-12-07, 5fi):** two copies of the game on one PC, with the Core essentials, Modpack Harmonizer 0.1.18 and Blame Finder, `--rnd-mp-decor`: the host places ship furniture outside at the Company; the client asks for the game's join sync at the Company and again once the ship is routed away; both check the piece keeps its record and is hidden away from the Company. With the fix turned off the client lost the record and saw the piece (2 checks failed), which is the reported bug; with the fix: host 8 of 8, client 11 of 11, 0 differences. [Logs](test-logs/2026-12-07-5fi-decor-lan/).
- **Automated two-client LAN check of 0.6.0 (2026-12-06):** two copies of the game on one PC, with the Core essentials and Blame Finder, `--rnd-mp` at the Company: the client picks up a Big bolt and hands it to the robot, the research finishes and waits, the client confirms it at the bench and the result is applied for both. Host 12 of 12, client 10 of 10, 0 differences between the two sides' facts; Blame Finder found no Company R&D errors. [Logs](test-logs/2026-12-06-0.6.0-core/lan/).
- **Automated two-client LAN checks (2026-12-02):** two copies of the game on one PC over LAN, driven by a test plugin, with 0.5.4: the client joined, the ship landed, the client died on the moon and was alive again in orbit, and both sides recorded the same facts. In a combined pack of all our mods the client couldn't join, which was traced to another of our mods (the Diversity v81 Patch). These are automated checks, not human play. [Logs](test-logs/).
- **Multiplayer hasn't been tested by people yet.** No one has played it with a second player; what the host sends to clients was only checked packed and unpacked inside one game, plus the LAN smoke test above.

### How a self-test run works
1. `sh tools/selftest.sh [profile]` builds **Debug**, copies it into a mod-manager test profile and starts the game through Steam with `--rnd-selftest`. It won't start while the game is open or when the PC is short on memory. The default profile, `RnD-SelfTest`, has only BepInEx, LethalLib and Company R&D.
2. The test driver (`Testing/SelfTest*.cs`) picks LAN and hosts on a throwaway save, the same way the Host button does.
3. **Experimentation** first: each battery weapon on a spawned Hoarding bug (0.19.4: put where the camera has a clear line to it, up to 3 tries in other directions, and fired only once the gun's own aim, `Weapons.Aim`, finds it; otherwise the check fails as "test setup: no clear shot", naming what was in the way), the Specimen Jar on a stunned one, every usable gadget outside and the LIDAR Pulse and Trap Jammer inside, the Relay Beacon (mark and return), the Recall Beacon (inside back to the ship), packing up a switched-off turret and landmine, take-off.
4. **In orbit:** every gear item spawns visibly; every kind of scrap has a project that never runs out; the game's own save and load of ship items is run on our items and gear keeps its uses; per-item settings are changed and put back; `CRD STORE` orders (a wrong total is refused, a real one is charged).
5. **The Company:** the robot standing there during the landing with no remembered spot (a new install), at the built-in spot; the landing reminder for a finished research left waiting (and none when nothing waits); fired before confirming under `Keep`, `Restart` and `Delete` (never applied); research start, unlock (a passive upgrade then works at once, permanently, for the crew), effect and cancel; making gear; the dropship bringing gear; an old kit adding nothing; Company storage; a full robot repair (pick up a real broken robot, hand it in, wait for deadline day, check the new robot researches, makes gear and is saved).
6. A moon again (with a high broken-robot chance, so the game spawns some itself): exactly one of the broken robots the game spawned is moved near an entrance (at least one is near one), and an old save's one-moon effect lasts through the Company and runs out after the next moon. The first moon also checks the guaranteed broken robot is near an entrance.
7. Every item with its own model is picked up and dropped: only that model may show, and it must rest on the floor. Screenshots go to `BepInEx/CompanyRnD-looks`.
8. The log is checked for Company R&D errors; results go to `BepInEx/CompanyRnD-selftest.txt` (first line `ALL PASSED` or `n FAILED`); the throwaway save is deleted and the game quits. It gives up after 15 minutes.

The test uses shortcuts a player can't: it spawns items and enemies and sends some requests itself (picking up a trap, using a kit, handing in a robot) instead of pressing keys. It can't judge looks, sounds or feel.

Other runs, started the same way with an extra word: `reload-crash` / `reload-quit` (`tools/reload_test.sh`: crash or quit during a Company visit, then reload and count every item), `reload-fired` / `reload-fired-deadline` (fired with the game's own ejection, then stored items, ship items and end dates checked), `arrivals` (battery guns fired empty at levels 0 to 10 against the bench's numbers; dropship and robot Flare Packs and 23 kinds of stored item rest on the ground after two trips), `wiki` / `wikiplay` (the game's own numbers and pictures; `tools/wiki_game_check.py` compares them with the wiki).

### Not tested
- **Anything with two or more people playing**, including a client seeing researched passive upgrades work for them, a client buying from `CRD STORE`, a client packing up traps, and the host's settings reaching a client over a real connection.
- **Real key presses** for picking up traps and handing in robots.
- **A real quota deadline** played through (the test uses the mod's own timer), and a new save in a used slot.
- **Monsters that walk or look** reacting to Hushed Steps, Low Profile, the Spore Bomb, Shade Cloak, Stasis Mine, Slime Trap and Music Box Decoy; Featherfall, Plating, Wayfinder, Fog Vision and Float Vest in real play.
- **Looks and feel** of the models in hand and on other players, and the effects list on screen.
- **Upgrade level 11 and above** against the wiki.
- **0.5.4's LethalConfig menu** in the game, and the 0.6.0 release DLL in the game (its Debug build was tested).

Details and the checklist are in [TESTING.md](TESTING.md); confirmed results in [docs/test-results.md](docs/test-results.md).

<details><summary>Every test run (70)</summary>

| Date | Mod version | Game | Players | Other mods installed | What was done | Result |
|---|---|---|---|---|---|---|
| 2026-11-27 | 0.1 to 0.2 (before release) | v81 | 1 | Dev test profile, with More Company | Four sessions played by hand, mostly on the Company moon and one on a moon; the mod's `[RNDTEST]` log lines were read afterwards | Research, storage, dropship, furniture, most gear and weapons worked. Found: the mod's stuns were ignored (fixed), and monsters can't walk on the Company moon |
| 2026-11-27 | 0.3.0 build | v81 | 1 | Dev test profile | First automated self-test (20 checks) | Found that a robot repair could stop research finishing that day; fixed in 0.3.1 |
| 2026-11-27 | 0.3.1 to 0.3.2 builds | v81 | 1 | RnD-SelfTest (none) | Self-test with a moon leg on Experimentation; several runs, exact count not recorded | Early runs hung on every moon landing because of how the test hosted (a test fault, fixed); last run 47 of 47 |
| 2026-11-28 | 0.4.0 | v81 | 1 | RnD-SelfTest (none) | Self-test with per-item settings | 62 of 62 |
| 2026-11-28 | 0.4.1 build (became 0.5.0) | v81 | 1 | RnD-SelfTest (none) | Self-test, plus old settings carried over | 62 of 62 |
| 2026-11-28 | 0.5.0 build | v81 | 1 | RnD-ScrapTest: Boom_Scraps, HSRScrapLIB, UsualScrap, ReindogAndFriends and their dependencies | Self-test with 255 kinds of scrap (186 modded) | 62 of 63; one scrap mod patch failed (fixed) |
| 2026-11-28 | 0.5.0 build | v81 | 1 | Test profile | Self-test with robot repair and trap pickup | 93 of 95: packed-up traps weren't found, because the mod's items were hidden from the game's own searches (fixed) |
| 2026-11-28 | 0.5.0 | v81 | 1 | RnD-SelfTest (none) | Self-test with robot repair, ship save and load, storage, trap pickup | 107 of 107 |
| 2026-11-28 | 0.5.1 build | v81 | 1 | RnD-SelfTest (none) | Self-test with `CRD STORE`, kits, effects list | 118 of 118 |
| 2026-11-28 | 0.5.1 build | v81 | 1 | RnD-SelfTest (none) | Self-test with the new models (run 1 of 3) | 132 of 132 |
| 2026-11-28 | 0.5.1 build | v81 | 1 | RnD-SelfTest (none) | Self-test with the new models (run 2 of 3) | 135 of 135 |
| 2026-11-28 | 0.5.1 build | v81 | 1 | RnD-SelfTest (none) | Self-test with the new models (run 3 of 3) | 146 of 147: the Flare Pack couldn't be picked up off the floor (fixed) |
| 2026-11-28 | 0.5.1 build | v81 | 1 | RnD-SelfTest (none) | Self-test with replacement models | 152 of 152 |
| 2026-11-28 | 0.5.1 build | v81 | 1 | RnD-SelfTest (none) | Self-test with a broken robot on every moon and the scrap totals fix | 155 of 155 |
| 2026-11-28 | 0.5.1 | v81 | 1 | RnD-SelfTest (none) | Self-test with `Scope` and `GlobalPriceMultiplier` | 160 of 160 |
| 2026-11-28 | 0.5.2 | v81 | 1 | Crew Expendable 0.1.0 (CE-SelfTest-RnD) | Crew Expendable's self-test using `CompanyRnD.Api` | 81 of 81 |
| 2026-11-28 | 0.5.2 | v81 | 1 | Crew Expendable 0.1.0 (CE-SelfTest-RnD) | The same, with gear choosing | 83 of 83 |
| 2026-11-28 | 0.5.2 | v81 | 1 | Copy of a 171-plugin modpack, with Crew Expendable and Suit Tailor | Crew Expendable's full-pack test on Experimentation | 60 of 63; the failures were Crew Expendable's and other mods', not Company R&D's |
| 2026-11-28 | 0.5.2 | v81 | 1 | The same pack | Crew Expendable's full-pack retest | 63 of 64; the failure was another mod's items |
| 2026-11-29 | 0.5.3 build | v81 | 1 | Pegasus in a Jar | Pegasus test 4: pegasus checks, then the new bench at the Company | 77 of 77 |
| 2026-11-29 | 0.5.3 build | v81 | 1 | RnD-SelfTest (none) | Wiki run 1: item pictures and the game's numbers | 4 of 4 checks; the numbers matched the wiki up to level 10 except 4 real gaps (wiki fixed); found see-through Turret SMG and Disarmed turret models |
| 2026-11-29 | 0.5.3 build | v81 | 1 | RnD-SelfTest (none) | Wiki run 2: pictures retaken, level 11 | Numbers matched, including level 11 |
| 2026-11-29 | 0.5.3 build | v81 | 1 | RnD-SelfTest (none) | Wiki run 3: stored items | Stopped by low memory; showed Flare Packs spawning partly buried |
| 2026-11-29 | 0.5.3 build | v81 | 1 | RnD-SelfTest (none) | Wiki run 4: stored items over two trips, turret models | 18 of 18; turret models visible |
| 2026-11-29 | 0.5.3 build | v81 | 1 | Pegasus in a Jar | Pegasus wiki run with Company R&D | 82 of 84; both failures were the pegasus's |
| 2026-11-29 | 0.5.3 build | v81 | 1 | RnD-SelfTest (none) | Run 6 (`wikiplay`): gear in use, terminal pages, Flare Pack fix, scrap on 7 landings | 27 of 27 |
| 2026-11-29 | 0.5.3 build | v81 | 1 | Pegasus in a Jar | Run 7: pegasus test with Company R&D | 84 of 84 |
| 2026-11-29 | 0.5.3 build | v81 | 1 | RnD-SelfTest (none) | Run 14: full self-test with all the day's fixes | 160 of 160 |
| 2026-11-29 | 0.5.3 build | v81 | 1 | Pegasus in a Jar | Run 15: pegasus test with Company R&D | 87 of 87 |
| 2026-11-29 | 0.5.3 build | v81 | 1 | RnD-SelfTest (none) | Runs 16 to 19: stored items after a real crash and after quitting, each followed by a load check | All passed: nothing lost or doubled |
| 2026-11-29 | 0.5.3 build | v81 | 1 | RnD-SelfTest (none) | Run 20: being fired | 20 of 20; confirmed end dates stayed wrong after firing |
| 2026-11-29 | 0.5.3 build | v81 | 1 | RnD-SelfTest (none) | Runs 22 and 23: the end-date fix (Keep, then Restart on deadline day) | 26 of 26 and 27 of 27 |
| 2026-11-29 | 0.5.3 build | v81 | 1 | RnD-SelfTest (none) | Run 30: full self-test with the end-date fix | 160 of 160 |
| 2026-11-29 | 0.5.3 build | v81 | 1 | RnD-SelfTest (none) | Run 32 (`arrivals`): battery gun shots, resting heights | 15 of 20: battery guns had the wrong number of shots (fixed); the test's dropship order was wrong |
| 2026-11-29 | 0.5.3 build | v81 | 1 | RnD-SelfTest (none) | Run 33 (`arrivals`) with the fixes | 25 of 25 |
| 2026-11-29 | 0.5.3 build | v81 | 1 | Pegasus in a Jar | Run 39: pegasus test with Company R&D | 90 of 92; both failures were in the pegasus test |
| 2026-11-29 | 0.5.3 build | v81 | 1 | Pegasus in a Jar | Run 40: the same, test fixed | 91 of 91 |
| 2026-11-29 | 0.5.3 build | v81 | 1 | Pegasus in a Jar | Run 49: the same, on pegasus's final build | 91 of 91 |
| 2026-11-29 | 0.5.3 | v81 | 1 | RnD-SelfTest (none) | Run 57: full self-test on the release build | 160 of 160 |
| 2026-11-30 | 0.5.2 | v81 | 1 | Firing & Team Wipe Patcher, Lategame Upgrades and other mods (FTWP-All) | Patcher run 34: Company R&D's four settings for being fired | 64 of 64 |
| 2026-11-30 | 0.5.3 | v81 | 1 | Firing & Team Wipe Patcher and other mods (a patcher test pack) | Patcher runs 48 and 49: team wipe and being fired | 88 of 88 and 164 of 164 |
| 2026-11-30 | 0.5.3 | v81 | 1 | Firing & Team Wipe Patcher, Lategame Upgrades 3.14.3 and other mods | Patcher run 54: Company R&D's settings for being fired | 64 of 64 |
| 2026-12-04 | unreleased build (after 0.5.5) | v81 | 1 | RnD-SelfTest (none) | Self-test with finished research waiting to be confirmed and the deadline-day fix | 166 of 166 |
| 2026-12-04 | unreleased build (after 0.5.5) | v81 | 2 (automated LAN, one PC) | MP-CRD (none) | `--rnd-mp`: client hands a Big bolt in, confirms finished research at the robot (test-logs/2026-12-04-lan-mp-run1, -run2) | Run 1: host 11 of 12 (test timing), client 10 of 10; run 2: 12 of 12 and 10 of 10 |
| 2026-12-05 | unreleased build (after 0.5.5) | v81 | 1 | RnD-SelfTest (none) | Self-test of the playtest fixes: robot there during the landing, broken robots near entrances, permanent upgrades (test-logs/2026-12-05-selftest-playtest-fixes) | 167 of 167 |
| 2026-12-05 | unreleased build (after 0.5.5) | v81 | 1 | RnD-SelfTest (none) | Self-test with her morning answers (fired before confirming, landing reminder, one robot near the entrance) (test-logs/2026-12-05-selftest-5ba-run1) | 171 of 172: the robot moved near the entrance wasn't on walkable ground |
| 2026-12-05 | unreleased build (after 0.5.5) | v81 | 1 | RnD-SelfTest (none) | The same, on the next commit (test-logs/2026-12-05-selftest-5ba-run2) | 174 of 174 |
| 2026-12-05 | unreleased build (after 0.5.5) | v81 | 2 (automated LAN, one PC) | MP-CRD (none) + Blame Finder | `--rnd-mp` at the Company (test-logs/2026-12-05-lan-mp) | Host 12 of 12, client 10 of 10, 0 differences |
| 2026-12-06 | 0.6.0 build | v81 | 1 | Core essentials (More Company, Lategame Upgrades, LethalConfig, Coroner, Modpack Harmonizer 0.1.11 and the rest) + Blame Finder | Full self-test (test-logs/2026-12-06-0.6.0-core/selftest-run1) | 173 of 174: same spot as 2026-12-05 run 1, 18 m above the floor (fixed: such spots are skipped) |
| 2026-12-06 | 0.6.0 build | v81 | 1 | Core essentials + Blame Finder | Full self-test with the fix (test-logs/2026-12-06-0.6.0-core/selftest-run2) | 174 of 174; Blame Finder: no Company R&D errors outside the test code |
| 2026-12-06 | 0.6.0 build | v81 | 2 (automated LAN, one PC) | MP-CRD: Core essentials + Blame Finder | `--rnd-mp` at the Company (test-logs/2026-12-06-0.6.0-core/lan) | Host 12 of 12, client 10 of 10, 0 differences; Blame Finder: 2 errors, neither from Company R&D (LethalLevelLoader's transpiler, the game's own settings loader) |
| 2026-12-07 | 0.6.1 build | v81 | 2 (automated LAN, one PC) | MP-CRD: Core essentials, Modpack Harmonizer 0.1.18, Blame Finder | `--rnd-mp-decor` (5fi): the host places ship furniture outside at the Company; the client asks for the game's join sync at the Company and again after the ship is routed away; both check the piece's record and that it's hidden away from the Company (test-logs/2026-12-07-5fi-decor-lan, runs 1 to 3: the test itself was fixed twice) | Run 4, fix turned off (`--rnd-nofix-5fi`): client 9 of 11, the record deleted and the piece shown, as the other player saw. Run 5, with the fix: host 8 of 8, client 11 of 11, 0 differences; Blame Finder: no Company R&D errors |
| 2026-12-07 | 0.6.1 build | v81 | 1 | Core essentials, Modpack Harmonizer 0.1.18, Blame Finder | Full self-test, including the new effects-list descriptions (test-logs/2026-12-07-0.6.1-core/selftest-run1) | 171 of 175: the four battery-gun hits on a Hoarding bug had no effect (weapon code unchanged; passed on the next run) |
| 2026-12-07 | 0.6.1 build | v81 | 1 | Same | Full self-test, effects list moved below the health figure (test-logs/2026-12-07-0.6.1-core/selftest-run2) | 175 of 175; Blame Finder: no Company R&D errors outside the test code |
| 2026-12-07 | 0.6.2 code | v81 | 2 (automated LAN, one PC) | MP-5gj: Core essentials, Modpack Harmonizer 0.1.20, Blame Finder, Pegasus 0.3.1 | `--rnd-mp-items` (5gj) with parent syncing left on as in 0.6.1 (`--rnd-keep-parent-sync`): the host lays out 9 kinds of our items (teleporter core, thruster, gear, kit, specimen, sample, trap part, broken robot, weapon copy); the client picks each up, carries it into the ship and drops it; both check after take-off; the client picks one up again in orbit (test-logs/2026-12-07-5gj-items-lan/crd-before; run 1, crd-before-run1, had a test fault: the row ran into the ship) | Client: 16 "Only the server can reparent NetworkObjects" errors, one or two per item picked up (the bug); host 0 |
| 2026-12-07 | 0.6.2 code | v81 | 2 (automated LAN, one PC) | Same | `--rnd-mp-items` with the fix (crd-after) | Host 19/19, client 39/39, 0 reparent errors on either side; every item went with the ship |
| 2026-12-07 | 0.6.2 code | v81 | 1 | Core essentials, Modpack Harmonizer 0.1.20, Blame Finder | Full self-test (test-logs/2026-12-07-0.6.2-core) | 175/175 |
| 2026-12-08 | 0.7.0 release build | v81 | 2 (automated LAN, one PC) | MP-CRD070: Core essentials, Modpack Harmonizer 0.1.24, Blame Finder | Smoke test on Vow: menu, LAN join, land, client death, orbit (test-logs/2026-12-08-0.7.0-lan). Before it, the 0.7.0 code passed the full self-test, 187/187 (StartingRobots, pick-up tip, Api.AddUnlock) | 0 host/client differences, 0 reparent errors, no errors from Company R&D (only the game's known one for a client's body left on the moon) |
| 2026-12-09 | 0.8.0 code | v81 | 1 | Core essentials, Blame Finder | `--rnd-mines` (5ho): three landings on Offense in the mines (test-logs/2026-12-09-0.8.0-mines) | All passed: each landing had a broken robot, none in the first room (above the game's own line, the elevator top minus 4 m), the placed one on navmesh 11 to 19 m walk from the elevator's bottom; no errors from Company R&D |
| 2026-12-09 | 0.8.0 code | v81 | 1 | Core essentials, Blame Finder | `--rnd-weapons` (5he), no weapon mods (test-logs/2026-12-09-0.8.0-weapons) | 16/16: the price curve goes through the shovel ($30) and the shotgun ($666); Company Knife $65, Shotgun Shells $20, Company Shotgun $666; not in CRD STORE before research, listed after; each comes out as the game's item |
| 2026-12-09 | 0.8.0 code | v81 | 1 | Core essentials, Blame Finder, WiseWeapons, SCPWeapons | `--rnd-weapons` with both weapon mods (test-logs/2026-12-09-0.8.0-weapons-mods) | 28/28: Crowbar, Metal Pipe, Wooden Axe $30, Hand Grenade $24, Chef's Knife $65, Invincible Katana $5 added and spawned; 0 errors in the log |
| 2026-12-09 | 0.8.0 code | v81 | 1 | Core essentials, Blame Finder | Full self-test (test-logs/2026-12-09-0.8.0-full) | 187/187 |
| 2026-12-09 | 0.8.0 release build | v81 | 2 (automated LAN, one PC) | MP-CRD080: Core essentials, Blame Finder | Smoke test: menu, LAN join, land, client death, orbit (test-logs/2026-12-09-0.8.0-lan) | 0 host/client differences; no errors from Company R&D (3 known ones from LethalLevelLoader and the game) |
| 2026-12-09 | 0.9.0 code | v81 | 1 | Core essentials, Blame Finder | Full self-test with the new set-down checks (test-logs/2026-12-09-0.9.0-full; the run's header says 0.8.0 because the version number was raised after the build, same code) | 202/202: a packed-up turret and landmine go down at the player's feet facing their look, stay off for the delay, switch on, a landmine reacts to monsters, packing up again gives the same value |
| 2026-12-09 | 0.9.0 release build | v81 | 2 (automated LAN, one PC) | MP-CRD090: Core essentials, Blame Finder | Smoke test: menu, LAN join, land, client death, orbit (test-logs/2026-12-09-0.9.0-lan) | 0 host/client differences, 0 reparent errors, no errors from Company R&D |
| 2026-12-09 | 0.10.0 code | v81 | 1 | Core essentials, Blame Finder | Full self-test with the new scrap store checks (test-logs/2026-12-09-0.10.0-full; header says 0.9.0, the version number was raised after the build, same code) | 216/216: each Listed choice lists the right scrap, the price is 10x the top value and never below what it's worth, a wrong total is refused, the dropship brings two Large axles at the Company with normal values, researchable. Not run: an order made on a moon waiting for the Company |
| 2026-12-09 | 0.10.0 release build | v81 | 2 (automated LAN, one PC) | MP-CRD0100: Core essentials, Blame Finder | Smoke test: menu, LAN join, land, client death, orbit (test-logs/2026-12-09-0.10.0-lan) | 0 host/client differences, 0 reparent errors, no errors from Company R&D |
| 2026-12-09 | 0.11.0 code (store page) | v81 | 1 | Core essentials, Blame Finder | Full self-test with the game's-store checks (test-logs/2026-12-09-0.11.0-store; header says 0.10.0, the version number was raised after the build) | 221/221: unlocked gear is on the game's STORE page marked (Company R&D); BUY <name> 2 and the name alone order it; the game's own items stay the game's; it never touches the game's order list |
| 2026-12-09 | 0.11.0 code | v81 | 1 | Core essentials, Blame Finder | Full self-test with the even scrap spread checks (test-logs/2026-12-09-0.11.0-full) | 225/225: no project over twice the average (6 evened out, cap 7.2), named scrap still feeds its recipe, the same spread when worked out again, locked scrap keeps its projects, every scrap still has a project that never runs out |
| 2026-12-09 | 0.11.0 release build | v81 | 2 (automated LAN, one PC) | MP-CRD0110: Core essentials, Blame Finder | Smoke test: menu, LAN join, land, client death, orbit (test-logs/2026-12-09-0.11.0-lan) | 0 host/client differences, 0 reparent errors, no errors from Company R&D. The client didn't need the spread in this run, so only the host worked it out |
| 2026-12-09 | 0.12.0 code | v81 | 1 | RnD-WiderShip: Wider Ship 1.4.3, 2 Story Ship 2.2.17, Core essentials, Blame Finder | Full self-test with the ship box and item API checks | 233/233 (a first run had 232: the ship box check put the game in build mode with nothing being placed, which the game cancels at once; the check now runs the mod's step itself). The ship box keeps the bigger ship's size after placing at the Company; Api.AddItemGear's 6 checks pass |
| 2026-12-09 | 0.14.0 | v81 | 1 | RnD-SelfTest: Core essentials, Blame Finder | Full self-test | 233/233. The new API (no cap, SetMaxLevel, TurnOff, IsOn) and the spread for projects with no recipe were exercised by Lategame Research's self-test (63 projects, 2 kinds of scrap each) and its two-copy LAN test |
| 2026-12-09 | 0.13.0 | v81 | 1 | RnD-SelfTest: Core essentials, Blame Finder | Full self-test | 233/233. The new level API was also exercised by Company Armor's self-test (ward and boots levels read back) and its two-copy LAN test |
| 2026-12-09 | 0.12.0 code | v81 | 1 | Core essentials, Blame Finder | Full self-test (test-logs/2026-12-09-0.12.0-full) | 233/233 |
| 2026-12-09 | 0.12.0 release build | v81 | 2 (automated LAN, one PC) | MP-CRD0120: Core essentials, Blame Finder | Smoke test: menu, LAN join, land, client death, orbit (test-logs/2026-12-09-0.12.0-lan) | 0 host/client differences, no errors from Company R&D. A first run (…-lan-1-host-fell) had 4: the host was sent to a Cookie pan that had fallen out of the map and fell to its death (y -600); not this mod's doing (0.12.0 only changes placing at the Company and adds an API); the rerun was clean |
| 2026-12-10 | 0.16.0 code | v81 | 1 | Core essentials (incl. Reserved Item Slots), Blame Finder | Full self-test with the new Safe Landmines / Safe Turrets checks (test-logs/2026-12-10-0.16.0-full) | 243/243: a researched set-down turret never targets the player and shot a Hoarding bug, then went back to watching; a researched set-down landmine ignored the player stepping on and off, and its blast didn't hurt the player standing on it (earlier runs 240/242 and 242/243: test-order mistakes, fixed; a safe mine's blast no longer re-triggers itself) |
| 2026-12-10 | 0.17.0 code | v81 | 1 | Core essentials (incl. Reserved Item Slots), Blame Finder | Full self-test with the new safe-trap checks (test-logs/2026-12-10-0.17.0-full) | 250/250: a landmine nobody set down, once researched, was set off by a Hoarding bug and its blast spared the player 5 m away; a researched spike trap's slam didn't crush the player, and a laser-triggered one slammed for a Hoarding bug; no other mods' traps, so no modded projects were added |
| 2026-12-12 | 0.18.1 code | v81 | 1 | Core essentials (incl. Reserved Item Slots), Blame Finder | Full self-test with the new API and RND PROJECTS checks, Spoilers on and off (test-logs/selftest-0181.txt) | 261/262: every API and RND PROJECTS check passed; the one miss was a broken robot placed 35.9 m from an entrance (30 m wanted; earlier runs 11-22 m), a chance miss in a part 0.18 didn't change. 0.18.0's run had 2 misses from the test reading the page's line endings (fixed in the test) |
| 2026-12-12 | 0.19.2 code | v81 | 1 | LethalLib, core essentials, Blame Finder (light profile) | Full self-test on Experimentation | 268/273: four battery-gun checks hit nothing (the bug's health and size unchanged, no error; no weapon code changed since 0.18.1, the same miss as 0.6.1's run: the bug was out of the gun's aim, so 0.19.4 puts it where the gun can see it); one terminal line still said RND PICK (fixed in 0.19.4) |
| 2026-12-10 | 0.17.0 code | v81 | 1 | Core essentials (incl. Reserved Item Slots), Blame Finder, plus Surfaced 1.7.1, Bozoros 3.0.4, PSCP106 1.1.4 and their libraries | Full self-test with other mods' traps (test-logs/2026-12-10-0.17.0-modded-traps) | 266/266: all five modded projects added; Big Bertha and Old Seamine ignored the player stepping on them, went off for a Hoarding bug, and their blasts spared the player 7 m away; a Hoarding bug walking into a corrosion trap was hurt; a banana peel couldn't grab the player, a Hoarding bug slipped on it (stunned) and the peel was used up; gullible writing's player parts were switched off (tested un-networked: away from a wall it removes itself). Earlier runs 88/91 and 264/266 (the Seamine's trigger is on another child object; a just-spawned monster can't be stunned yet, so the peel now retries; gullible-writing test placement). One test-only error: a Hoarding bug the test spawned near items the test later removed threw a game NullReferenceException 29 times |

</details>

## Known limits and compatibility
- **Everyone needs the mod, same version.** It registers items and network prefabs; mismatches break joining or item sync.
- **Host-authoritative.** Clients see the host's research and settings; a client's own config is ignored while connected.
- **Item list order matters.** Saves store ship items by index in the game's item list. Adding/removing mods that register items, or toggling `BuyStockVersion` (which adds (stock) items), can make modded items in an existing ship save load as different items. Back up saves first.
- **Dropship:** anything left aboard when it leaves is lost (as vanilla); being fired cancels undelivered orders. Orders are saved only in orbit.
- **Company storage** survives crashes and quits by being written with the game's save; a crash at the exact moment of saving could still cause problems.
- **Monsters can't walk on the Company moon,** so enemy-facing gear can only be tested on other moons.
- **Other mods that rebuild moon scrap lists:** our scrap rarities are re-applied before `SpawnScrapInLevel`, and the broken-robot guarantee runs at `Priority.Last`, to coexist with them.
- **Other mods patching the same methods:** `Terminal.ParsePlayerSentence` (we only consume `crd`/`rnd` input and our own confirm page), `StunGrenadeItem.ExplodeStunGrenade` (our mine prefix runs at `Priority.First` and only skips for Portable Mines), and the shotgun transpilers (they match `ldc.i4.2` next to `Mathf.Clamp` or a `shellsLoaded` compare, and `IHittable.Hit` calls; another transpiler that changes those instructions could stop ours matching).
- **Tested with** More Company, Lategame Upgrades 3.14.3, Crew Expendable, Pegasus in a Jar, Firing & Team Wipe Patcher, Suit Tailor, scrap mods (Boom_Scraps, HSRScrapLIB, UsualScrap, ReindogAndFriends) and a 171-plugin modpack, all single-player (see the run table).

## Robot colours
Robot colours are painted in game, so adding one needs no build tools.

**By colour codes:** create `BepInEx/config/CompanyRnD/colours.json`:
```json
[
  { "name": "my-robot", "body": "#32396f", "accent": "#ca9cbc", "metal": "#9e6795", "metallic": 0.6 }
]
```
| Field | What it paints | Notes |
|---|---|---|
| `name` | The colour's name | Lower case, no spaces (use `-`). The same name as a built-in colour replaces it |
| `body` | The big panels (dark navy on the original) | |
| `accent` | Trim and chest plates (orange on the original) | |
| `metal` | Frame and joints (grey on the original) | Optional; leave out to keep the original silver |
| `metallic` | How shiny the metal is, 0 to 1 | Optional; only with `metal` (gold or chrome ≈ 0.9) |

Colours are `#rrggbb`. Special values: `"DARK:0.4"` darkens the original paint (0.3 is near-black); `"RAINBOW"` paints a rainbow sweep. Shading and wear from the original texture are kept. Example: [docs/colours.example.json](docs/colours.example.json). Other mods can ship a `CompanyRnD.colours.json` (same format) anywhere in their plugin folder.

**Hand-painted:** paint over [unity-assets/Robot/Textures/Robot_BaseColor_factory.png](unity-assets/Robot/Textures/Robot_BaseColor_factory.png) (1024×1024; guide layer [Robot_PaintMask.png](unity-assets/Robot/Textures/Robot_PaintMask.png): red = panels, green = trim, blue = metal) and save it as `BepInEx/config/CompanyRnD/colours/<name>.png`. It replaces the whole colour texture; eye glow, shine and bumps still come from the original.

**Built-in colours (developers):** add a line to `PALETTES` in `tools/robot_palettes.py` or import CSS colour blocks with `tools/import_palettes.py` (label colours `--panels`, `--trim`, `--metal`), then rebuild the bundle. `tools/robot_palettes.py` also renders preview PNGs.

## Licence and credits
- **Code** (everything in `src/`, `tools/` and `unity-project/Assets/Editor/`): **GPL-3.0**, see [LICENSE](LICENSE).
- **3D models and textures** (`unity-assets/` and the originals in `model-sources/`) are **not GPL**. Each `unity-assets/` folder has its own `LICENSE.md`, each original a `source.txt`, and credits are in [CREDITS.md](CREDITS.md):
  - Robot and broken robot: [Robot M.A.N.U.L.](https://sketchfab.com/3d-models/robot-manul-9e95bc80bfa643d8b890cfa4f83e8b3d), CC BY 4.0, by Andrei Milin
  - Bench: [Metal Table](https://sketchfab.com/3d-models/metal-table-fbx-1k-10mb-f14cee677b8449dabb1b3cdd887afed1), CC BY 4.0, by Combinators
  - Gear and scrap props (`unity-assets/Props/`): CC0 (Quaternius, FlakDeau, GualtierisGG, Kenney, CreativeTrio), the Ceiling Hook's grapple gun (CC BY 4.0, by Shaz), 14 more CC BY 4.0 models, and the Arc Rifle, **CC BY-NC 4.0** (noncommercial only); artists in CREDITS.md.

  Because the Arc Rifle model is NonCommercial, this mod is and will stay **free**.
