# Company R&D

![Lethal Company: tested on v81](https://img.shields.io/badge/Lethal%20Company-tested%20on%20v81-e07a1f?style=flat-square&labelColor=1d1f24)
[![needs: BepInEx 5](https://img.shields.io/badge/needs-BepInEx%205-e07a1f?style=flat-square&labelColor=1d1f24)](https://thunderstore.io/c/lethal-company/p/BepInEx/BepInExPack/)
[![needs: LethalLib](https://img.shields.io/badge/needs-LethalLib-e07a1f?style=flat-square&labelColor=1d1f24)](https://thunderstore.io/c/lethal-company/p/Evaisa/LethalLib/)
![who needs it: everyone](https://img.shields.io/badge/who%20needs%20it-everyone-e07a1f?style=flat-square&labelColor=1d1f24)
[![licence: GPL-3.0](https://img.shields.io/badge/licence-GPL--3.0-e07a1f?style=flat-square&labelColor=1d1f24)](https://github.com/9-7-8/company-rnd/blob/HEAD/LICENSE)

**Turn every run of Lethal Company into a hunt for the scrap that makes your crew stronger.** Company R&D is a late-game progression mod for Lethal Company v81. Research robots at the Company turn the scrap you bring back into upgrades for every item in the game, plus new gear, weapons and creature specimens. That hairdryer you used to sell without a second look might be exactly what your jetpack needs.

![A Company R&D research robot working at its bench on the Company moon](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/robot-working.jpg)

## Why your crew will love it
- **Lethal Company gets boring after a few quotas?** Research is a long-term goal that keeps growing for as long as you play. Upgrades have no cap.
- **Scrap is only good for selling?** Every piece of scrap, vanilla or modded, has a research use. The moon you always skip may have exactly what you need.
- **Every quota is a milestone.** Research finishes on the next quota deadline day, so that is the day your new gear arrives.
- **Credits shouldn't buy progression.** Money buys gear, scrap buys progression: bought items can't be researched, and the ship's Teleporter, Inverse Teleporter, Signal Translator and Loud Horn are researched instead of bought.
- **Nothing runs out for good.** Gadgets recharge on the ship's charger, and the rest reload from cheap ammo on the store.

## What you can research
- **Every vanilla store item:** shovel, kitchen knife, flashlights, shotgun, zap gun, stun grenade, jetpack, walkie-talkie, boombox, extension ladder, lockpicker, TZP-Inhalant, spray paint, weed killer and radar booster. Use the item itself or scrap that goes with it: a dust pan for the shovel, a V-type engine for the jetpack.
- **Upgrades the whole crew keeps for good:** Featherfall (less fall damage), Plating (less damage taken), Hushed Steps and Low Profile (enemies hear and see you from less far away), a hands-free Headlamp, a Wayfinder compass to the exits, Fog Vision, a Float Vest, a Hoarding Exoskeleton, and Safe Landmines, Safe Turrets and Safe Spike Traps that only go after monsters.
- **Gear you carry:** Recall Beacon (teleports you to the ship), Relay Beacon, LIDAR Pulse, Trap Jammer, Scare Horn, Stim Shot, Flare Pack, and the Specimen Jar, which leads to a Spore Bomb, Slime Trap, Ceiling Hook, Shade Cloak, Stasis Mine and Music Box Decoy.
- **Weapons:** Breaching Hammer (breaks locked doors open), Portable Mine, Frag Grenade, Turret SMG, Arc Rifle, Shrink Ray and Freeze Ray. Research the game's shotgun, shells and kitchen knife too, then buy as many as you like.

![A Hoarding bug turned blue by the Freeze Ray](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/freeze-ray-in-use.jpg)

## How it works
1. **Find the scrap you want.** Type `CRD` on the ship's terminal. `CRD PROJECTS` shows what you can research now, `CRD ITEMS` and `CRD MOONS` show which scrap does what and where it turns up.
2. **Put it on a research bench.** At the Company, hold the scrap and look at an idle bench: **E** puts it down, **R** picks what it goes towards. The scrap is the price. There is no credit fee, and you can take it back the same day.
3. **It's done on deadline day.** Walk up to the robot and press **E** to see what it made.
4. **Get the gear.** Crew upgrades work for good from that moment. Gear you carry is sold on the terminal's `STORE` and `CRD STORE` and comes by dropship, or a robot makes it for free by the next deadline.

Can't find a piece of scrap? `CRD SCRAP` sells it, delivered at the Company.

![The ship's terminal showing the Company R&D store](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/terminal-store.jpg)

## Your base at the Company
- **Robots with personality.** They watch you, work, nap when idle and celebrate when they finish. 164 colours, and you can add your own.
- **More robots.** Every moon has at least one broken robot, one of them a short walk inside the main entrance. Repair it and it joins your base.
- **Storage Shelves** you buy on the store and arrange with **B**. Items you leave at the Company stay there between visits, and ship furniture can go outside.
- **Bring traps home.** Switch off a turret or landmine, hold interact on it, and it becomes heavy scrap to research, sell or set back down.

## What it needs, and what it works with
- **Lethal Company v81, BepInExPack and LethalLib. Everyone in the lobby needs the mod, same version.** The host's save holds the research, and the host's settings apply to everyone.
- **Modded scrap and moons work.** Popular scrap mods have hand-picked research uses: ImmersiveScrap, UsualScrap, LCGoldScrapMod, PremiumScraps, ChillaxScraps, FumoCompany, TerrasScrap, Tokucade_Scrap, Generic_Scraps, MoreScraps, VoidLeak, Boom_Scraps, HSRScrapLIB, YippeeScrap, Groan_Tube_Scrap and Maxwell_ScrapItem. Other scrap gets its uses from its name, and you can fix a guess in the config.
- **Other mods' gear, when installed:** Reserved Item Slots (each extra slot is researched), Elite Flashlight, SCPequipment's Jailbird, WiseWeapons, SCPWeapons, LCGoldScrapMod's store upgrades, and Safe research for Surfaced's, Bozoros's and SCP-106's traps.
- **LethalConfig** shows the settings in game. **Store Sections** puts our gear under the store's usual headings.

## Settings
In `BepInEx/config/nine78.companyrnd.cfg`, or in game with LethalConfig. By default you keep your research when fired, and you choose what is kept. Modpack makers can turn any item off and set what each upgrade level costs and gives. **J** hides the effects list, **H** toggles the Headlamp.

## Good to know
- Adding or removing mods that add items can change which modded items an existing ship save loads. Back up saves first.
- **Testing:** an automated in-game self-test with one player and automated two-copy LAN checks on one PC. The newest features (the bought-item rule, ship upgrades as research, keys as research, ammo and recharging, Storage Shelves) have not been checked in the game yet, and it has not yet been played with a second player. Every test run is listed [on GitHub](https://github.com/9-7-8/company-rnd/blob/master/DEVELOPERS.md#testing).
- Large modpacks may have rough edges. Please [report a problem](https://github.com/9-7-8/company-rnd/issues).

## Links
- **Wiki (spoilers):** [every item, recipe and upgrade](https://github.com/9-7-8/company-rnd/blob/master/wiki/Home.md)
- **Source and developer notes:** [github.com/9-7-8/company-rnd](https://github.com/9-7-8/company-rnd)
- **Credits:** 3D models by Andrei Milin (robot, CC BY 4.0), Combinators (bench, CC BY 4.0), Shaz (grapple gun, CC BY 4.0), uriuck, Madeleinone, MaX3Dd, TastyTony, AJVFX, clementvaugoyeau, Марк, ilin, amt16, Daniel Hudson, tamminen, Ricky Paul Club, Burnt_Squib, Nabbakadnashr (gear and item models, CC BY 4.0), viktorpramberg (Arc Rifle, CC BY-NC 4.0), and CC0 models by Quaternius, FlakDeau, GualtierisGG, Kenney and CreativeTrio. Full list in CREDITS.md.
- **Licence:** code GPL-3.0. Free, and it will stay free. An unofficial fan mod, not connected to the game's developer.

## Making a video?
We'd love to see our mods in YouTube videos. If you use one, please [open an issue on GitHub](https://github.com/9-7-8/company-rnd/issues/new) and leave us a comment with the link, so we can watch it.
