# Company R&D

![Lethal Company: tested on v81](https://img.shields.io/badge/Lethal%20Company-tested%20on%20v81-e07a1f?style=flat-square&labelColor=1d1f24)
[![needs: BepInEx 5](https://img.shields.io/badge/needs-BepInEx%205-e07a1f?style=flat-square&labelColor=1d1f24)](https://thunderstore.io/c/lethal-company/p/BepInEx/BepInExPack/)
[![needs: LethalLib](https://img.shields.io/badge/needs-LethalLib-e07a1f?style=flat-square&labelColor=1d1f24)](https://thunderstore.io/c/lethal-company/p/Evaisa/LethalLib/)
![who needs it: everyone](https://img.shields.io/badge/who%20needs%20it-everyone-e07a1f?style=flat-square&labelColor=1d1f24)
[![licence: GPL-3.0](https://img.shields.io/badge/licence-GPL--3.0-e07a1f?style=flat-square&labelColor=1d1f24)](https://github.com/9-7-8/company-rnd/blob/HEAD/LICENSE)

**Turn every run of Lethal Company into a hunt for the scrap that makes your crew stronger.** Company R&D is a late-game progression mod for Lethal Company v81: research robots at the Company turn the scrap you bring back into upgrades for every item in the game, plus new gear, weapons and creature specimens. That hairdryer you used to sell without a second look might be exactly what your shotgun needs.

![A Company R&D research robot working at its bench on the Company moon](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/robot-working.jpg)

## Why your crew will love it
- **Scrap is worth chasing again.** Every recipe asks for particular scrap (a dust pan, a V-type engine, the apparatus) or a kind of scrap ("anything metal", "anything that makes light"). Suddenly the moon you always skip has exactly what you need.
- **Every quota becomes a milestone.** Research finishes on the next 100% buying day, so deadline day is when your new gear arrives.
- **Upgrades never stop.** Each piece of gear can be made stronger, longer-lasting, faster to recharge, or come several at a time, with no cap. Keep feeding the benches and your shovel ends up hitting absurdly hard and swinging absurdly fast.
- **Your own base at the Company.** Robots with personality watch you, work, nap when idle and celebrate when they finish (164 colours, and you can add your own). Items you leave there stay between visits, and you can place ship furniture outside.
- **Works with your modded scrap and moons.** Every piece of scrap can be researched, including modded scrap, and modded moons are picked up automatically.

## Upgrade every vanilla item
Shovel, kitchen knife, flashlights, shotgun (more shells, more damage, faster reloads), zap gun, stun grenade, jetpack, walkie-talkie, boombox, extension ladder, lockpicker, TZP-Inhalant, spray paint, weed killer and radar booster. Put the item itself on a bench, **or scrap that goes with it**: a dust pan for the shovel, a V-type engine for the jetpack, a painting for spray paint. No more buying shovels just to upgrade shovels. Flashlights get brighter, reach further and last longer.

## New gear and weapons to unlock
**Upgrades your whole crew keeps for good:** Featherfall (less fall damage, down to none), Plating (less damage taken), Hushed Steps and Low Profile (enemies hear and see you from less far away), a hands-free Headlamp, a Wayfinder compass bar that points to the exits, Fog Vision, a Float Vest, and a Hoarding Exoskeleton that makes what you carry feel lighter. **Research one once and it works for everyone for the rest of the game.** No re-buying, no running out: the quota you spent on it pays off every run after.

**Gear you use:** a Recall Beacon that teleports you to the ship, a Relay Beacon to mark a spot and jump back to it, a LIDAR Pulse that lights up every wall around you, a Trap Jammer that shuts off turrets and mines, a Scare Horn that stuns everything nearby, a Stim Shot for full stamina and a burst of speed, and a long-burning Flare Pack.

![The LIDAR Pulse lighting up the walls of a dark facility corridor with pale blue dots](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/lidar-pulse-in-use.jpg)

**Weapons:** a Breaching Hammer that smashes locked doors open, a throwable Portable Mine (research it from a real landmine), a Frag Grenade, a Turret SMG reprogrammed from a turret you dragged home (or set the packed-up turret back down where monsters will walk into it; research **Safe Turrets**, **Safe Landmines** and **Safe Spike Traps** and every trap of that kind only goes after monsters, never your crew; Surfaced's, Bozoros's and SCP-106's traps get their own Safe research when you have those mods), an Arc Rifle, a Shrink Ray that makes enemies easier to catch, and a Freeze Ray: enough hits freeze an enemy solid, and frozen enemies take double damage. **Research the game's own weapons too** (the shotgun, its shells and the kitchen knife, plus WiseWeapons' and SCPWeapons' if you have them), then buy as many as you like, priced by how much damage they do.

![A Hoarding bug turned blue by the Freeze Ray](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/items/freeze-ray-in-use.jpg)

**Specimens:** research the Specimen Jar to catch small creatures and take tissue samples from big ones, then research those into a Spore Bomb (enemies can't see anyone in its cloud), a Slime Trap, a Ceiling Hook grapple, a Shade Cloak, a Stasis Mine and a Music Box Decoy.

**Bring traps home:** switch off a turret or landmine (with the Trap Jammer or the ship's terminal), then hold your interact key on it. It becomes heavy scrap you can research or sell.

**Find more robots:** every moon has at least one broken robot, waiting a short walk inside the facility entrance, so you'll run into it on your way in. Repair it and your base gets another robot.

## How it works
1. **Find the scrap you want.** The terminal (`CRD`, the one Company R&D line on HELP, lists every command; the old `RND` still works) shows which scrap researches into what, and which moons it turns up on. `CRD PROJECTS` shows the three kinds of project (offense, defense, gear) with how many you can research now; `CRD PROJECTS OFFENSE` lists one kind a page at a time (`CRD PROJECTS OFFENSE 2` for the next page), `CRD PROJECTS NOW` only what the scrap you have can research, and `CRD PROJECTS <name>` a table of the scrap that improves each stat (with `Spoilers` off, the default, only scrap your crew has held at a bench is named).
2. **Put it on a research bench.** At the Company, hold the scrap and look at an idle bench: **E** puts it down, **R** picks what it goes towards (or type `CRD PICK <name>` on the ship's terminal, the same day). The scrap is the price; there's no credit fee, and you can take it back the same day.
3. **It's done on deadline day.** Research finishes on the next 100% buying day. Walk up to the robot and press **E** to see what it made, and it celebrates.
4. **Get the gear:** upgrades like Plating and Featherfall are yours for good the moment you see the result. Gear you carry: buy it with ship credits on the terminal's `STORE` (it's listed with the game's items, under the usual headings such as WEAPONS, TOOLS and ARMOR when Store Sections is installed; `BUY <name>` works) or from `CRD STORE`, and it comes by **dropship**, or let a robot **make** it for free by the next deadline.

![The ship's terminal showing the Company R&D store](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/terminal-store.jpg)

**Stuck? [The wiki](https://github.com/9-7-8/company-rnd/blob/master/wiki/Home.md) explains every item, recipe and upgrade level (spoilers!).**

## Why install it: problems it solves
- **"Lethal Company gets boring after a few quotas" / "nothing to do in the late game":** Company R&D adds a long-term goal that keeps growing for as long as you play.
- **"Scrap is only good for selling":** every piece of scrap, vanilla or modded, now has a research use, so what you bring back matters.
- **"Upgrade my shovel / shotgun / flashlight in Lethal Company":** every vanilla item has upgrade paths, with no cap.
- **"Flashlight battery runs out too fast" / "dying to fall damage" / "can't find the exit":** research longer-lasting flashlights, Featherfall and the Wayfinder.
- **"Need more weapons in Lethal Company":** a hammer, grenades, mines, an SMG and three ray guns.
- **"How do I buy a shotgun or knife in Lethal Company?":** research them once, then the terminal's STORE (and CRD STORE) sells them with no limit.
- **"Can't find the scrap I need to research":** buy it with CRD SCRAP on the terminal; it comes on the dropship at the Company.
- **Storage Shelves:** buy more of the ship's cupboards (STORE, $60) and arrange them around the Company with B. What you leave on them stays.
- **Nothing runs out for good:** gadgets recharge on the ship's charger; the Stim Shot, Flare Pack, Specimen Jar, Spore Bomb, Slime Trap, Stasis Mine, Frag Grenade and Portable Mine reload from cheap ammo on the STORE. An empty item stays in your hand.
- **Keys are research:** a key found on a moon can go to any project you've already started (one sample, like any scrap). Bought keys don't count.
- **"Credits shouldn't buy progression":** money buys gear, scrap buys progression. Anything bought from a store can't be researched (CRD SCRAP's scrap still can), money like silver bars and chip bags never counts, and the ship's upgrades (Teleporter, Inverse Teleporter, Signal Translator, Loud Horn, and the Gold Store's upgrades with LCGoldScrapMod) are researched instead of bought.
- **"Want progression like Lategame Upgrades, but earned with scrap":** researched upgrades are permanent and work for the whole crew. It's tested alongside Lategame Upgrades, and similar effects stack.
- **"Modded scrap is useless besides selling":** popular scrap mods have hand-picked research uses, and all other modded scrap gets uses from its name.

## Plays well with other mods
- **Hand-picked research uses for popular scrap mods:** ImmersiveScrap, UsualScrap, LCGoldScrapMod, PremiumScraps, ChillaxScraps, FumoCompany, TerrasScrap, Tokucade_Scrap, Generic_Scraps, MoreScraps, VoidLeak, Boom_Scraps, HSRScrapLIB, YippeeScrap, Groan_Tube_Scrap and Maxwell_ScrapItem. Most plushies share one use.
- **All other modded scrap works too.** Its uses come from its name; if that doesn't give it a project that never runs out, it also counts as the vanilla scrap it's most like. These guesses won't always be right, and you can add or fix scrap tags yourself in the config.
- **Research for other mods' gear:** with Reserved Item Slots, each extra slot (flashlight, walkie, weapon) becomes a Utility belt your crew researches; SCPequipment's Jailbird joins the weapon research; Elite Flashlight becomes the step after the upgraded Pro-flashlight. Each has its own on/off setting.
- **Modded moons** show up in the terminal's moon listing on their own.
- **Scrap mod authors** can put a `CompanyRnD.json` in their mod's folder to say exactly what their scrap researches into (format on GitHub).
- **Tested alongside** More Company and Lategame Upgrades. Large modpacks may have rough edges: please report them.

## Make it your own
Settings are in `BepInEx/config/nine78.companyrnd.cfg`. With LethalConfig installed they also appear in its in-game menu.
- **Getting fired:** by default you keep your research. You choose what's kept.
- **For modpack makers:** every item, specimen and vanilla upgrade can be turned off, and each upgrade path's scrap cost and gain per level can be set. The host's settings apply to everyone, and the defaults change nothing.
- **Effects list:** see which effects are on you, how long they last, and what each one does for you right now (and what happens when it runs out); **J** hides it, and the config can turn it off, shorten it or change the key.
- **Robot names:** look at one of your research robots and its name shows above its head, with what it's working on.

## Good to know
- **Everyone in the lobby needs the mod.** The host's save holds the research.
- **Multiplayer hasn't been played yet.** So far it's been played by hand and tested with one player; see Testing below. Most creature interactions have only been tested lightly.

## Links
- **Source, bug reports and full documentation:** [github.com/9-7-8/company-rnd](https://github.com/9-7-8/company-rnd) ([report a problem](https://github.com/9-7-8/company-rnd/issues))
- **Wiki (spoilers):** [every item, recipe and upgrade](https://github.com/9-7-8/company-rnd/blob/master/wiki/Home.md)
- **Credits:** 3D models by Andrei Milin (robot, CC BY 4.0), Combinators (bench, CC BY 4.0), Shaz (grapple gun, CC BY 4.0), uriuck, Madeleinone, MaX3Dd, TastyTony, AJVFX, clementvaugoyeau, Марк, ilin, amt16, Daniel Hudson, tamminen, Ricky Paul Club, Burnt_Squib, Nabbakadnashr (gear and item models, CC BY 4.0), viktorpramberg (Arc Rifle, CC BY-NC 4.0), and CC0 models by Quaternius, FlakDeau, GualtierisGG, Kenney and CreativeTrio. Full list in CREDITS.md.
- **Licence:** code GPL-3.0. Free, and it will stay free. An unofficial fan mod, not connected to the game's developer.

## Making a video?

**We'd love to see our mods in YouTube videos!** If you use one, please [open an issue on GitHub](https://github.com/9-7-8/company-rnd/issues/new) and leave us a comment with the link, so we can watch it.

## Testing
- **Played by hand:** early builds, by one player.
- **Our automated checks:** an in-game self-test, with one player on Lethal Company v81, runs every gear item, weapon, research, the shop, storage, robot repair, saving and loading, and being fired. The last full run was on 0.14.0 (233 of 233), with More Company, Lategame Upgrades, LethalConfig, Coroner and the other popular core mods installed.
- **Automated two-client LAN check of 0.6.1 (2026-12-07):** two copies of the game on one PC: furniture you placed outside at the Company stays hidden for a player who joins while the ship is away (host 8 of 8, client 11 of 11). These are automated checks, not human play.
- **Automated two-client LAN check of 0.6.0 (2026-12-06):** two copies of the game on one PC: the client hands scrap to the robot, the research finishes, the client confirms it at the bench, and both sides agree on everything checked (host 12 of 12, client 10 of 10). These are automated checks, not human play.
- **Automated two-client LAN checks (2026-12-02):** two copies of the game on one PC, driven by a test plugin, with 0.5.4: the client joined, the ship landed, the client died on the moon and was alive again in orbit, and both sides recorded the same facts. In a combined pack of all our mods the client couldn't join, which was traced to another of our mods (the Diversity v81 Patch). These are automated checks, not human play. [Logs on GitHub](https://github.com/9-7-8/company-rnd/tree/master/test-logs).
- **Multiplayer hasn't been tested yet.** No one has played it with a second player.

Every run is also listed in [TESTING.md on GitHub](https://github.com/9-7-8/company-rnd/blob/master/TESTING.md).

<details><summary>Every test run (69)</summary>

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
| 2026-12-09 | 0.14.0 | v81 | 1 | Core essentials, Blame Finder | Full self-test | 233/233 |
| 2026-12-09 | 0.12.0 code | v81 | 1 | RnD-WiderShip: Wider Ship 1.4.3, 2 Story Ship 2.2.17, Core essentials, Blame Finder | Full self-test with the ship box and item API checks | 233/233 (a first run had 232: the ship box check put the game in build mode with nothing being placed, which the game cancels at once; the check now runs the mod's step itself). The ship box keeps the bigger ship's size after placing at the Company; Api.AddItemGear's 6 checks pass |
| 2026-12-09 | 0.12.0 code | v81 | 1 | Core essentials, Blame Finder | Full self-test (test-logs/2026-12-09-0.12.0-full) | 233/233 |
| 2026-12-09 | 0.12.0 release build | v81 | 2 (automated LAN, one PC) | MP-CRD0120: Core essentials, Blame Finder | Smoke test: menu, LAN join, land, client death, orbit (test-logs/2026-12-09-0.12.0-lan) | 0 host/client differences, no errors from Company R&D. A first run (…-lan-1-host-fell) had 4: the host was sent to a Cookie pan that had fallen out of the map and fell to its death (y -600); not this mod's doing (0.12.0 only changes placing at the Company and adds an API); the rerun was clean |
| 2026-12-09 | 0.14.1 code (StartOfRound.Start postfixes merged, 5gy slim) | v81 | 1 | Core essentials, Blame Finder | Full self-test (test-logs/selftest-0141.txt) | 233/233; Blame Finder: only the self-test's own DiscardHeldObject call (test code) and LethalLevelLoader's known error |

| 2026-12-09 | 0.15.0 code | v81 | 1 | Core essentials (incl. Reserved Item Slots: Flashlight), Blame Finder, SCPequipment 1.0.0, Elite Flashlight 1.1.0 | `--rnd-weapons` with the 5hs integrations (test-logs/2026-12-09-0.15.0-weapons-equipment) | 32/32: Jailbird a weapon project ($98), spawned; Elite Flashlight needs the Pro-flashlight upgrade, off the game's store page and BUY, in CRD STORE ($50), spawned; Utility belt: Flashlight project, RESERVED page shows research, RESERVED FLASHLIGHT refused, slot locked until researched, then unlocked within 6 s |
| 2026-12-09 | 0.15.0 code | v81 | 1 | Core essentials (incl. Reserved Item Slots), Blame Finder | Full self-test (test-logs/2026-12-09-0.15.0-full) | 233/233 (first run 231: two checks counted the new slot project as Company R&D's own; fixed in the test). Blame Finder: only the self-test's own DiscardHeldObject call and LethalLevelLoader's known error |
| 2026-12-10 | 0.16.0 code | v81 | 1 | Core essentials (incl. Reserved Item Slots), Blame Finder | Full self-test with the new Safe Landmines / Safe Turrets checks (test-logs/2026-12-10-0.16.0-full) | 243/243: a researched set-down turret never targets the player and shot a Hoarding bug, then went back to watching; a researched set-down landmine ignored the player stepping on and off, and its blast didn't hurt the player standing on it (earlier runs 240/242 and 242/243: test-order mistakes, fixed; a safe mine's blast no longer re-triggers itself) |
| 2026-12-10 | 0.17.0 code | v81 | 1 | Core essentials (incl. Reserved Item Slots), Blame Finder | Full self-test with the new safe-trap checks (test-logs/2026-12-10-0.17.0-full) | 250/250: a landmine nobody set down, once researched, was set off by a Hoarding bug and its blast spared the player 5 m away; a researched spike trap's slam didn't crush the player, and a laser-triggered one slammed for a Hoarding bug; no other mods' traps, so no modded projects were added |
| 2026-12-12 | 0.18.1 code | v81 | 1 | Core essentials (incl. Reserved Item Slots), Blame Finder | Full self-test with the new API and RND PROJECTS checks, Spoilers on and off (test-logs/selftest-0181.txt) | 261/262: every API and RND PROJECTS check passed; the one miss was a broken robot placed 35.9 m from an entrance (30 m wanted; earlier runs 11-22 m), a chance miss in a part 0.18 didn't change. 0.18.0's run had 2 misses from the test reading the page's line endings (fixed in the test) |
| 2026-12-12 | 0.19.2 code | v81 | 1 | LethalLib, core essentials, Blame Finder (light profile) | Full self-test on Experimentation | 268/273: four battery-gun checks hit nothing (the bug's health and size unchanged, no error; no weapon code changed since 0.18.1, the same miss as 0.6.1's run: the bug was out of the gun's aim, so 0.19.4 puts it where the gun can see it); one terminal line still said RND PICK (fixed in 0.19.4) |
| 2026-12-10 | 0.17.0 code | v81 | 1 | Core essentials (incl. Reserved Item Slots), Blame Finder, plus Surfaced 1.7.1, Bozoros 3.0.4, PSCP106 1.1.4 and their libraries | Full self-test with other mods' traps (test-logs/2026-12-10-0.17.0-modded-traps) | 266/266: all five modded projects added; Big Bertha and Old Seamine ignored the player stepping on them, went off for a Hoarding bug, and their blasts spared the player 7 m away; a Hoarding bug walking into a corrosion trap was hurt; a banana peel couldn't grab the player, a Hoarding bug slipped on it (stunned) and the peel was used up; gullible writing's player parts were switched off (tested un-networked: away from a wall it removes itself). Earlier runs 88/91 and 264/266 (the Seamine's trigger is on another child object; a just-spawned monster can't be stunned yet, so the peel now retries; gullible-writing test placement). One test-only error: a Hoarding bug the test spawned near items the test later removed threw a game NullReferenceException 29 times |
</details>
