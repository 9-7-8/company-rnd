---
title: Company R&D test plan
by: claude
reviewed: no
date: 2026-11-27
---

# Testing (Claude's draft)

## How a test run works
1. **You** play through the tests below. Each one says what to do and **where**:
   - **Gordion:** the Company moon, where `crd test` takes you.
   - **Moon, outside:** any live moon, outdoors.
   - **Moon, inside:** inside a live moon's facility.
2. **Then just tell me you're done.** I read the test lines myself from `BepInEx\CompanyRnD-tests.log` in the HomeBase-dev profile (it's on this machine; nothing to send). That file keeps every session; the game's own `LogOutput.log` is wiped at each launch. Every test writes lines starting **`[RNDTEST]`**, and I check them against the "Log shows" column. You don't need to watch for numbers; just do the steps.
3. A few things only your eyes can judge: looks, sounds, how it feels. Those are marked **(look)**. Tell me what you saw.

**Before you start:** the `[Debug]` section of the config needs `Commands = true` and `TestLog = true` (TestLog is on by default). In orbit, type `crd test` in chat (open it with **/**). It puts every research scrap, gear item and weapon in the ship, turns on unlimited uses and flies to Gordion. Other commands that help:
- `crd enemy <name>` spawns a creature in front of you (`crd enemy` alone lists them).
- `crd gear <id>` gives you one item.
- `crd finish` completes research.
- `crd credits 5000` sets ship credits.

Creatures spawned on Gordion may not walk around properly (the Company moon isn't built for them), so tests that need an enemy **moving** are marked **Moon**.

## 1. Start-up (anywhere, just launch)
| You do | Log shows |
|---|---|
| Start the game with the mod | `STARTUP version=… bundle=True` and a non-zero `harmony_patched_methods`; plus "Made Breaching Hammer / Frag Grenade / Portable Mine from the vanilla …" |

## 2. Research and the bench (Gordion)
| You do | Log shows |
|---|---|
| Pick up a Hairdryer you've never researched | `HINT item="Hairdryer"` **(look):** a "Research this!" tip on one line |
| Hold it at an idle bench, press E | `RESEARCH start … gear=featherfall track=unlock` |
| `crd finish` | `RESEARCH complete gear=featherfall … unlocked=True` |
| Buy something at the bench | `RESEARCH buy gear=… price=… credits_before=…` |
| Put a **Shovel** on a bench (vanilla gear upgrade), R to pick "faster", E, `crd finish` | `RESEARCH start gear=v_shovel track=cooldown`, then `complete … cooldown=1` |
| Type `RND`, `RND MOONS`, `RND CODEX recall`, `RND COLLECTION` on the terminal | `TERMINAL page="rnd …"` for each **(look):** the pages read sensibly |

## 3. Holding gear (Gordion)
| You do | Log shows |
|---|---|
| Pick up each gear item from `crd test` in turn | `HOLD item=… renderers=N visible_renderers=N pink=False` for each. visible_renderers 0 = invisible; pink=True = broken texture **(look):** it sits sensibly in your hand |
| Hold several heavy items, then research and buy the Hoarding Exoskeleton | `EXO lvl=… real_weight=… feels=…` (feels lower than real) |

## 4. Usable gear (mostly Gordion)
| Where | You do | Log shows |
|---|---|---|
| Gordion | Use the **Recall Beacon** away from the ship | `USE gear=recall`, `RECALL teleported from=… to=…` |
| Gordion | **Relay Beacon:** use, walk away, use again | `RELAY marked`, then `RELAY teleported` (to = the marked spot) |
| Gordion | **LIDAR Pulse** | `LIDAR rays=… hits=…` (hits > 0) **(look):** cyan dots |
| Gordion | **Stim Shot** | `STIM speed_before=… boost=…` |
| Gordion | **Ceiling Hook** at a catwalk or ceiling | `HOOK anchor=… distance=…`, then `HOOK pull_done … left_to_go=` (small) **(look):** the rope and claw |
| Gordion | **Shade Cloak** | `CLOAK player=… seconds=…` |
| Gordion | **Spore Bomb**, **Slime Trap**, **Stasis Mine**, **Music Box Decoy** | `PLACED gear=…` for each; decoy also `DECOY noise … tune=True` |
| Gordion | Use any item twice quickly | the second shows `USE … blocked=cooldown` **(look):** the battery bar refills |
| Moon, inside | **Trap Jammer** near a turret or landmine | `JAMMER … turrets=N mines=N`, `TURRET active=False` / `MINE armed=False`, then back to True later |
| Moon, inside | **Scare Horn** near an enemy | `SCARE … enemies_in_range=N` and `STUN enemy=…` |
| Moon, inside | **Shade Cloak** or stand in a **Spore Bomb** cloud near an enemy | `UNSEEN enemy=… ignored_player=…` |
| Moon, inside | **Slime Trap** in an enemy's path | `SLIME slowing enemy=…` |
| Moon, inside | **Stasis Mine** where an enemy walks | `STASIS triggered enemy=…` |
| Moon, inside | **Music Box Decoy** | `DECOY noise …` **(look):** enemies wander over |

## 5. Weapons
| Where | You do | Log shows |
|---|---|---|
| Gordion | **Portable Mine:** pull the pin and throw it | `MINE lands_where_thrown` (or `moved_ahead`), `MINE placed`, `MINE armed=True`, and no `PLAYER died` |
| Gordion | Drop a mine and stand still | `MINE moved_ahead`; `armed=True` only once you're clear |
| Gordion + `crd enemy` | **Frag Grenade** next to an enemy | `FRAG exploded … enemies_within_hurt=N`, then `DAMAGE enemy=…` |
| Gordion + `crd enemy` | **Turret SMG**, **Arc Rifle**, **Shrink Ray**, **Freeze Ray** at an enemy | `GUN gear=… battery_before/after`, `GUN … target=<enemy>`, `GUN host_hit`. Shrink: `SHRINK start/end`. Freeze: `FREEZE chill … hits=1/4`, then `FREEZE frozen` **(look):** beam colours, SMG muzzle flash |
| Gordion + `crd enemy` | Freeze an enemy, then hit it with a shovel | `FREEZE shatter force=1->2` |
| Gordion + `crd enemy` | **Specimen Jar** on a stunned or dead small creature (e.g. `crd enemy hoarding`, stun or shrink it first) | `JAR host_catch … stunned=True`, `JAR specimen_spawned` |
| Moon, inside | **Breaching Hammer** on a locked door | `HAMMER broke_lock`, `DOOR unlocked` |
| Moon, outside | **Specimen Jar** on a living Forest Keeper, Eyeless dog, Old Bird or Earth Leviathan | `JAR host_catch … big=True`, `JAR sample_spawned` |
| Moon (fall from a height) | Take fall damage with **Featherfall**, any damage with **Plating** | `PLAYER damage_taken=… featherfall=N plating=N` (I compare with and without) |

## 6. Vanilla gear upgrades (Gordion unless noted)
Research an upgrade first (bench, then `crd finish`), then:
| You do | Log shows |
|---|---|
| Hit something with the **shovel** | `UPGRADE shovel force=N` and `UPGRADE wait id=v_shovel vanilla=…s now=…s` |
| Stab with the **knife** | `UPGRADE knife force=N`, `knife next_hit_after=…` |
| Turn on a **flashlight** / pro-flashlight | `UPGRADE light … range=…` |
| Use **jetpack**, **walkie**, **boombox**, **radar booster** | `UPGRADE jetpack …` / `walkie …` / `battery item=… seconds=…` |
| Fire and reload the **shotgun** (upgraded shells) | `SHOTGUN reloaded shells=N max=N`, `SHOTGUN fired`; damage: `SHOTGUN hit force=a->b` (needs an enemy) |
| Throw an upgraded **stun grenade** near an enemy | `STUNGRENADE upgraded …` and `STUN enemy=…` |
| **Zap gun** on an enemy (Moon, inside) | `UPGRADE wait id=v_zap …` |
| **Lockpicker** on a locked door (Moon, inside) | `UPGRADE lockpick speed=…x` |

## 7. Multiplayer (with a friend, any of the above)
Have the friend use a few items while you host. Both logs show the same `PLACED`, `STUN`, `FREEZE`, `SHRINK` and `CLOAK` lines, marked `host` in yours and `client` in theirs. Their log is on their machine, so send me that one if you can.

## Confirmed so far (2026-11-27)
- **Research:** start research, take back the same day, and `crd finish`.
- **The Company as a base:** items left at the Company stay; the drop ship opens by itself; ship furniture placed outside stays through takeoffs and landings and only exists at the Company.
- **Looks:** no pink textures. A broken robot keeps its colours on the bench, and the apparatus shows on the bench while it's researched.
- **Gear and weapons:** the Frag Grenade explodes (damage untested). The Portable Mine works, but its placement has changed since. The Spore Bomb works at Gordion. The Ceiling Hook pulls you up (it has a new model since).

## Confirmed from the log (2026-11-27, Gordion session)
Read from `[RNDTEST]` lines; no errors from the mod in that session.
- **Start-up:** bundle loaded, 42 game methods patched.
- **Research:** 13 projects started from scrap, specimens and vanilla gear (Boombox, Shovel, Walkie-talkie, Spray paint).
- **Holding:** every item held showed visible renderers and no pink.
- **Gear:**
  - Recall Beacon teleported you.
  - Relay Beacon marked a spot (its second use, the teleport back, wasn't tried).
  - LIDAR Pulse: 790 of 800 rays hit.
  - Stim Shot: speed boost.
  - Ceiling Hook pulled twice (it stops about 2 m below a ceiling anchor, as your body can't go into the ceiling).
  - Spore Bomb, Slime Trap and Music Box Decoy placed; the decoy's jester tune loaded.
  - Cooldown blocks work, and unlimited uses (`crd test`) held.
- **Weapons:**
  - Arc Rifle, Turret SMG, Shrink Ray and Freeze Ray fire and drain the battery by the right amounts (no enemy was hit).
  - Portable Mine: landed by you, so it was moved 2.5 m ahead, armed a second later, and later went off (set off by the frag grenade nearby).
  - Frag Grenade exploded.
- **Not reached yet:** anything needing an enemy (damage, stuns, freeze/shatter, shrink, jar catch), the Trap Jammer next to a turret or mine, Stasis Mine, Shade Cloak, the hammer on a door, and finishing a vanilla upgrade to see it applied.
- **One death:** "Blast" on a moon after leaving Gordion. No landmine went off before it (that would be logged), so it wasn't one of ours; probably an Old Bird or a modded explosive.

## If something goes wrong
Tell me; I read the log myself. It's at:
`%APPDATA%\Thunderstore Mod Manager\DataFolder\LethalCompany\profiles\HomeBase-dev\BepInEx\LogOutput.log`
