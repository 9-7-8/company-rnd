---
title: Company Home Base mod: plan
by: claude
reviewed: no
date: 2026-11-27
---

# Company R&D: plan (Claude's draft)

The mod is named **Company R&D** (2026-11-27). Its full design is in TECH-TREE.md, which takes precedence over anything here.

## The idea (the user, 2026-11-27, in her words, lightly trimmed)
> "I want to do macro progression through research which unlocks better gear, and the research is gated behind finding specific mobs or scrap items on the planet."

- The Company moon (71 Gordion) is a **home base where you research things you bring back**. You pay, and a little robot researches them. It works like an extraction shooter.
- You **abduct hostile mobs**, shrink them down, and study them or keep them as pets.
- Research unlocks **better weapons** and **one-use gear**. Example: a one-time teleport back to the ship. To get it, you find a broken-teleporter scrap part and research it at the Company.
- You can **store decorations** and use them on the ship *and* to decorate the Company moon.
- Plain stat upgrades are **out of scope**. Lethal Progression and Lategame Upgrades already cover them, and this mod stays compatible with both.

## The core loop (my reading)
1. On a moon, you find a **research item**: special scrap (a broken teleporter core, say) or a **captured specimen**.
2. You choose between selling it for quota money and **bringing it to the Company research station**.
3. You pay credits and the robot researches it over **N days**.
4. Research **unlocks a blueprint**. The item can then be bought from the terminal store.
5. Higher tiers need rarer finds: rare scrap, dangerous mobs, items found deeper in the facility.

The tension in the loop is the extraction-shooter one: **every research item is scrap you didn't sell**.

## How doable is it?

| Part | Difficulty | Notes |
|---|---|---|
| Research station, queue, tech tree, saving, multiplayer sync | Moderate | All code, no art. This is the core of the mod, and everything else plugs into it. |
| One-use teleporter | Easy | The game already has teleport-to-ship code (the ship teleporter). We wrap it in a single-use item. |
| Other consumables and gear | Easy–moderate per item | Logic is easy. Each item needs a model, and we can start by reusing or re-colouring vanilla models. |
| New research scrap that spawns on moons | Moderate | Custom scrap items through LethalLib. It needs simple models and asset bundles. |
| Better weapons | Moderate | Built on the game's shovel and shotgun code. Balancing takes playtesting. |
| Capturing mobs as specimens | Moderate–hard | A capture tool that turns a stunned or weakened enemy into a "specimen jar" item. Each enemy type behaves differently, so we start with 2–3 enemies. |
| Live pets wandering the base | Hard | Real enemy AI is complex. Shrunk-down models in containment tanks come first, and simple wandering pets maybe later. |
| Storage depot for spare gear | Moderate | The game deletes items left off the ship, so the mod saves and respawns them itself. |
| Decorating the Company moon with ship furniture | Hard | The game's build mode only works inside the ship, so it needs its own placement system. |

**Verdict:** the research loop with a first handful of unlocks is a realistic first release. Specimens, pets and moon decorating are the long tail. They're doable, but each one is a project on its own.

### Technical facts that shape the design
- **The game unloads the Company moon when the ship leaves.** The research station, stored gear and decorations live in the mod's save data, and the mod rebuilds them each time you land.
- **Multiplayer:** the host owns all saved data and spawned objects, and every player needs the mod installed.
- **Game updates can break mods.** Keep most of the logic in our own code and only a few small patches on the game.

## Phases
1. **Research core.** A station at the Company, a research queue that takes days, a tech tree, an unlock store, saving and sync. It uses *vanilla* scrap as research inputs so we can test the loop without making art.
2. **First unlocks.** The one-use teleporter (from new "broken teleporter" scrap), one or two other consumables and one weapon.
3. **Storage depot** at the Company for spare gear.
4. **Specimens.** A capture tool, specimen jars, research from specimens, and display tanks at the base.
5. ~~Base dressing~~: **cut on 2026-11-27.** No decorations. Specimen displays and shelves stay (see TECH-TREE.md).

## Decisions (the user, 2026-11-27)
- **What survives a firing:** set in the config file. There are four on/off settings, all on by default: **gear**, **scrap**, **upgrades**, **cosmetics**. Each one switches off separately.
  - My reading of how they map: *gear* = stored and bought gear, *scrap* = stored scrap and specimens, *upgrades* = research unlocks, *cosmetics* = decorations.
- **Currency:** normal ship credits.
- **Unlocks:** crew-wide, bought or researched once for everyone.
- **Players:** built and tested for multiplayer (with friends) from the start.
- **No stat upgrades** in this mod. It sits alongside Lategame Upgrades and Lethal Progression.

### What this means for the build (my reading)
- Base data is saved in **our own file per save slot**, not inside the game's save file, so a firing only deletes the categories that are switched off.
- The host's config and data are sent to the other players when they join.
- Purchases go through the game's own credit and store system.

## Tools needed
- Lethal Company (Steam), BepInEx and r2modman for testing.
- .NET SDK and VS Code or Visual Studio.
- The Unity editor at the game's version, **2022.3.62f2** (from the game's globalgamemanagers file) (read from the game's `UnityPlayer.dll` on the laptop, 2026-11-27), needed from Phase 2 for models and asset bundles.
- On the laptop the game is at `C:\Program Files (x86)\Steam\steamapps\common\Lethal Company`. The game folder has leftover BepInEx loader files (`winhttp.dll`, `doorstop_config.ini`) but no `BepInEx` folder, so they load nothing unless a mod manager supplies one.
- Two game instances, or a friend, for multiplayer tests.

- **Updated 2026-11-27 after the tech tree review:** research has **no credit fee**, because giving up the scrap is the cost. Specimens are used up too, so there are no display tanks. Timed buffs (detection, fall damage, vision and so on) are in scope as consumables. Broken robots add research slots. TECH-TREE.md is now the source for all of this.
- **Research consumes the item.** You either sell it or research it.
- **Research takes in-game days**, 1–3 depending on tier, while you're out on runs.

## Setup (the user, 2026-11-27)
- **Profile `HomeBase-dev` built on disk on 2026-11-27** (the user chose that over clicking it herself) at `%APPDATA%\Thunderstore Mod Manager\DataFolder\LethalCompany\profiles\HomeBase-dev`. It has BepInExPack 5.4.2305, Lategame Upgrades 3.14.3, and the mods Lategame Upgrades needs: LethalLib 1.2.0, CSync 5.0.1, InputUtils 0.7.14, Interactive Terminal API 1.3.3, HookGenPatcher 0.0.5, FixPluginTypesSerialization 1.1.4, MonoDetour and MonoDetour_BepInEx_5 0.7.1900. All are the latest versions on Thunderstore. I also wrote the manager's `mods.yml` by hand. Not yet launched in-game. The script that built it was a one-off in the session scratchpad.
- Lethal Company is installed on **the laptop**. It may already have mods. Wiping them is OK, but she'd rather have a **new profile in her Overwolf mod manager (CurseForge) with only Lategame Upgrades and this mod**.

## After the first friends session (the user, 2026-12-05; Claude's reading of the details)
Her words are in `notes/2026-12-05-user-playtest-fixes.md`; TECH-TREE.md has the design changes.
- **The robot during the landing:** the first robot's spot at the vanilla Company is built in, so it's there from the start of the landing even on a new install (it used to wait for a spot remembered from an earlier visit in that mod profile).
- **Broken robots near the entrance:** *Claude's reading of the distance:* one of the facility's own scrap spots 4 to 30 m along the walkable path from the inside of an entrance, chosen at random from the five nearest. 4 m keeps it out of the doorway; 30 m is roughly the first room or corridor past the entrance in the vanilla facilities, close enough to walk into on the way in, while picking from five spots keeps it from always being in the same place. The guaranteed one is by the main entrance; ones that spawn by chance go by the main entrance or a fire exit. If no spot is that close, the nearest three are used.
- **Passive upgrades are permanent once researched**, for the whole crew; nothing to buy or turn back on.
