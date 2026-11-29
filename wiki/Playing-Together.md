# Playing together

> **Spoilers:** this page explains how everything works.

Everyone needs the mod, and everyone needs the same version. **Multiplayer hasn't been fully tested.** This page was written from the code, so please report anything that works differently.

## Who can do what
| What you want to do | Who can do it by default | With `AnyoneCanUse` off |
|---|---|---|
| Start, switch or cancel research | Anyone at the Company. You can only switch or cancel it until the ship leaves that day. | Only the host |
| Start or stop making gear | Anyone at the Company | Only the host |
| Rename a robot, or give it a random name | Anyone at the Company | Only the host |
| Move a station | Anyone at the Company | Only the host |
| Open a bench menu | Anyone at the Company | Anyone, but only with the choices they're allowed to use |
| Take finished gear | Anyone at the Company | Anyone |
| Buy with `CRD STORE` | Anyone at the terminal | Anyone |
| Use kits, usable gear and weapons | Whoever is holding them | Whoever is holding them |
| Pack up a trap | Any living player who's close enough, except at the Company | The same |
| Use a Specimen Jar | Whoever is holding it | The same |
| Read the `RND` pages | Anyone at the terminal. What they see depends on their own `Spoilers` setting. | The same |
| Choose a robot's colour | Nobody can do this in the normal bench menu. Colours come from Broken robots. | The same |
| Place ship furniture at the Company | Anyone the game allows to use build mode | The same |

Use the same `AnyoneCanUse` value for everyone. **The host's value decides what's allowed, but each player's own value decides which controls they see.** If they're different, you might see a control that does nothing, or not see one you can use.

## If two players do something at once
The host's game handles each request in the order it arrives.

| What happens at once | Result |
|---|---|
| Two players put scrap on the same bench | Only the first one starts research. The second player keeps their item. |
| Two players switch a project, rename a robot or move a station | Each change is used, so the last one wins |
| Two players take a project's scrap back | Only the first player gets it. Either of them can take it, even if someone else put it down. The mod then tries to put it in that player's hands. |
| Two players take gear from a bench | Each player gets one, until there are none left |
| Two players buy something | Each order is checked again. If there aren't enough credits left, the second order isn't bought. |
| Two players pack up the same trap | Only the first player gets the item |
| Two players use Specimen Jars on the same creature | Only one specimen or sample appears. **Both players can lose a use**, because each game takes the use before the host decides. |
| Two players use kits for the same Global gear | Each kit is checked when the host gets the request. If it won't help any more, that player keeps it. |
| A host and another player start the same unlock on different benches | Both can start, so one piece is wasted |

## What's shared
- **Shared:** research, levels, robots, projects, finished gear, orders, stored items, furniture spots, the collection and discovered scrap. Vanilla upgrades also work for the whole crew.
- **Personal by default:** wearable gear effects. The host can make each kind `Global`.
- **For whoever is holding them:** usable gear, weapons and unused kits. Usable gear and battery guns use the crew's research levels.
- **Only on your own screen:** the effects list, `Interface` settings, LIDAR dots and Fog Vision. If Fog Vision is `Global`, each player gets it on their own screen. Relay Beacon spots are only kept in the game of the player who marked them.

**Who pays:** the order comes out of the crew's credits, even for a personal effect. The amount doesn't depend on who buys it. If wearable gear is `Global`, its price is multiplied by the number of players by default. They're counted when the ship lands or goes into orbit.

**Who gets the effect:** the player who uses a kit, or takes robot-made wearable gear. `Individual` effects only work for that player. `Global` effects work for everyone while they last, even if that player leaves. If the crew has more than one, the strongest counts. If a host changes an effect back to `Individual`, only the players who turned it on keep it.

## What the host controls
The host's game decides how research works, and its research file is the one that's saved.
- All per-item settings, `CostCurveBase`, `PriceMultiplier` and `GlobalPriceMultiplier` are sent to everyone.
- The host's `Getting fired` settings count, and the host's `AnyoneCanUse` decides what's allowed.
- **Extra tags aren't sent.** Each game uses its own to show which projects you can choose, then the host's game checks your choice. If a player's tags are different, the host can refuse a project that player can see.
- **Colours and `BuyStockVersion` aren't sent either.** Use the same colour files for everyone. Use the same `BuyStockVersion` value, because it changes which networked items are in the game.

See [Settings](Settings.md) for more.

## Joining, leaving and coming back
### When you join
Your game asks the host for its settings and research. Until they arrive, your game uses the default settings and a new set of research data. If it hasn't updated after a moment, try rejoining.

The host sends saved information such as robots, levels, effects and furniture spots. It **doesn't** send things that are already happening, such as:
- clouds, puddles, decoys, Stasis Mines, flares and other timed effects. You might not see one that's already there. Some of these, such as hiding from enemies, are worked out in each player's game, so they might not work the same way for everyone.
- whether each Headlamp is on. A Headlamp that was turned off can look on to you. The next time that player presses their key, it should match.
- how many uses a carried item has left, in some cases. The number can look wrong until the item is used, then the host sends the right one.

We haven't confirmed how all these look for someone who joins late. The game's own rules decide when players can join.

### If you leave
Your wearable effects stay in the host's research file. They still count down while you're away. If you come back and you're recognised as the same player, you get any time that's left. If the host made an effect `Global`, it still works for the rest of the crew while you're gone. The game's own rules decide what happens to items you were carrying.

### How the mod recognises you
| What the game gives the mod | How you're recognised |
|---|---|
| A Steam ID (any number except 0) | By your Steam ID. Changing your Steam name or player slot doesn't matter. |
| No Steam ID (0) | By your player name in the game. LAN games could work this way, but we haven't confirmed it. |

**Without a Steam ID:**
- If your name changes, the mod treats you as a new player. Your old `Individual` effects are still saved under your old name, but you can't use them.
- If two players have the same name, they share effects, and can replace each other's effects.
- If the game gives out names by player slot, joining in a different slot could change your name. We haven't confirmed whether it does this.
- If you change between Steam and LAN, you can be recognised in a different way. Your effects won't follow you.

When you use a kit or take finished gear, your own game tells the host how it recognises you. If your game and the host's game don't agree, the effect can be saved under the wrong name. We haven't confirmed whether the game gives everyone the same information every time. If the host can't recognise you when you take a robot-made usable item or weapon, it appears in the ship instead of at your feet.

**The Headlamp is different.** Whether it's on or off depends on your player slot, and isn't saved. If someone turns theirs off and leaves, another player can then use the same slot. Their Headlamp can look on to them but off to everyone else. They can press **H** twice to fix it.

## Changing the host
**Each host has their own research.** Other players get a copy while they play, but it isn't saved as their research file. If someone else hosts, they use their own saves. To carry on with the same research, copy both of these files from the old host:

| File | Where it is |
|---|---|
| The game's save, such as `LCSaveFile1` | In the folder where the game keeps its saves |
| The research file, such as `LCSaveFile1.json` | In the `CompanyRnD` folder inside that folder |

The research file has **the exact name of the game's save file, with `.json` added**. `LCSaveFile1` is the default name in the mod's code. Other mods could use different names for save slots.

1. Close the game on both computers.
2. On both computers, make a copy of everything in the save folder, including the `CompanyRnD` folder.
3. Choose a save slot on the new host's computer. Don't use one they want to keep, unless you've already backed it up.
4. Copy over the game's save **and** its research file. If the slot is different, rename both files to match it. For example, use `LCSaveFile2` and `LCSaveFile2.json`.
5. Use the same mods and versions as before, and the same load order where possible. The game saves items by their place in its item list. If that changes, modded items can turn into different items.
6. Copy the settings the crew wants to use. The research file doesn't include them. Copy your colour and tag files too.
7. Host that save, then check the research and items **before you play**. If something's wrong, close the game and use your backup.

**Don't copy only the research file.** If the game's matching save is missing, the mod deletes the research file when someone hosts that slot. It can also delete it when someone deletes *any* save in the game's menu. The mod doesn't check that a save and a research file belong together, only that their names match. If you copy one without the other, you could get the wrong research or lose it.

Players with a Steam ID keep their effects when the host changes. Each player's Steam ID is in the research file, so **don't post that file in public**. Without Steam IDs, it uses player names instead, so keep those the same.

## If versions or mods don't match
- **Different versions:** the mod doesn't compare versions or show a warning for this. Items, messages and rules can be different, so they might not work properly. Everyone should use the same version.
- **Someone doesn't have the mod:** it doesn't have its own message or way of dealing with this. The mod adds networked items, so the game may stop that player from joining, or items may not work. We haven't confirmed what happens.
- **The same version, but different files:** if the model file is missing, the Broken robot item isn't added. That could stop players' games from matching. Reinstall the whole mod for everyone.
- **Different settings:** see *What the host controls*, above.

See [Problems and fixes](Problems-and-Fixes.md) if something isn't working.
