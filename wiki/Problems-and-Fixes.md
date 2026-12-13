# Problems and fixes

> **Spoilers:** this page explains how everything works.

## Back up first
Close the game, then copy **all** of these:

| What | Where |
|---|---|
| The game's saves | The game's save folder (the default file names start with `LCSaveFile`) |
| Your research | The `CompanyRnD` folder in that save folder. Each research file has the same name as its game save, with `.json` added. |
| Your settings | `BepInEx/config/nine78.companyrnd.cfg` |
| Your robot colours, if you've added any | `BepInEx/config/CompanyRnD/` |
| The first station's remembered spot (you don't have to copy this) | `BepInEx/config/CompanyRnD.spot.v3.json` |

If you use a mod manager, the `BepInEx` folder is in your profile. Keep each game save with its research file, because they need to match. Also write down your mods and their versions. **Back up before you add, update, remove or put back any mod that adds items**, and before you turn on `BuyStockVersion`.

## Adding, updating or removing the mod
### Adding it to a save you already have
If there's no research file, the mod starts with `StartingRobots` robots (one by default) and no research. Your game save doesn't have to be new.

**Back up first.** The mod's notes say the game saves items by their place in its item list. Adding this mod can change that list, especially if you have other mods that add items. **Modded items already in the save could turn into different items.** We haven't confirmed which saves or mod combinations this affects. Use a copy of your save to check before you keep playing.

### Updating it
1. Back up the files listed above.
2. Close the game and update the mod for **everyone** in the lobby.
3. Read the changelog for warnings.
4. Load the save and check your items before you play.

Research and settings are normally kept. If an update changes where stations should go by default, the mod can place every station again. If you're updating from 0.3.x, it tries to copy your old settings to the new file. The old file then gets `.old` added to its name.

### Removing it
The mod doesn't clean up after itself. These stay on your computer unless you or your mod manager removes them:
- research files
- settings
- robot colours
- the saved station spot

Without the mod, robots, its effects and its upgrades don't work. Items left at the Company aren't put back, and orders aren't delivered. The mod no longer hides furniture or keeps it at its Company spot. We haven't confirmed where furniture will be, so move it back into the ship first.

**The game's save could still have items from this mod.** We haven't confirmed whether they'll disappear, turn into something else or cause errors. Other modded items could change too. Use a copy of your save to check. To reduce the risk, use or sell this mod's items before you remove it.

### Putting it back
If the game's save and research file still have matching names, the mod loads the old research. Use the same mods and versions as before if you can. This doesn't mean items that have already changed will turn back.

**If you deleted a save while the mod was removed, its research file wasn't deleted.** If you made a new save in the same slot, it can get the **old research** when you put the mod back. To stop this, close the game and move the old research file somewhere safe before you host that slot.

### BuyStockVersion
- **Turning it on adds items, which changes the game's item list.** Turning it off takes them away. Either change could turn modded items in a save into different items.
- Make a backup first, then restart the game after you change it. Use the same value for everyone in the lobby.

See [Settings](Settings.md).

## Find your problem
### Robots, stations and models
| Problem | What might be causing it, and what to try |
|---|---|
| **There's no station or robot** | Stations only appear at the Company. On the game's own Company map, the first robot has a built-in spot, so it's there during the landing. If another mod changed the map and there's no saved spot, the mod needs to find one, so wait until you've landed. Look near the selling desk and in front of the ship's door. See [Robots](Robots.md). If the log says there's no clear floor or ground, another mod might have changed the Company's map. |
| **The station is somewhere you can't reach** | If you can look at its bench, try moving it. See [Robots](Robots.md). Each save has its own spots, so changing `CompanyRnD.spot.v3.json` won't move stations in a save you already have. Report the problem with your log. |
| **There are plain boxes instead of stations** | The log says `No asset bundle`. The `companyrnd` file has to be in the same folder as the mod's DLL. Reinstall the whole mod, not just the DLL. Without that file, the Broken robot item is off too. |
| **Models look pink** | The mod swaps its models' shaders for the game's. If that doesn't work, reinstall the mod, then check the log for shader or graphics mod errors. Try it without any graphics mods. |
| **I can't see a Flare Pack that has just appeared** | In 0.5.2, ones that appear without being dropped by a player could be buried in the ground. This is fixed in 0.5.3. Our tests found that ones from the dropship, from a robot and left at the Company now rest on the ground. |
| **Items look plain, or like recoloured vanilla items** | A model is missing from the `companyrnd` file. Update or reinstall the whole mod. The Turret SMG, packed-up traps, Company Shotgun and (stock) items use the game's models on purpose. |
| **The Turret SMG or Disarmed turret looks see-through** | This is fixed in 0.5.3. Update the mod. |
| **The Turret SMG is at an odd angle** | This is a known problem. See [Turret SMG](Item-Turret-SMG.md). |
| **A robot is the wrong colour** | A new colour can take a moment to appear. If it's always `factory`, check that its colour file is in the right place and that the log doesn't have a warning. Everyone needs the same files. See [Robots](Robots.md). |
| **A robot isn't moving** | Robots sleep when they don't have a job. Their movement is only for show. Check the bench menu or `CRD STATUS` to see what it's doing. |
| **There aren't any Broken robots** | Check that `Broken robot` and `Robot repair` are both turned on. If the mod can't find anywhere to put the extra one, or the moon doesn't spawn scrap in the usual way, there might not be one. It also might not be close by. Check the host's log. |

### Keys and prompts
| Problem | What might be causing it, and what to try |
|---|---|
| **E doesn't work at a bench** | Get within 3 m and look straight at the bench, its item or its package. Close the chat and terminal. Benches always use **E**, even if the prompt shows a different interact key. |
| **R doesn't switch projects** | Put the item down, then look at **that item**. If it only has one available project, or the ship has left since you started it, R won't do anything. If `AnyoneCanUse` is off, only the host can do this. |
| **I can't take my scrap back** | You need an empty slot, and can't be holding a two-handed item. You have to do it before the ship leaves. It might already belong to a finished project, or someone else might have taken it. |
| **B doesn't move a station** | Use your own build mode key. Look at the bench with nothing in your hands, or use its menu. If `AnyoneCanUse` is off, only the host can move stations. |
| **I can't place furniture outside** | Make sure you've landed at the Company, are within 80 m of the ship and aren't about to leave. Close the chat and terminal. See [The Company base](The-Company-Base.md). |
| **I can't pack up a trap** | Switch it off, get within 3 m and make sure nothing's in the way. Don't look at anything else you can interact with. Hold your interact key for 1.5 seconds. You can't do this at the Company, or with Portable Mines. See [The Company base](The-Company-Base.md). |
| **H or J doesn't work** | For H, your Headlamp needs to be on you with time left. For J, `ShowEffects` needs to be on. Neither works while you're typing, using the terminal or in a bench menu. Check the key's name in [Settings](Settings.md). If it isn't a real key name, or it's `None`, nothing happens. |
| **One key does two things** | The mod checks some keys directly, so another mod can use the same one. You can change H and J in [Settings](Settings.md). You can't change the mod's **E**, **R**, **Tab** or **Esc**, so change the key in the other mod. See [Keys and prompts](Keys-and-Prompts.md). |
| **A prompt shows the wrong key** | This is a known problem with benches. They use **E**, even if you've changed your interact key. Tips for gear always say `[LMB]`, but using gear goes through the game's own item control. |
| **A message didn't appear** | The mod doesn't show a notice again if it's exactly the same as its last one. Other tips can also replace it. Check `CRD STATUS`, the bench or your items. |

### Research
| Problem | What might be causing it, and what to try |
|---|---|
| **A bench won't take my scrap** | Check its robot is idle and that you're allowed to use it. Players' bodies, kits and most of this mod's gear can't be researched. All the item's projects might be turned off, finished, or need other gear first. See [Research](Research.md). |
| **I could choose a project, but nothing happened** | The host's game might have refused it. Another player might have started a project there first, or you might have different versions, settings or tags. Everyone should use the same ones. See [Playing together](Playing-Together.md). |
| **A project hasn't finished** | If you started it on a deadline day, it finishes on the next one. Use `CRD STATUS` to check its date. In 0.5.2, if you were fired while `ResearchInProgress` was `Keep`, it could take several more quotas. Updating won't fix a date that's already wrong. See [What you keep and lose](What-You-Keep-and-Lose.md). |
| **A project finished, but its level didn't change** | The step might need more pieces, or two robots might have researched the same unlock or last piece. The bench or its message shows your progress. If Gain is low, some steps don't change much by themselves. See [Research](Research.md) and [Settings](Settings.md). |
| **Modded scrap has uses that don't make sense** | Its name might match part of another word, or the mod might have used its closest match. You can use `ExtraTags` or a tag file to change its tags. See [Other mods](Other-Mods.md). |
| **My tags don't work** | Check the item's exact name and the way you've written the tags. Restart the game after changing them. If one JSON file can't be read, any files after it aren't loaded. Everyone should use the same tags. |
| **All my research has gone** | **Close the game now, before doing anything else.** Copy the research file and the log. If the log says `Couldn't load R&D save`, the mod couldn't read the file and started a new one. It might already have saved over the old file. Use your backup of **both** the game's save and the research file. If neither has changed, check you're using the right save slot and host. |

### Gear, effects and orders
| Problem | What might be causing it, and what to try |
|---|---|
| **`CRD STORE` or `CRD` doesn't work** | Type the command on the ship's terminal, not in chat. `CRD` (or the old `RND`) has to be the first word. Try `CRD` by itself. If that isn't recognised, check the mod is installed and look at the start of the log. Another terminal mod might handle the command first. |
| **The store doesn't have my gear** | Unlock the gear first. You can't buy vanilla upgrades or robot repair. Check that the host hasn't turned the gear off. |
| **I can't use my kit** | Kits are from saves made with version 0.5.5 or earlier. Once that upgrade is researched, the crew doesn't need it. Otherwise you might already have an effect that's at least as good, or the host might have turned it off. You keep the kit. See [Passive upgrades](Wearable-Gear.md). |
| **Research finished, but nothing changed** | Walk up to its robot at the Company and press **E** to confirm it. The result is applied then. |
| **My order hasn't arrived** | Land on a moon and wait for the dropship. On other moons, you have to open it. At the Company, it opens by itself. See how many items are on the way on `CRD STORE`. If the game closed before saving in orbit, your order goes back to its last save. Being fired cancels it. |
| **The store says something is on the way after it's been lost** | If the ship left while the dropship still had items, the number might not update until another dropship lands. We haven't confirmed when this happens. Those items can't be recovered. |
| **Finished gear isn't on a bench** | Check `CRD STATUS`. Someone else might have taken it, the batch might not have finished, or the gear might be turned off. If there are several kinds, the bench only offers one at a time. |
| **An effect has gone or ended early** | One-moon effects end after you leave a moon. Quota effects end when a deadline day starts, even if you only turned them on the day before. Check the host's settings. If you aren't using a Steam ID, check that your player name hasn't changed. See [What you keep and lose](What-You-Keep-and-Lose.md) and [Playing together](Playing-Together.md). |
| **An upgrade didn't change my effect or item** | Wearable effects keep the levels they had when you turned them on. The number of uses on a usable item is set when you first use it. See [Buying and making gear](Buying-and-Making-Gear.md). |
| **The effects list isn't there** | Press **J**, or your own key, then check `ShowEffects`. It's hidden if you don't have any effects or you're dead, at the terminal or in a bench menu. |
| **The battery bar fills up by itself** | On most usable gear, this shows the wait between uses. Battery guns are different and need the ship's charger. See [Usable gear](Usable-Gear.md). |
| **A battery gun fires more or fewer shots than its bench says** | In 0.5.2, the game rounds the charge after each shot, which changes how many you get. This is fixed in 0.5.3. If you pick up a gun someone else has fired, its charge starts from the rounded number, so it can be off by up to half a percent. |
| **A Relay Beacon sent me somewhere odd** | It keeps its first spot, even if you change moons. Use a new one on each moon. See [Relay Beacon](Item-Relay-Beacon.md). |

### Stored items and saves
| Problem | What might be causing it, and what to try |
|---|---|
| **Items left at the Company didn't come back** | Wait a few seconds after the map loads, then look on and below shelves. If a mod was removed, its items can't come back. If the log says an item was skipped, it's been removed from the list. In 0.5.2, a crash can remove **everything** stored there. `KeepScrap` might also have been off when you were fired. Use a backup if you have one. See [What you keep and lose](What-You-Keep-and-Lose.md). |
| **Items turned into other items** | The game's item list might have changed, such as after adding, removing or updating mods, or changing `BuyStockVersion`. **Close the game without saving if you can.** Use your backup with the same mods, versions and settings as before. |
| **Scrap or a kit came back after it was used, or research is missing its item** | The game's save and the research file might be out of step after a crash or quit. Use a matching pair of backups to fix this. Copying just one can make it worse. |
| **A new save has old research** | The game's old save might have been deleted while this mod was removed, leaving its research file behind. Close the game and back up both files. Before you host that save, move its old research file somewhere else. **That save will then start with no research.** |
| **Furniture has gone from the ship** | The mod might have it saved as being at the Company. Go there and look for it, then use build mode to move it into the ship. Getting fired might cause this, but we haven't confirmed it. See [What you keep and lose](What-You-Keep-and-Lose.md). |

## Report a problem
1. **Close the game**, then copy `BepInEx/LogOutput.log` **before you open it again**, so you keep the right log. If the problem was online, the host's log can help too.
2. **Check the log for private details**, such as names, Steam IDs, lobby details, folder paths and computer names. Remove them before you post it. Don't post research files, because they can include Steam IDs or player names.
3. Find the mod's version. Near the start, the log says `Company R&D`, its version and `loaded`. Your mod manager also shows the version.
4. [Open an issue](https://github.com/9-7-8/company-rnd/issues/new), and include:
   - the version of the mod and the game
   - whether you were the host, and how many people were playing
   - what you did, step by step
   - what you expected, and what happened instead
   - whether it happens again, and whether it happens with only this mod and the mods it needs
   - your other mods, and any settings you've changed
   - the checked log, and a screenshot if it helps. Check that for private details too.

Extra details can help. You can turn on `TestLog` in the `Debug` section of [Settings](Settings.md), repeat the problem, then turn it off again. **These details can include where players are and what they're doing, so check the log carefully before you post it.**
