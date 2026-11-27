---
title: Company Home Base mod: plan
by: claude
reviewed: no
date: 2026-11-27
---

# Company Home Base: plan (Claude's draft)

the user's idea (2026-11-27): endgame material for Lethal Company. Players buy permanent upgrades that give a reason to keep playing on the same save. The Company moon (71 Gordion) becomes a home base, like Phasmophobia's, where you can:
- make the place prettier,
- store spare gear,
- build museums of things you've found,
- upgrade things, such as the suit.

## How doable is it?

**Overall: doable if built in phases. Each phase is a working mod on its own.** The early phases are ordinary Lethal Company modding. The last phase, decorating and building on the moon, is the hard one, because it needs Unity art work as well as code.

| Phase | What you get | Difficulty | Main risk |
|---|---|---|---|
| 1. Upgrades | Permanent upgrades (suit, stamina, carry weight, and so on) bought from the terminal and saved with the save file | Easy–moderate | Making upgrades sync to every player in multiplayer |
| 2. Storage | A locker or depot at the Company that holds spare items between days | Moderate | The game deletes items left off the ship, so the mod has to save and respawn them itself |
| 3. Museum | Display stands for scrap, with rewards for completing collections | Moderate | Placing items and keeping them put across reloads |
| 4. Base building | Decorations and new rooms or areas on the Company moon | Hard | Needs the Unity editor, models and asset bundles, and can break when the game updates |

### Why the Company moon is tricky (and how to handle it)
- **The game unloads the moon when the ship leaves.** Anything not on the ship is lost. So the mod keeps its own record ("this item, at this spot") and rebuilds the base every time you land at the Company.
- **Getting fired wipes the save.** In the vanilla game, failing quota resets everything. For a "keep playing" mod we have to choose what survives a firing (question 1).
- **Multiplayer.** The host owns all spawned objects (Unity Netcode), so every placement, purchase and storage action goes through the host. All players need the mod installed.
- **Game updates** can break patches. Keeping most of the logic in our own code, with only a few small patches on the game's code, keeps the damage small.

### Existing mods that overlap (to check before building)
- **Lategame Upgrades**: terminal-bought upgrades. Phase 1 could work alongside it or skip what it already does.
- **ShipInventory**: stores items in the ship. It shows one way to store items "abstractly" instead of as physical objects.
- **LethalLib / LethalLevelLoader**: libraries for registering custom items and networked objects, and for changing moons. We would build on these instead of writing it all ourselves.

## Tools needed
- Lethal Company installed (Steam), plus BepInEx and r2modman for testing.
- .NET SDK and an editor (VS Code or Visual Studio) for the C# plugin.
- **Phase 4 only:** the Unity editor at the version the game uses (2022.3.9f1 as of the last version I know of; to confirm), to build asset bundles.
- Two game instances, or a friend, to test multiplayer.

## Proposed order
1. Phase 1, upgrades: the fastest playable win, and it proves the saving and syncing system the other phases will reuse.
2. Phase 2, storage: first use of the Company moon, with abstract storage (a depot terminal) before physical shelves.
3. Phase 3, museum: physical display stands, reusing Phase 2's save-and-respawn code.
4. Phase 4, decoration: start with game models that already exist (ship furniture) placed on the moon, then add custom art.

## Open design decisions
Asked in the session on 2026-11-27. Answers are recorded below as they come in.

## Decisions (the user, 2026-11-27)
- **What survives a firing:** set in the config file. There are four on/off settings, all on by default: **gear**, **scrap**, **upgrades**, **cosmetics**. Each one switches off separately.
- **Currency:** normal ship credits.
- **Upgrades:** crew-wide. Bought once, they apply to everyone.
- **Players:** built and tested for multiplayer (with friends) from the start.

### What this means for the build (my reading)
- Base data is saved in **our own file per save slot**, not inside the game's save file, so a firing can't wipe it unless the config says it should. When the game resets after a firing, the mod deletes only the categories that are switched off.
- The host owns the config settings and the saved data, and sends them to the other players when they join, so everyone sees the same base.
- Credits are already synced by the game, so buying uses the game's own purchase path and doesn't need a new one.
