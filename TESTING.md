---
title: Company R&D: what still needs testing
by: claude
reviewed: no
date: 2026-11-27
---

# Still to test (Claude's draft)
Only what hasn't been confirmed yet. Confirmed results are in [docs/test-results.md](docs/test-results.md).

## Automated self-test
`sh tools/selftest.sh` starts the game itself (profile RnD-SelfTest: only Company R&D and LethalLib; any other profile
can be named), hosts LAN on a throwaway save that is deleted afterwards, runs scripted checks and quits. Results go to
`BepInEx/CompanyRnD-selftest.txt` in the profile. It refuses to start while the game is open, and gives up after 15 min.
**Version 0.5.1:** an earlier build (numbered 0.6.0 then) passed all 118 checks on RnD-SelfTest (2026-11-28). Four more runs checked the 15 new models: 132 of 132, 135 of 135, 146 of 147
(the Flare Pack couldn't be picked up off the floor, since fixed), then **152 of 152**. A fifth run, with the guaranteed broken robot and the scrap
totals fix, passed **155 of 155**. A sixth, with `Scope` and `GlobalPriceMultiplier`, passed **160 of 160**. Each item with a new model is picked up, checked to show only that model, and dropped to check that it
rests on the floor, with screenshots saved in `BepInEx/CompanyRnD-looks` in the profile. New in 0.5.1:
- **`CRD STORE`:** unlocked gear is listed and found by name, and the passive gear and its kits aren't in the game's own store. An order
  with the wrong total is refused; a real one is charged and queued, and nothing is given early. Orders aren't saved while landed.
- **Delivery:** the dropship lands at the Company with only our order, opens by itself and brings the kit.
- **Kits:** visible, not research scrap, turn the effect on, work only once, and are saved with the ship's items. The test sends the
  kit's request itself instead of picking it up and clicking.
- **Effects list:** its text for seconds, moons, quotas and permanent. It doesn't check how it looks, or the key.

The rest, also in 0.5.0 (107 checks then):
- **Experimentation, first:** landing, each battery weapon (Arc Rifle, Turret SMG, Shrink Ray, Freeze Ray) on a spawned
  Hoarding bug, the Specimen Jar on a stunned one, every usable gadget outside, the Lidar and Jammer inside the facility,
  the Relay Beacon (mark and return) and the Recall Beacon (from inside back to the ship), take-off.
- **Packing up traps:** a turret (switched off by the Trap Jammer) and a landmine (by its terminal code): refused while on,
  aimed at and found, replaced by exactly one carryable scrap item that feeds the right research, even if the request comes
  twice. A Portable Mine is refused. It sends the request itself, without holding the key.
- **Orbit:** catalog, robot names, save file round trip, every gear item spawns visibly. Every kind of scrap has a project
  that never runs out. The game saves eight of our items in the ship and loads them back, and gear keeps its uses.
- **The Company:** landing, stations, research start / unlock / effect / cancel, buying, making and taking gear,
  save round trip. A full robot repair: picking up a real broken robot, handing it in (with the bench's own request, not
  the key), and waiting for deadline day. Then the new robot's name, colour, spot and bench, its research and gear-making,
  and whether it's written to the save. Company storage keeps our items and gear's uses (not putting them back).
- **Per-item config** (changes the real settings while the game runs, then puts them back): every item and path has its
  settings, the defaults change nothing, items that are off can't be researched, bought, made, felt or used, gains, caps,
  costs, vanilla upgrades and batteries going back to normal, scrap spawn chances, what's sent to clients (packed and
  unpacked in one game, not over a real connection), and every description at an odd gain.
- **After the Company:** leaving doesn't use up a one-moon effect; landing on a moon again; the effect runs out after it.
- No Company R&D errors in the log.
It can't judge looks, sounds, feel or multiplayer; those stay on the list below. (It hosts through the same call as the
Host button: an earlier shortcut skipped it, and every moon landing hung.)

Also run on RnD-ScrapTest (the same plus Boom_Scraps, HSRScrapLIB, UsualScrap, ReindogAndFriends and the mods they need):
255 kinds of scrap, 186 not vanilla, all with a project that never runs out. That was an earlier 0.5.0 build, before traps
could be packed up and before the hidden-item fix.

## Unreleased (2026-12-05): robot during the landing, broken robots near the entrance, permanent upgrades
- [ ] **(look)** Land at the Company with a profile that has never been there (no `CompanyRnD.spot.v3.json` in its config folder): the robot is standing there while the ship comes down, not popping in after.
- [ ] Walk into a facility on a few moons: a broken robot is a short walk inside the main entrance (or a fire exit). Tell me if it feels too easy or still too hidden.
- [ ] Research a passive upgrade (Plating, say), confirm it at the robot, then check on both players: `RND UNLOCKED` says permanent, the effects list (J) shows it as permanent, and Plating cuts damage on a moon (`PLAYER damage_taken=… plating=N` in the test log). Repeat after quitting and reloading, and for a player who joins late.
- [ ] `CRD STORE` no longer sells passive upgrades, and the bench menu lists them under "Permanent upgrades" instead of offering to make them.
- [ ] An old save with a kit or a robot making a passive upgrade: loads fine, the robot stops making it, the kit says you don't need it.

## Unreleased (2026-12-04 night): handing items in, deadline day, confirming at the robot
- [ ] Two real players: one hands scrap to a bench (and one uses a kit). It should leave the giver's hand on both screens at once,
  and switching to that slot afterwards should show nothing. (Automated `--rnd-mp` LAN run: see the run table.)
- [ ] When research finishes, the robot stands and waves and everyone gets the "walk up to it" notice. At the Company, look at
  its bench and press **E**: the result notice shows and the robot celebrates on both screens. Check the wave and the prompt look right.
- [ ] Meet a quota with research due at the NEXT deadline: it must not finish in orbit right after the quota screen.
- [ ] Get fired with finished, unconfirmed research (the user's answer, 2026-12-05): it is NOT applied; with the default `Keep` it
  still waits at the robot afterwards. (Automated: self-test `fired before confirming` under Keep, Restart and Delete; `reload-fired` run.)
- [ ] Land at the Company with a finished research waiting: a vanilla tip "Research waiting" names the robot, on both players' screens.
- [ ] On a moon, one broken robot is a short walk (4-30 m) inside the main entrance; any others can be anywhere.

## 0.5.2
- [x] `CompanyRnD.Api` (`GetCarriedGear`, `GetPrice`, `HasCharge`): checked in game by Crew Expendable's self-test, 83 of 83 (2026-11-28, one player), with unlocked and locked gear, prices and battery charge. It also loaded in a modpack with 171 plugins. Company R&D's own self-test wasn't run again: nothing else changed.
- [ ] Other players.

## Not tested: 0.5.1
- ~~`GlobalPriceMultiplier` and `Scope`~~: removed on 2026-12-05 (passive upgrades are permanent for the whole crew once researched).
- [ ] With another player: catch a specimen and pack up a trap. Both should see the same value, and the end-of-day total should be right.
- [ ] The guaranteed broken robot on a modded moon (the self-test passed on Experimentation), and that another player
  sees it with the same value.
- [ ] Type `CRD STORE`, `CRD STORE feather 2`, then `CONFIRM`; try `DENY`, a name that matches several things, and not having enough
  credits. Then check that buying from the normal store still works, including its own `CONFIRM`.
- [ ] Order from `CRD STORE` in orbit, then land on a moon (not the Company) and open the dropship. Also with a normal order, with a
  vehicle order, and leaving the dropship unopened (the items should be lost, with a message).
- [ ] Order in orbit, quit and reload: the order should still be coming. Order on a moon, then quit: credits and order both go back.
- [ ] Buy a kit, pick it up and use it: it disappears and the effect starts. A second one says you already have it.
- [ ] The effects list: where it sits, whether it's readable, whether it overlaps anything, **J**, and both settings.
- [ ] The bench menu has no buy buttons.
- [ ] The new models: size and angle in hand, on the ground and on another player; swinging the hammer; pulling the pin on and
  throwing the Frag Grenade and Portable Mine. `crd turn x y z` turns the held model.

## Not tested since the hidden-item fix
- [ ] Quit to the menu, reload the save, and check that our items in the ship are still there. A broken robot's colour
  comes from its network number, so it may change.
- [ ] Leave our items at the Company, land there again, and check that they're back and gear has the same uses left.
- [ ] Leave our items outside on a moon: they should be lost, like vanilla items.
- [ ] Pack up a turret and a landmine by holding the key, and check how they look in your hands and on the ground.

## Needs a second player
- **`CRD STORE`:** a client orders something. Credits change for everyone, the dropship brings it, and either player can use the kit.
  Have the client join late: their effects list should show the right number of quotas.
- **Packing up traps:** a client packs up a turret and a landmine. Both players should see the trap go and one item appear.
- **Modded scrap:** a client (not the host) starts research with modded scrap. The host should accept the same project.
- **Host's config wins:** give the host and a client different per-item settings (for example, Plating off and the LIDAR's
  `YieldGain` at 3 for the host only). The client's bench should match the host's. Join late as well.

## How a test run works
1. **You** do the steps below.
2. **Then just tell me you're done.** Play a **Debug** build (`dotnet build -c Debug`, or `sh tools/selftest.sh` builds one): release builds have no test log. I read the `[RNDTEST]` lines from `BepInEx\CompanyRnD-tests.log` in whichever profile you played (builds now go to RnD-SelfTest, not HomeBase-dev), which keeps every session.
3. Things marked **(look)** only your eyes can judge: tell me what you saw.

**Setup:** in orbit, `crd test` sets up the whole kit, then flies you to Gordion:
- all gear unlocked and 5000 credits;
- every gear item and weapon, with unlimited uses;
- the vanilla gear the tests use: three shovels (to research, to hit with, for shatter), shotguns and shells, stun grenades, lockpicker, zap gun, flashlights, jetpack, walkie, radar booster and knife;
- heavy scrap, and the Hoarding Exoskeleton already on.

`crd enemy <name>` spawns a monster in front of you; `crd gear <id>` gives one item.

**Monsters spawned on Gordion can't move or look around** (the Company moon has no walkable map for them). So on Gordion they're only good as targets: shooting, stunning, catching. Anything where a monster has to walk, chase or see you needs a **moon**.

## 1. On Gordion: the bench and menus
| You do | Log shows |
|---|---|
| Finish a vanilla upgrade (shovel "stronger" or "faster", then `crd finish`), then hit something with a shovel | `RESEARCH complete gear=v_shovel …`, then `UPGRADE shovel force=2` or `UPGRADE wait id=v_shovel … now=…` |
| A long bench menu | **(look):** it scrolls, the selection stays in view, and the footer shows "^/v n MORE" |
| `RND CODEX recall` (one entry) on the terminal; and tell me whether the RND pages you've seen read sensibly | `TERMINAL page="rnd codex recall"` **(look)** |
| Start a project, fly to a moon and back | **(look):** the scrap is still on the bench, locked |
| Quit to the menu and reload | **(look):** research, unlocks, robots, names, colours and positions are all kept |

## 2. On Gordion: looks
| You do | Log shows |
|---|---|
| Hold the **Turret SMG** | `MODEL mirrored_part …` if the mirrored-parts guess was right **(look):** solid, not see-through; flat with the barrel forward. If the angle is off: `crd turn 0 90 0` (or similar) |
| Hold the **Stim Shot** | **(look):** it's visible in your hand (its sound and sparks are confirmed) |
| Use a gear item with `crd limited` on | **(look):** uses left counts down at the top right (the cooldown bar is confirmed) |
| Hold the ray guns | **(look):** Arc green, Shrink magenta, Freeze blue, all glowing |
| Freeze Ray on a spawned monster | **(look):** it turns bluer with each hit, icy blue when frozen |
| Carry the large axle and V-type engine (`crd test` turns the **Hoarding Exoskeleton** on for you) | `EXO … real_weight=… feels=…` (feels lower) |
| **Headlamp** (bought): press **H** | `HEADLAMP toggle on=False/True` **(look):** it switches |

## 3. On Gordion: a spawned monster as a target
Use `crd enemy hoarding`.
| You do | Log shows |
|---|---|
| **Arc Rifle** and **Turret SMG** at it (the Scare Horn's stun is confirmed) | `STUN enemy=… timer=` **above 0** |
| **Freeze Ray** 4 times, then hit it with a shovel | `FREEZE frozen`, a `STUN … timer=` above 0, then `FREEZE shatter force=1->2` |
| Kill or stun it, then use the **Specimen Jar** on it (the catch works; check the specimen now lands at your feet) | `JAR specimen_spawned` **(look):** a coloured jar appears in front of you |
| Research the shotgun's "more shells" and "more damage", then reload and fire at it | `SHOTGUN reloaded shells=3 max=3`, `SHOTGUN hit force=a->b` |
| Research the stun grenade's upgrade, then throw one at it | `STUNGRENADE upgraded …`, `STUN …` |
| **Relay Beacon**: use it once (marks the spot), walk away, then **use it a second time** | `RELAY teleported … to=` the marked spot (marking alone is already confirmed) |
| **Flare Pack** | `USE gear=flare` **(look):** a red light that burns |

## 4. On a moon
| Where | You do | Log shows |
|---|---|---|
| Outside | Fall from a height with **Featherfall**; take any hit with **Plating** | `PLAYER damage_taken=… featherfall=N plating=N` |
| Either | Wear **Hushed Steps** and **Low Profile** near monsters; try **Wayfinder**, **Fog Vision** (fog) and **Float Vest** (water) | **(look):** each does what it says |
| Inside | **Spore Bomb**: stand in the cloud, or use the **Shade Cloak**, while a monster that hunts by sight (Bracken, Thumper, hoarding bug) is near | `UNSEEN enemy=… ignored_player=…` |
| Inside | **Stasis Mine**, **Slime Trap**, **Music Box Decoy** where monsters walk | `STASIS triggered`, `SLIME slowing`; for the decoy **(look):** monsters go to it |
| Inside | **Trap Jammer** next to a turret or landmine | `JAMMER … turrets=N mines=N`, `TURRET active=False` / `MINE armed=False`, then back on |
| Inside | **Breaching Hammer** on a locked door | `HAMMER broke_lock`, `DOOR unlocked` |
| Inside | Upgraded **Lockpicker** on a door; upgraded **Zap gun** on a monster | `UPGRADE lockpick speed=…x`; `UPGRADE wait id=v_zap …` |
| Outside | **Specimen Jar** on a living Forest Keeper, Eyeless dog, Old Bird or Earth Leviathan | `JAR … big=True`, `JAR sample_spawned` |
| Either | Upgraded **flashlight**, **jetpack**, **walkie**, **knife**, **radar booster** in use | `UPGRADE light/jetpack/walkie/knife/radar …` above vanilla |

## 5. Game events and multiplayer
- [ ] **A real deadline day** (not `crd finish`): research finishes as you land at the Company.
- [ ] **Getting fired:** with default settings, research and unlocks are kept.
- [ ] **New save in a used slot:** starts fresh.
- [ ] **With a friend:** they see the same stations and research; their traps, stuns, freeze, shrink and cloak show for you too; `crd` commands refuse to run for them. Their log is on their machine.

## Every test run (56)
These are our own automated checks, plus hand play where a row says so, all with one player.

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
| 2026-12-09 | 0.12.0 code | v81 | 1 | Core essentials, Blame Finder | Full self-test (test-logs/2026-12-09-0.12.0-full) | 233/233 |
| 2026-12-09 | 0.12.0 release build | v81 | 2 (automated LAN, one PC) | MP-CRD0120: Core essentials, Blame Finder | Smoke test: menu, LAN join, land, client death, orbit (test-logs/2026-12-09-0.12.0-lan) | 0 host/client differences, no errors from Company R&D. A first run (…-lan-1-host-fell) had 4: the host was sent to a Cookie pan that had fallen out of the map and fell to its death (y -600); not this mod's doing (0.12.0 only changes placing at the Company and adds an API); the rerun was clean |
| 2026-12-09 | 0.14.1 code (StartOfRound.Start postfixes merged, 5gy slim) | v81 | 1 | Core essentials, Blame Finder | Full self-test (test-logs/selftest-0141.txt) | 233/233; Blame Finder: only the self-test's own DiscardHeldObject call (test code) and LethalLevelLoader's known error |
| 2026-12-09 | 0.15.0 code | v81 | 1 | Core essentials (incl. Reserved Item Slots: Flashlight), Blame Finder, SCPequipment 1.0.0, Elite Flashlight 1.1.0 | `--rnd-weapons` with the 5hs integrations (test-logs/2026-12-09-0.15.0-weapons-equipment) | 32/32: Jailbird a weapon project ($98), spawned; Elite Flashlight needs the Pro-flashlight upgrade, off the game's store page and BUY, in CRD STORE ($50), spawned; Utility belt: Flashlight project, RESERVED page shows research, RESERVED FLASHLIGHT refused, slot locked until researched, then unlocked within 6 s |
| 2026-12-09 | 0.15.0 code | v81 | 1 | Core essentials (incl. Reserved Item Slots), Blame Finder | Full self-test (test-logs/2026-12-09-0.15.0-full) | 233/233 (first run 231: two checks counted the new slot project as Company R&D's own; fixed in the test). Blame Finder: only the self-test's own DiscardHeldObject call and LethalLevelLoader's known error |
| 2026-12-10 | 0.16.0 code | v81 | 1 | Core essentials (incl. Reserved Item Slots), Blame Finder | Full self-test with the new Safe Landmines / Safe Turrets checks (test-logs/2026-12-10-0.16.0-full) | 243/243: a researched set-down turret never targets the player and shot a Hoarding bug, then went back to watching; a researched set-down landmine ignored the player stepping on and off, and its blast didn't hurt the player standing on it (earlier runs 240/242 and 242/243: test-order mistakes, fixed; a safe mine's blast no longer re-triggers itself) |
| 2026-12-10 | 0.17.0 code | v81 | 1 | Core essentials (incl. Reserved Item Slots), Blame Finder | Full self-test with the new safe-trap checks (test-logs/2026-12-10-0.17.0-full) | 250/250: a landmine nobody set down, once researched, was set off by a Hoarding bug and its blast spared the player 5 m away; a researched spike trap's slam didn't crush the player, and a laser-triggered one slammed for a Hoarding bug; no other mods' traps, so no modded projects were added |
| 2026-12-10 | 0.17.0 code | v81 | 1 | Core essentials (incl. Reserved Item Slots), Blame Finder, plus Surfaced 1.7.1, Bozoros 3.0.4, PSCP106 1.1.4 and their libraries | Full self-test with other mods' traps (test-logs/2026-12-10-0.17.0-modded-traps) | 266/266: all five modded projects added; Big Bertha and Old Seamine ignored the player stepping on them, went off for a Hoarding bug, and their blasts spared the player 7 m away; a Hoarding bug walking into a corrosion trap was hurt; a banana peel couldn't grab the player, a Hoarding bug slipped on it (stunned) and the peel was used up; gullible writing's player parts were switched off (tested un-networked: away from a wall it removes itself). Earlier runs 88/91 and 264/266 (the Seamine's trigger is on another child object; a just-spawned monster can't be stunned yet, so the peel now retries; gullible-writing test placement). One test-only error: a Hoarding bug the test spawned near items the test later removed threw a game NullReferenceException 29 times |
