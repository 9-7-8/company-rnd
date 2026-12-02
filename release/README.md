# Company R&D

![Lethal Company: tested on v81](https://img.shields.io/badge/Lethal%20Company-tested%20on%20v81-e07a1f?style=flat-square&labelColor=1d1f24)
[![needs: BepInEx 5](https://img.shields.io/badge/needs-BepInEx%205-e07a1f?style=flat-square&labelColor=1d1f24)](https://thunderstore.io/c/lethal-company/p/BepInEx/BepInExPack/)
[![needs: LethalLib](https://img.shields.io/badge/needs-LethalLib-e07a1f?style=flat-square&labelColor=1d1f24)](https://thunderstore.io/c/lethal-company/p/Evaisa/LethalLib/)
![who needs it: everyone](https://img.shields.io/badge/who%20needs%20it-everyone-e07a1f?style=flat-square&labelColor=1d1f24)
[![licence: GPL-3.0](https://img.shields.io/badge/licence-GPL--3.0-e07a1f?style=flat-square&labelColor=1d1f24)](https://github.com/9-7-8/company-rnd/blob/HEAD/LICENSE)

**A late-game progression mod: upgrade every item in the game by hunting down the right scrap.**

The Company moon becomes your research base. Robots stand at benches outside the ship. Bring them the right scrap and they research it into upgrades, new gear and weapons. That makes scrap you'd normally sell worth chasing, and gives you a reason to revisit moons: the one you skipped might have exactly what you need.

**Every piece of scrap can be researched, including modded scrap.** Modded moons are picked up automatically too. See below for how it all works with other mods.

**Stuck? [The wiki](https://github.com/9-7-8/company-rnd/blob/master/wiki/Home.md) explains everything (spoilers!).**

---

## How it works
1. **Find the scrap you want.** Every recipe asks for particular scrap, such as a hairdryer, a magnifying glass, the apparatus or road signs, or for a kind of scrap ("anything metal", "anything that makes light"). The terminal shows which moons each one turns up on.
2. **Put it on a research bench.** At the Company, hold the scrap and look at an idle bench: **E** puts it down, then **R** picks what it goes towards. Giving up the scrap is the cost; there's no credit fee. Changed your mind? Take it back the same day.
3. **It's done on deadline day.** Research finishes on the next 100% buying day, so every quota becomes a checkpoint.
4. **Then get the gear**, two ways: **buy** it with ship credits (type `CRD STORE` on the terminal) and it comes by **dropship**, or let a robot **make** it for free, ready by the next deadline.

**Research again to make it better.** Each piece of gear can be made stronger, longer-lasting, faster to recharge, or come several at a time. There's no cap: each step just needs more of the scrap (1, then 2, then 4, then 8…). Go on long enough and your shovel hits absurdly hard and swings absurdly fast.

## What you can research
**Every vanilla item:** shovel, kitchen knife, flashlights, shotgun (more shells, more damage, faster reloads), zap gun, stun grenade, jetpack, walkie-talkie, boombox, extension ladder, lockpicker, TZP-Inhalant, spray paint, weed killer and radar booster. Put the item itself on a bench, **or scrap that goes with it**: a dust pan for the shovel, a V-type engine for the jetpack, a painting for spray paint. No more buying shovels just to upgrade shovels.

**Gear you wear:**
- **Featherfall:** less fall damage, down to none.
- **Plating:** less damage taken.
- **Hushed Steps:** enemies hear you from less far away.
- **Low Profile:** enemies see you from less far away.
- **Headlamp:** a hands-free light; **H** turns it on and off.
- **Wayfinder:** a compass bar that points to the exits.
- **Fog Vision:** see further in fog.
- **Float Vest:** you sink more slowly.
- **Hoarding Exoskeleton:** what you carry feels lighter.

**Gear you use:**
- **Recall Beacon:** teleports you to the ship.
- **Relay Beacon:** mark a spot, then teleport back to it.
- **LIDAR Pulse:** lights up every wall around you.
- **Trap Jammer:** shuts off turrets and mines for a while.
- **Scare Horn:** stuns everything nearby.
- **Stim Shot:** full stamina and a burst of speed.
- **Flare Pack:** a red light that burns for a long time.

**Weapons:**
- **Breaching Hammer:** a heavy shovel that breaks locked doors open.
- **Portable Mine:** thrown; enemies set it off too. You can research it from a real landmine.
- **Frag Grenade.**
- **Turret SMG:** bring back a real turret, and a robot can reprogram it. Other scrap works too.
- **Arc Rifle.**
- **Shrink Ray:** shrunk enemies are easier to catch.
- **Freeze Ray:** enough hits freeze an enemy solid, and frozen enemies take double damage.

**Specimens:** research the **Specimen Jar** to catch small creatures and take tissue samples from big ones. They research into:
- **Spore Bomb:** enemies can't see anyone inside its cloud.
- **Slime Trap.**
- **Ceiling Hook:** a grapple.
- **Shade Cloak:** enemies can't see you for a while.
- **Stasis Mine.**
- **Music Box Decoy.**

**Bring back turrets and landmines:** switch one off with the Trap Jammer or at the ship's terminal, look at it up close and hold your interact key (E by default). It becomes heavy scrap you can carry back to research or sell.

## Your base
- **Robots have personality:** they watch you, work at their benches, sleep when idle and celebrate when they finish. There are 164 colours, and you can add your own.
- **More robots:** **every moon has at least one broken robot** to find; repair one to get another robot.
- **Storage:** items you leave at the Company stay there between visits.
- **Furniture:** ship furniture can be placed outside at the Company (build mode, **B**).
- **Deliveries:** the drop ship opens by itself when you land at the Company.
- **Store:** type `CRD STORE` on the terminal to buy gear you've unlocked. Passive gear comes as a kit you pick up and use.
- **Effects list:** see which of the mod's effects are on you and how many seconds, moons or quotas each has left. Press **J** to hide or show it; the config can turn it off or change the key.
- **Terminal:** type `RND` for your robots, unlocked gear, which scrap researches into what and where it's found, a codex, and your specimen collection.

## Playing with other mods
- **Popular scrap mods have hand-picked research uses:** ImmersiveScrap, UsualScrap, LCGoldScrapMod, PremiumScraps, ChillaxScraps, FumoCompany, TerrasScrap, Tokucade_Scrap, Generic_Scraps, MoreScraps, VoidLeak, Boom_Scraps, HSRScrapLIB, YippeeScrap, Groan_Tube_Scrap and Maxwell_ScrapItem. Most plushies share one use.
- **All other modded scrap works too.** Its uses come from its name. If that doesn't give it a project that never runs out, it also counts as the vanilla scrap it's most like. These guesses won't always be right.
- **Modded moons** show up in the terminal's moon listing on their own.
- **For mod authors:** a `CompanyRnD.json` in your mod's folder can say exactly what your scrap researches into (format on GitHub).
- **For players:** you can add or fix scrap tags yourself in the config.
- **Tested alongside** More Company and Lategame Upgrades. Similar effects stack.
- **Large modpacks** may have rough edges. Please report them.

## Good to know
- **Everyone in the lobby needs the mod.** The host's save holds the research.
- **Getting fired:** by default you keep your research. What you keep is set in the config.
- **Settings:** config file `BepInEx/config/nine78.companyrnd.cfg`.
- **Individual or global upgrades:** each passive upgrade, such as Hushed Steps or Featherfall, can work only for the player who turned it on (`Individual`, the default) or for the whole crew (`Global`). By default, a `Global` upgrade's price is multiplied by the number of players, and you can change that in the config. It's each upgrade's `Scope` setting in the config.
- **For modpack makers:** every item, specimen and vanilla upgrade can be turned off. For each upgrade path, you can also set how much scrap it costs and how much each level gives. The host's settings apply to everyone, and the defaults change nothing. Details are on GitHub.
- **Known rough edges:**
  - The Turret SMG model can look see-through or sit at an odd angle.
  - Most creature interactions have only been tested lightly.

## Testing
Tested on Lethal Company **v81**, on one PC, with **one player** (the host). **Multiplayer hasn't been tested.**

**How:** an automated in-game self-test (`tools/selftest.sh` on GitHub) starts the game with only BepInEx, LethalLib and Company R&D, hosts a throwaway save, lands on Experimentation (every battery weapon on a spawned Hoarding bug, the Specimen Jar, every gadget inside and outside, both beacons, packing up a turret and a landmine), checks gear, scrap, saving and loading and settings in orbit, then lands at the Company (research, making gear, `CRD STORE` and the dropship, storage, a full broken-robot repair) and on a moon again. It writes each result to `BepInEx/CompanyRnD-selftest.txt`, checks the log for the mod's errors and quits. It spawns items and sends some requests itself instead of pressing keys, so it can't judge looks or feel.

**Results:**
- **0.5.3:** 160 of 160 on the release build (2026-11-29). Separate runs passed for stored items after a real crash and a real quit, being fired (26 of 26 and 27 of 27), and battery gun shots at levels 0 to 10 (25 of 25). Those runs first found the end-date and battery gun bugs fixed in 0.5.3.
- **0.5.1:** 160 of 160 (2026-11-28); earlier runs found a Flare Pack that couldn't be picked up (fixed).
- **0.5.0:** 107 of 107, after a run found the mod's items were hidden from the game's own searches (fixed). A run with Boom_Scraps, HSRScrapLIB, UsualScrap and ReindogAndFriends found a project for all 255 kinds of scrap.
- **With other mods:** 0.5.2 in Crew Expendable's tests (83 of 83) and in a 171-plugin modpack; 0.5.3 in Pegasus in a Jar's and Firing & Team Wipe Patcher's tests (with Lategame Upgrades).
- **Early builds** (2026-11-27) were also played by hand.
- **0.5.4** only adds LethalConfig support; no game run of it is recorded.

**Not tested:** anything with two or more players (including `Global` upgrades and `GlobalPriceMultiplier`), real key presses for traps, kits and robots, a real quota deadline played through, monsters that walk or look reacting to the stealth gear and traps, and how the new models look in hand. The full list is in the GitHub README.

## Links
- **Source, full documentation and bug reports:** [github.com/9-7-8/company-rnd](https://github.com/9-7-8/company-rnd)
- **Credits:** 3D models by Andrei Milin (robot, CC BY 4.0), Combinators (bench, CC BY 4.0), Shaz (grapple gun, CC BY 4.0), uriuck, Madeleinone, MaX3Dd, TastyTony, AJVFX, clementvaugoyeau, Марк, ilin, amt16, Daniel Hudson, tamminen, Ricky Paul Club, Burnt_Squib, Nabbakadnashr (gear and item models, CC BY 4.0), viktorpramberg (Arc Rifle, CC BY-NC 4.0), and CC0 models by Quaternius, FlakDeau, GualtierisGG, Kenney and CreativeTrio. Full list in CREDITS.md.
- **Licence:** code GPL-3.0. Free, and it will stay free.

## Making a video?

**We'd love to see our mods in YouTube videos!** If you use one, please [open an issue on GitHub](https://github.com/9-7-8/company-rnd/issues/new) and leave us a comment with the link, so we can watch it.

<details>
<summary>Every test run (42)</summary>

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

</details>
