---
title: Company R&D: what still needs testing
by: claude
reviewed: no
date: 2026-11-27
---

# Still to test (Claude's draft)
Only what hasn't been confirmed yet. What's already confirmed is in [docs/test-results.md](docs/test-results.md).

## How a test run works
1. **You** do the steps below. Each one says **where**:
   - **Gordion:** the Company moon.
   - **Moon, outside:** any live moon, outdoors.
   - **Moon, inside:** inside a live moon's facility.
2. **Then just tell me you're done.** I read the `[RNDTEST]` lines from `BepInEx\CompanyRnD-tests.log` in the HomeBase-dev profile, which keeps every session, and check them against "Log shows".
3. Things marked **(look)** only your eyes can judge: tell me what you saw.

**Setup:**
- Make sure `[Debug] Commands = true` and `TestLog = true` are set in the config.
- In orbit, `crd test` sets up the whole kit for this list, then flies you to Gordion:
  - all gear unlocked (for buying, passive gear and the exoskeleton) and 5000 credits;
  - every gear item and weapon, with unlimited uses;
  - the vanilla gear the tests use (boombox, two shovels, shotguns and shells, stun grenades, lockpicker, zap gun, flashlights, jetpack, walkie, radar booster, knife);
  - two heavy pieces of scrap.
- `crd scrap` adds one of every research scrap if you want more to research.
- `crd enemy <name>` spawns a creature in front of you. Enemies may not walk around properly on Gordion, so tests that need one *moving* are marked Moon.
- `crd finish` completes research, `crd credits 5000` sets credits, `crd gear <id>` gives you one item.

## 1. Research and the bench (Gordion)
| You do | Log shows |
|---|---|
| Hold a **Boombox** (it sits on the utility belt) at an idle bench, press E | `RESEARCH consumed item="Boombox" slot=50`, and it's gone from your hands |
| Hold a **Shovel** at a bench and press **R** a few times | `RESEARCH cycle … option=2/2 …` **(look):** the centre prompt names the project and changes |
| Buy something at a bench | `RESEARCH buy gear=… price=…` |
| Finish a vanilla upgrade: shovel "stronger" or "faster", then `crd finish` | `RESEARCH complete gear=v_shovel …`, then hitting something shows `UPGRADE shovel force=2` or `UPGRADE wait id=v_shovel … now=…` |
| Robot menu: rename a robot and press Space; press Esc | no jump; `MENU esc_closed_robot_menu`, and the pause menu stays shut |
| Type `RND`, `RND MOONS`, `RND CODEX recall`, `RND COLLECTION` on the terminal | `TERMINAL page=…` **(look):** the pages read sensibly |
| Start a project, fly to a moon and come back | **(look):** the scrap is still on the bench and the prompt says it's locked |
| Quit to the menu and reload | **(look):** research, unlocks, robots, names, colours and positions are all still there |

## 2. Looks and feel (Gordion)
| You do | Log shows |
|---|---|
| Hold the **Turret SMG** | **(look):** flat, barrel forward, not translucent. If it's wrong, try `crd turn 0 90 0` or similar until it's right; I'll save the angle from the log (`MODEL turn …`) |
| **Stim Shot** | `STIM …` **(look):** it's visible in your hand; hiss, jolt, green sparks |
| Use any gear item | **(look):** uses left shows at the top right; the battery bar empties and refills with the cooldown |
| Ray guns side by side | **(look):** Arc green, Shrink magenta, Freeze blue, all glowing |
| Hold heavy items with the **Hoarding Exoskeleton** researched and bought | `EXO … real_weight=… feels=…` |

## 3. Gear that needs no enemy
| Where | You do | Log shows |
|---|---|---|
| Gordion | **Relay Beacon:** use it, walk away, use it again | `RELAY teleported … to=` the marked spot |
| Gordion | **Flare Pack** | `USE gear=flare` **(look):** a red light that burns |
| Gordion | **Shade Cloak** | `CLOAK player=… seconds=…` |
| Gordion | **Stasis Mine** | `PLACED gear=stasis` **(look):** the cyan ring |
| Moon, outside | Fall from a height with **Featherfall**, and take any damage with **Plating** | `PLAYER damage_taken=… featherfall=N plating=N` |
| Moon | **Headlamp**, **Wayfinder**, **Fog Vision** (foggy weather), **Float Vest** (a moon with water), **Hushed Steps**, **Low Profile** | **(look):** each does what it says |

## 4. Anything with an enemy
Do these on Gordion with `crd enemy hoarding` (or another), or on a moon:
| You do | Log shows |
|---|---|
| **Turret SMG** at an enemy; **Arc Rifle** again for its stun (its damage is confirmed) | `GUN … target=<enemy>`, `DAMAGE enemy=… force=…`, `STUN … timer=` above 0 |
| **Shrink Ray** at an enemy | `SHRINK start enemy=…`, later `SHRINK end` |
| **Freeze Ray** 4 times at one enemy, then hit it with a shovel | `FREEZE chill … 1/4`…`FREEZE frozen`, then `FREEZE shatter force=1->2` |
| **Frag Grenade** next to an enemy | `FRAG exploded … enemies_within_hurt=1+`, `DAMAGE …` |
| **Specimen Jar** on a stunned, shrunk or dead small creature | `JAR host_catch …`, `JAR specimen_spawned` |
| Upgraded **shotgun** (more shells or damage): reload, fire at an enemy | `SHOTGUN reloaded shells=N max=N`, `SHOTGUN hit force=a->b` |
| Upgraded **stun grenade** near an enemy | `STUNGRENADE upgraded …`, `STUN …` |
| **Scare Horn** near an enemy (again: every stun was being ignored, now fixed) | `SCARE … enemies_in_range=1+`, `STUN … timer=` above 0, and the enemy stops |

## 5. Moon only
| Where | You do | Log shows |
|---|---|---|
| Moon, inside | **Trap Jammer** next to a turret or landmine | `JAMMER … turrets=N mines=N`, `TURRET active=False` / `MINE armed=False`, then back on |
| Moon, inside | **Breaching Hammer** on a locked door | `HAMMER broke_lock`, `DOOR unlocked` |
| Moon, inside | **Lockpicker** with its upgrade | `UPGRADE lockpick speed=…x` |
| Moon, inside | **Zap gun** with its upgrade on an enemy | `UPGRADE wait id=v_zap …` |
| Moon, inside | **Portable Mine** where an enemy walks | `MINE detonated … ours=True` with no player nearby |
| Moon, inside | **Stasis Mine**, **Slime Trap**, **Music Box Decoy** where enemies walk | `STASIS triggered`, `SLIME slowing`, and enemies come to the decoy **(look)** |
| Moon, inside | **Shade Cloak**, or stand in a **Spore Bomb** cloud near an enemy | `UNSEEN enemy=… ignored_player=…` |
| Moon, outside | **Specimen Jar** on a living Forest Keeper, Eyeless dog, Old Bird or Earth Leviathan | `JAR … big=True`, `JAR sample_spawned` |
| Moon | An upgraded **flashlight**, **jetpack**, **walkie**, **knife**, **radar booster** in use | `UPGRADE light/jetpack/walkie/knife/radar …` with values above vanilla |

## 6. Game events and multiplayer
- [ ] **A real deadline day** (not `crd finish`): research finishes as you land at the Company.
- [ ] **Getting fired:** with default settings, research and unlocks are kept.
- [ ] **New save in a used slot:** starts fresh.
- [ ] **With a friend:** they see the same stations and research. Their gear effects (placed traps, stuns, freeze, shrink, cloak) show for you too, and `crd` commands refuse to run for them. Their log is on their machine, so send it if you can.

## If something goes wrong
Tell me; I read the logs myself.
