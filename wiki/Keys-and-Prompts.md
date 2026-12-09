# Keys and prompts

> **Spoilers:** this page explains how everything works.

## Every key
"The game's controls" means the key you've chosen in the game for that action. "Config" means the mod's settings file. See [Settings](Settings.md).

| Where | Key | What it does | How to change it |
|---|---|---|---|
| Bench | **E** | Places scrap, takes it back, opens the menu or takes finished gear | You can't. The prompt shows your interact key, but it's always **E**. |
| Scrap on a bench | **R** | Switches to the next project, until the ship leaves that day | You can't |
| Bench, with empty hands | **B** by default | Moves the station | The game's build mode control |
| Moving a station | **R** | Turns it 45 degrees | You can't |
| Moving a station | **B** by default, or left click | Places it | You can change the build mode key in the game's controls, but not left click |
| Moving a station | **Tab** or **Esc** | Cancels | You can't |
| Bench menu | **Up** and **Down**, or the mouse | Chooses a line | You can't |
| Bench menu | Mouse wheel | Scrolls the list | You can't |
| Bench menu | **E**, **Enter**, the number pad's **Enter** or left click | Picks the line you've chosen | You can't. The prompt for **E** shows your interact key instead. |
| Bench menu | **Tab**, **Esc**, **W**, **A**, **S** or **D** | Closes the menu | You can't. Your game's menu key also closes it. |
| Typing a robot's name | **Enter**, or the number pad's **Enter** | Saves it | You can't |
| Typing a robot's name | **Tab** or **Esc** | Cancels typing | You can't |
| Typing a robot's name | **Backspace** | Deletes a letter | You can't |
| Turret or landmine that's off | Hold **Interact** (**E** by default) | Packs it up. This doesn't work at the Company. | The game's interact control |
| Gear and weapons | Left click by default | Uses the item you're holding | This goes through the game's own item control. The mod's tips always say `[LMB]`. |
| Headlamp | **H** by default | Turns your Headlamp on or off, if you have one | `HeadlampKey` in the config |
| Effects list | **J** by default | Hides or shows the list, if `ShowEffects` is on | `EffectsKey` in the config |
| Ship furniture at the Company | **B** by default | Starts the game's build mode, including outside | The game's build mode control. The game's other furniture keys stay the same. |
| Ship's terminal | Type a command, then submit it in the usual way | Opens this mod's store and information pages. See [Terminal commands](Terminal-Commands.md). | You can't change the commands, but `CRD` and `RND` both work |

### Good to know
- H and J don't work while you're typing in chat, using the terminal or in a bench menu. **E**, **R** and **B** don't work at benches while you're in chat or at the terminal. When you're already moving a station, its keys aren't checked in the same way, so finish or cancel the move before you type.
- The bench menu also closes if you die, or go more than 5 m from its station. It stops jumping and crouching while it's open.
- For `HeadlampKey` and `EffectsKey`, use a key name such as `H`, `J`, `F2` or `None`. If it isn't a real key name, nothing happens when you press it.
- The mod checks some keys directly. If another mod uses the same key, **both mods can react to it**. Change H or J here, or change the other mod's key. You can't change the fixed keys in this mod.
- `EffectsKey` hides the list until you press it again or restart the game. `ShowEffects` turns it off until you change the setting.

## Bench and station prompts
*(E)* shows your interact key, but you have to press **E**.

| Prompt | What it means, and what to do |
|---|---|
| `Research (projects) with (item) : (E)` | This robot is idle, and you can research the item you're holding; the prompt names what it can be used for. Press **E** to put it down. If it has several projects, use **R** to choose one afterwards. |
| `Use bench : (E)` | Press **E** to open the bench menu. If you hoped to research an item, check it can be used, that the robot is idle and that you're allowed to use it. |
| `Confirm research : (E)` | This robot finished its research. Press **E** to see the result. It's applied now, for the whole crew. |
| `Take (gear) : (E)` | Finished gear is ready. Press **E** to take one. |
| `Take back : (E)` | You can still get this scrap back. Press **E**. Under that is the project and what it changes. |
| `Next project (1/3) : [R]` | There's more than one project. Press **R** to switch. The numbers show which one you're on and how many there are. |
| `[Hands full]` | You need an empty slot, and can't be holding a two-handed item. Then you can take the scrap back or change its project. |
| `Researching` | The ship has left since this started, or you can't manage research. The project is locked in, or only the host can change it. |
| `Place : (B)` | You're moving a station. Press the build mode key or left-click to put it there. |

The lines at the top right can tell you:
- the robot's name, or which project you've chosen
- how many pieces of finished gear are on its bench, and what that gear does
- that you should put an item down, then use **R** to choose its project
- that an item can't be researched at the moment. [Problems and fixes](Problems-and-Fixes.md) explains why this can happen.
- that taking an item back cancels its research
- that an item is locked in until the deadline day. For you, this can also mean only the host can change it.
- which keys move, turn or cancel moving a station

## Bench menu
| Line | What it means |
|---|---|
| `Status: idle` | The robot can start a new job. The line below tells you how to research something. |
| `Status: researching` | This shows its project, then the sample it's using. It also says if you can take the item back today, or if it's locked in. |
| `Status: making` | This shows the gear, how many are in each batch, and that it'll make another batch. You can stop it if you're allowed to. |
| `Rename robot` and `Random name` | Type a new name, or let the mod choose one |
| `Move station` | Closes the menu and starts moving the station |
| `Gear this robot can make for free` | Lists unlocked gear and what it does now. To buy it, use `CRD STORE`. Passive upgrades aren't listed here, because they aren't made. |
| `Permanent upgrades (the whole crew, for the rest of the game)` | The passive upgrades the crew has researched, and what each one does now |
| `Finished! Close this, look at the bench and press [E] to confirm it.` | The robot's research is finished and waiting. Close the menu, look at the bench and press **E**. |
| `Have (robot) make it` | Starts making that gear. You'll only see this if the robot is idle and you're allowed to start jobs. |
| `Nothing unlocked yet.` | Research and unlock some gear first |
| `All projects (spoilers on)` | Your `Spoilers` setting is on, so all recipes are shown |
| `^` or `v`, a number and `MORE` | There are more lines above or below. Scroll to see them. |
| `New name:` | Type the new name, then use the keys at the bottom to save or cancel |

## Prompts for traps and gear
| Prompt | What it means, and what to do |
|---|---|
| `Pack up (trap) : (Interact) (hold)` | Hold your interact key for 1.5 seconds |
| `Packing up...` | Keep holding the key and looking at the trap. The percentage shows how far you've got. |
| `Set down (trap) : (Interact) (hold)` | You're holding a Disarmed turret or landmine on a moon. Hold the key to set it down at your feet, facing where you look. It switches on after `SetDownDelay` seconds (default 10). |
| `Setting down...` | Keep holding the key. The percentage shows how far you've got. |
| `Not in the ship` | You can't set a trap down inside the ship or the elevator |
| `Set it down on a moon` | You can't set a trap down in the ship, in orbit or at the Company |
| `Switch it off first` | Use a [Trap Jammer](Item-Trap-Jammer.md), or the trap's code on the ship's terminal |
| `Portable Mines can't be packed up` | This isn't one of the moon's own landmines, so leave it there |
| `Fire : [LMB]`, `Use : [LMB]` or `Use kit : [LMB]` (a kit from an older save) | Use the item you're holding. Your game's item control does this, even if it isn't left click. |
| `Uses left` | Shows how many uses this item has left. You can turn this off with `ShowUsesLeft`. It might be wrong for someone who joins late, until the item is used. |
| `Company R&D gear` | This appears when you scan the mod's gear |
| `Value:` | When you scan the mod's scrap, this shows its value |

On the [Wayfinder](Item-Wayfinder.md), `MAIN` is the main entrance and `EXIT` is a fire exit. At level 3, it shows the distance in metres. On the effects list, the time is in seconds, moons or quotas, or it says *permanent*. *(off)* means the Headlamp is turned off, and *cover* means you're in a Spore Bomb cloud.

[Messages and tips](Messages-and-Tips.md) explains the mod's other messages.
