# Handing items in and confirming research: automated two-client LAN check, 2026-12-04

**This is an automated check, not human play.** Two copies of Lethal Company ran on one PC over LAN (127.0.0.1), driven by
the Modpack Builder smoke-test plugin, with Company R&D's Debug-only `--rnd-mp` check on both sides
(`src/CompanyRnD/Testing/SelfTestMp.cs`). Profile: Company R&D (Debug build of commit 841877e) and LethalLib with its
dependencies; Blame Finder rode along. Arguments: `--mb-moon=CompanyBuilding --mb-lan-nodie --rnd-mp`.

## What it does
1. Both land at the Company. The client stands at robot 0's bench; the host spawns a Big bolt at its feet.
2. The client picks it up with the game's own grab and hands it in with the same request as the E key.
3. Both sides check the bolt has left the client's hand and slots (each side's own copy) and is deleted; the client switches
   away and back to that slot and checks nothing is in hand or visible.
4. The host finishes the research: both sides check it waits at the robot (robot stands and waves; result not applied yet).
5. The client confirms it with the same request as the E key: both sides check the result is applied and the robot celebrates.

## Results
| Run | Host | Client | Notes |
|---|---|---|---|
| 1 (`../2026-12-04-lan-mp-run1`) | 11 of 12 | 10 of 10 | The host only started watching for the celebration after it had happened (test timing); fixed in the test |
| 2 (this folder) | 12 of 12 | 10 of 10 | All passed. 0 differences between the two sides' world facts. The client's one exception is the game's own `IngamePlayerSettings.waitToLoadSettings` at start-up (no mod code) |

Not checked by this: how the waving and celebrating look, the prompt text on screen, or two real players.
