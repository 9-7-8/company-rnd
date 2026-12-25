# Company R&D

![Lethal Company: tested on v81](https://img.shields.io/badge/Lethal%20Company-tested%20on%20v81-e07a1f?style=flat-square&labelColor=1d1f24)
[![needs: BepInEx 5](https://img.shields.io/badge/needs-BepInEx%205-e07a1f?style=flat-square&labelColor=1d1f24)](https://thunderstore.io/c/lethal-company/p/BepInEx/BepInExPack/)
[![needs: LethalLib](https://img.shields.io/badge/needs-LethalLib-e07a1f?style=flat-square&labelColor=1d1f24)](https://thunderstore.io/c/lethal-company/p/Evaisa/LethalLib/)
![who needs it: everyone](https://img.shields.io/badge/who%20needs%20it-everyone-e07a1f?style=flat-square&labelColor=1d1f24)
[![licence: GPL-3.0](https://img.shields.io/badge/licence-GPL--3.0-e07a1f?style=flat-square&labelColor=1d1f24)](LICENSE)

A late-game progression mod for Lethal Company v81. Research robots at the Company turn the scrap you bring back into upgrades for every item in the game, plus new gear, weapons and creature specimens. Scrap is worth chasing again, and every quota deadline is the day your research arrives.

![A Company R&D research robot working at its bench on the Company moon](docs/wiki-images/robot-working.jpg)

## What you get
- **Research benches at the Company.** Hold scrap, look at an idle bench and press **E**. The scrap is the price: there is no credit fee. Research finishes on the next quota deadline day, and you press **E** at the robot to see the result.
- **Upgrades for every vanilla store item**, with no cap: shovel, kitchen knife, flashlights, shotgun, zap gun, stun grenade, jetpack, walkie-talkie, boombox, extension ladder, lockpicker, TZP-Inhalant, spray paint, weed killer and radar booster. Research the item itself or scrap that goes with it (a dust pan for the shovel, a V-type engine for the jetpack).
- **Upgrades the whole crew keeps for good:** Featherfall, Plating, Hushed Steps, Low Profile, Headlamp, Wayfinder, Fog Vision, Float Vest, Hoarding Exoskeleton, and Safe Landmines, Safe Turrets and Safe Spike Traps (those traps only go after monsters).
- **Gear you carry:** Recall Beacon, Relay Beacon, LIDAR Pulse, Trap Jammer, Scare Horn, Stim Shot, Flare Pack, Specimen Jar, Spore Bomb, Slime Trap, Ceiling Hook, Shade Cloak, Stasis Mine and Music Box Decoy.
- **Weapons:** Breaching Hammer, Portable Mine, Frag Grenade, Turret SMG, Arc Rifle, Shrink Ray and Freeze Ray. The game's shotgun, shells and kitchen knife can be researched too, then bought as often as you like.
- **Nothing runs out for good.** Gadgets and battery guns recharge on the ship's charger. The rest reload from cheap ammo on the store. An empty item stays in your hand.
- **Money buys gear, scrap buys progression.** Items bought from a store can't be researched, money scrap (silver bars, gold nuggets, chip bags) never counts, and the ship's Teleporter, Inverse Teleporter, Signal Translator and Loud Horn are researched instead of bought.
- **A base at the Company.** Robots with names and 164 colours, Storage Shelves you buy and arrange, items that stay where you leave them between visits, and ship furniture placed outside.
- **More robots.** Every moon has at least one broken robot, one of them a short walk inside the main entrance. Repair it at a bench and it joins your base.
- **Traps you can take home.** Switch off a turret or landmine, hold interact on it, and it becomes heavy scrap to research, sell or set back down.
- **A terminal guide.** `CRD` lists every command: `CRD PROJECTS` (what you can research now), `CRD ITEMS` and `CRD MOONS` (which scrap does what, and where it turns up), `CRD STORE` (buy unlocked gear, delivered by dropship), `CRD SCRAP` (buy a missing piece of scrap).

The [wiki](wiki/Home.md) explains every item, recipe and upgrade level (spoilers).

## What it needs
- **Lethal Company v81**, [BepInExPack](https://thunderstore.io/c/lethal-company/p/BepInEx/BepInExPack/) and [LethalLib](https://thunderstore.io/c/lethal-company/p/Evaisa/LethalLib/).
- **Everyone in the lobby needs it, same version.** The host's save holds the research, and the host's settings apply to everyone.

## Works with
- **Modded scrap and moons.** Every piece of scrap can be researched. Popular scrap mods have hand-picked uses (ImmersiveScrap, UsualScrap, LCGoldScrapMod, PremiumScraps, ChillaxScraps and more); other scrap gets its uses from its name. Modded moons show up in `CRD MOONS` on their own.
- **LethalConfig** (settings in game) and **Store Sections** (our gear under the store's usual headings).
- **Other mods' gear and traps, when installed:** Reserved Item Slots (each extra slot is researched), Elite Flashlight, SCPequipment's Jailbird, WiseWeapons, SCPWeapons, LCGoldScrapMod's store upgrades, and Safe research for Surfaced's, Bozoros's and SCP-106's traps.
- **Extermination Crew, Fair AI, KeepUnlocks, ShipInventoryUpdated, Lategame Upgrades and More Company** are accounted for or tested alongside.

## Settings
In `BepInEx/config/nine78.companyrnd.cfg`, or in game with LethalConfig. The ones that matter most:

| Setting | Default | What it does |
|---|---|---|
| `[Getting fired]` `KeepUpgrades`, `KeepScrap`, `ResearchInProgress` | `true`, `true`, `Keep` | What the crew keeps when it is fired |
| `[Interface]` `Spoilers` | `false` | Show every project and recipe from the start |
| `[Interface]` `ShowEffects`, `EffectsKey` | `true`, `J` | The list of effects on you, and the key that hides it |
| `[Interface]` `HeadlampKey` | `H` | Toggles the Headlamp |
| `[Multiplayer]` `AnyoneCanUse` | `true` | Off: only the host starts or cancels research |
| `[Balance]` `CostCurveBase`, `PriceMultiplier`, `StartingRobots` | `2`, `1`, `1` | Scrap needed per level, gear prices, robots on a new save |
| `[Money and research]` `RefuseBoughtItems`, `ShipUpgradesAreResearch` | `true`, `true` | The "money buys gear, scrap buys progression" rules |
| `[Scrap store]` `Listed`, `PriceTimes` | `PickedUp`, `10` | What `CRD SCRAP` sells and for how much |

Every item also has its own section, so a modpack maker can turn it off or change what each level costs and gives. The full list is in [DEVELOPERS.md](DEVELOPERS.md#configuration).

## Install
Use a mod manager (Thunderstore: [9_7_8-CompanyRnD](https://thunderstore.io/c/lethal-company/p/9_7_8/CompanyRnD/)), or unzip a [release](https://github.com/9-7-8/company-rnd/releases) into `BepInEx/plugins`.

## Known limits
- Adding or removing mods that add items can change which modded items an existing ship save loads. Back up saves first.
- Anything left on the dropship when it leaves is lost, and being fired cancels orders that have not arrived.
- Monsters can't walk on the Company moon.
- Large modpacks may have rough edges. Please [report them](https://github.com/9-7-8/company-rnd/issues).

## Testing
Tested with an automated in-game self-test (one player, a few hundred checks) and automated two-copy LAN checks on one PC. The newest features (the bought-item rule, ship upgrades as research, keys as research, ammo and recharging, Storage Shelves) have not been checked in the game yet. It has not yet been played with a second player. Details and every test run are in [DEVELOPERS.md](DEVELOPERS.md#testing).

## Licence and credits
- **Code:** GPL-3.0, see [LICENSE](LICENSE). Free, and it will stay free. An unofficial fan mod, not connected to the game's developer.
- **3D models and textures** are not GPL. Each `unity-assets/` folder has its own `LICENSE.md`, and the full credits are in [CREDITS.md](CREDITS.md):
  - Robot and broken robot: [Robot M.A.N.U.L.](https://sketchfab.com/3d-models/robot-manul-9e95bc80bfa643d8b890cfa4f83e8b3d), CC BY 4.0, by Andrei Milin
  - Bench: [Metal Table](https://sketchfab.com/3d-models/metal-table-fbx-1k-10mb-f14cee677b8449dabb1b3cdd887afed1), CC BY 4.0, by Combinators
  - Gear and scrap props: CC0 (Quaternius, FlakDeau, GualtierisGG, Kenney, CreativeTrio), the Ceiling Hook's grapple gun (CC BY 4.0, by Shaz), 14 more CC BY 4.0 models, and the Arc Rifle, **CC BY-NC 4.0** (noncommercial only); artists in CREDITS.md.

  Because the Arc Rifle model is NonCommercial, this mod is and will stay free.

**Developers and modpack makers:** how it works, every patched game method, the API for other mods and the test runs are in [DEVELOPERS.md](DEVELOPERS.md).
