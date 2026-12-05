# Company R&D style book

How Lethal Company's interface looks and behaves, and how to make new Company R&D interface pieces that fit in.

> **Checked in game by the user on 2026-11-27:** the bench menu, crosshair prompts and control tips built to this guide look right next to vanilla. Values marked ≈ are still approximations, not read from the game's files; when you confirm a real value, replace the ≈ here.

## The look in one line
A retro industrial terminal: near-black panels, one glowing orange tint, a monospaced terminal font in capitals, square edges, and keyboard-first controls.

## Colours
| Token | Value | Used for |
|---|---|---|
| `orange` | ≈ `#FF6A00` (≈ #FF5A00–#FF7A00) | All HUD and menu text, borders, rules, selected-row fill |
| `black-panel` | `#000000`, drawn opaque | Menu backgrounds, drawn over the 3D view. Was "85–90% opacity": in the game, Unity UI black at 88% shows almost see-through, and a filled orange border panel under it turns the box brown (screenshots 2026-12-05). Draw the border as four 2 px edges |
| `terminal-green` | ≈ `#1EFF00` | The ship terminal only. Don't use it for our menus |
| `alert-red` | ≈ `#FF0000` | Warnings, denials, danger |
| `disabled` | `orange` at 40% opacity | Options you can't choose right now |
| `selected-fill` | `orange`, solid | The selected row's background; its text turns black |

- In code, the tint lives in one place: `TerminalMenu.Orange`. Don't hard-code it anywhere else.
- **Prefer reading the tint from the game** over hard-coding it, so terminal and HUD recolour mods carry through. (Not done yet.)

## Type
- **Font:** the game's terminal font, copied at runtime from the ship terminal (`Terminal.screenText.textComponent.font`). Never ship a font of our own.
- **Case:**
  - Menu titles and menu rows: **ALL CAPS**.
  - Crosshair prompts and control tips: **sentence case**, like the game's own (`Grab : [E]`).
- **Sizes**, on a 1920×1080 reference canvas:

| Text | Size |
|---|---|
| Title | 32 |
| Rows | 26 |
| Footer hints | 22 |

- No italics, no drop shadows, no gradients.

**Exceptions (the user's answers, 2026-12-05):**
- **Tool screens keep smaller text.** Ship Painter's painter and Suit Tailor's designer pack too many controls for 26 px rows, so they keep their smaller sizes (about 13 to 16 for rows and 26 for the title). Everything else in this book still applies to them: the terminal font in capitals, the orange, square corners, 2 px lines, and the selected-row fill.
- **Crew Expendable's letters keep their paper look.** A letter is an object in the world, so it's shown as a paper-coloured sheet with dark text, not as a terminal panel.

## Shapes
- **Square corners** everywhere, with no rounding.
- **Borders:** 2 px solid `orange`.
- **Rules:** 2 px `orange` lines, under the title and above the footer.
- **Fills:** none, apart from the black panel and the selected row.

## Prompts: how controls are shown
Every key prompt uses the format **`Action : [KEY]`**, with a space either side of the colon and the key in square brackets.

**Crosshair prompt** (centre of the screen):
- One short line while you look at something you can use: `Research : [E]`, `Take back : [E]`, `Use bench : [E]`.
- It's shown through the game's own hover tip (`PlayerControllerB.cursorTip`, with the hand icon), so the font, position and icon match vanilla.
- When there's nothing you can do, show a state instead of an action: `[Hands full]`, `Researching`.

**Control tips** (top right):
- Detail and secondary keys go here, never on the crosshair: `Project: Unlock Plating`, `Next project (1/2) : [R]`, `Cancel : [Tab]`.
- Set them with `HUDManager.ChangeControlTipMultiple` **only while they apply**.
- Afterwards, give the tips back to the held item (`SetControlTipsForItem`) or clear them.

**Key labels:**
- Take them from the player's actual bindings (`Keys.Label("Interact", "E")`), so rebinds show correctly.
- Write keys the way the game does: `[E]`, `[R]`, `[Tab]`, `[LMB]`, `[RMB]`.

## Menus
Lethal Company is **menu-minimal**. Before adding a menu, check whether the action can be a single key press at the thing itself. Research starts by pressing E with scrap at a bench, not from a menu. Menus are for things that can't work that way, like renaming, moving a station or buying.

**Layout:**
```
┌──────────────────────────────────────────────┐   2 px orange border
│ COMPANY R&D  //  EMS-806                     │   title, caps, 32
│ ──────────────────────────────────────────── │   2 px rule
│ STATUS: IDLE                                 │   plain line
│                                              │
│ ███ > RENAME ROBOT ████████████████████████  │   selected: orange fill, black text, '>'
│     RANDOM NAME                              │
│     MOVE STATION                             │
│     BUY PLATING  $60  (dimmed if you can't)  │   disabled: 40% opacity
│ ──────────────────────────────────────────── │
│ SELECT : [UP/DOWN] CHOOSE : [E] CLOSE : [ESC]│   footer hints, 22
└──────────────────────────────────────────────┘
```
- About half the screen wide (≈ 1000 × 700 on the 1920×1080 canvas), centred.
- Rows are a left-aligned single column with even spacing. Plain information lines are mixed in with choosable rows.
- Keep it short; if it needs scrolling, it's too much.

**Controls (every menu):**
| Key | Does |
|---|---|
| ↑/↓ | Move the selection (skips plain lines) |
| E or Enter | Choose (ignored on the frame the menu opened, so the opening E doesn't also choose) |
| Esc, Tab, or W/A/S/D | Close (moving closes it, so you can just walk away) |
| Mouse | Hovering selects, clicking chooses |

**While a menu is open:**
- Lock the player in place: `disableLookInput`, `disableMoveInput` and `disableInteract`.
- Free the cursor.
- Undo all of it on close.
- Also close the menu if the player dies or walks more than 5 m away.

**Text entry** (for example renaming): show the text inline as `NEW NAME: EMS-806_`, with `SAVE : [ENTER]  CANCEL : [ESC]` in the footer.

**Destructive actions:** use a confirm step, the way the terminal does with `CONFIRM` / `DENY`.

## Notifications
Use the game's tip pop-up (`HUDManager.DisplayTip`) with the header `Company R&D`. Keep it to one sentence: `EMS-806 finished! Plating is unlocked.`

## World objects
- The robots and benches use the game's own `HDRP/Lit` shader. The materials in our bundle are pointed at the game's copy when it loads, which stops them showing up pink.
- Low-poly, worn and industrial, to match the game's props. See `MODELS.md` for size and licence rules.

## Building a new interface piece: checklist
1. Could it be a single key press at the object instead of a menu? If so, use a crosshair prompt and control tips.
2. Prompts use the `Action : [KEY]` format, with key labels from the bindings.
3. Menus are built with `TerminalMenu.Open(player, "TITLE", () => rows)`. Don't draw your own panels.
4. Use `orange` from one place, the terminal font, square corners and 2 px lines.
5. Disabled options stay visible at 40% rather than disappearing.
6. Release the cursor and the player's input on close; close the menu on death or distance.
7. Test with terminal and HUD recolour mods installed.

## Code map
| What | Where |
|---|---|
| Menu panel, rows, keys, styling | `src/CompanyRnD/Ui/TerminalMenu.cs` |
| Key labels from bindings | `Keys` in `Ui/Keys.cs` |
| Crosshair prompt and control tips | `Runner.Decide` / `Runner.ApplyTips`, shown via `HoverTipPatch` in `Ui/HoverTipPatch.cs` |
| Pop-up notices | `Runner.OnReply` |
