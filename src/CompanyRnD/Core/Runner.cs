using System.Collections.Generic;
using System.Linq;
using GameNetcodeStuff;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CompanyRnD
{
    /// <summary>Shows the stations at the Company and handles looking at them: E puts held scrap on an idle bench
    /// (then R on the placed scrap picks which project), E on a busy bench's scrap takes it back, E otherwise opens the bench menu.
    /// Also ticks research on the host.</summary>
    internal partial class Runner : MonoBehaviour
    {
        static bool atBase;
        static int menuRobot = -1;
        static string lastNotice = "";
        static float tickTimer;
        static bool loggedItems;
        static string prompt;
        static int lookRobot = -1; static bool lookScrap, lookReady;

        static PlayerControllerB Local => GameNetworkManager.Instance?.localPlayerController;
        static bool Pressed(Key k) => Keyboard.current != null && Keyboard.current[k].wasPressedThisFrame;
        /// <summary>A key named in the config (None, or a name that isn't a key: never pressed).</summary>
        static bool Pressed(string name) => System.Enum.TryParse<Key>(name, true, out var k) && k != Key.None && System.Enum.IsDefined(typeof(Key), k) && Pressed(k);
        static bool CanManage => Plugin.Config2.AnyoneCanUse.Value || Net.IsHost;

        static string[] tips, shownTips; // top-right control tips while they apply

        void Update()
        {
            if ((tickTimer -= Time.deltaTime) <= 0f) { tickTimer = 2f; Research.Tick(); ReservedSlots.Tick(); ShipUnlocks.Tick(); Bought.HostTick(); }
            ResearchHints.Tick(Local);
            TestLog.TickHeld(Local);
            // Headlamp on/off and effects list keys (not while typing in chat, at the terminal or in the bench menu)
            var me = Local;
            // nor while typing in another mod's text box or the pause menu, where a J would hide the list unnoticed
            if (me != null && !me.isTypingChat && !me.inTerminalMenu && !TerminalMenu.IsOpen && !Keys.TypingElsewhere(me))
            {
                if (Effects.LevelOf(me, "headlamp") > 0 && Pressed(Plugin.Config2.HeadlampKey.Value)) GearEffects.ToggleLamp(me);
                if (Plugin.Config2.ShowEffects.Value && Pressed(Plugin.Config2.EffectsKey.Value)) EffectsHud.Toggle();
            }
            VanillaUpgrades.Tick();
            Net.Tick();

            var sor = StartOfRound.Instance;
            // as soon as the Company moon is loaded (during the landing), not after touchdown
            bool want = sor != null && Research.AtCompany && !sor.inShipPhase && CompanyLoaded();
            if (want != atBase)
            {
                atBase = want;
                Plugin.Log.LogInfo($"At the Company: {want} (ship landed: {sor?.shipHasLanded}, t={Time.time:0.0})");
                if (want) Research.LogStatusAtCompany();
                if (!want) { CloseMenu(); Mover.Cancel(); Movables.Cancel(); Stations.Clear(); }
            }
            prompt = null; tips = null;
            var p = Local;
            PaintShop.Pump();
            CompanyShelves.Tick(atBase); // before Company storage puts items back onto them
            CompanyStorage.Tick(atBase);
            ConfirmReminder.Tick(atBase);
            if (atBase) Movables.Tick();
            if (atBase && p != null) Decide(p);
            TrapItems.Tick(atBase ? null : p);
            SafeTraps.Tick();
            ScrapShop.HostTick();
            ApplyTips(p);
        }

        void LateUpdate()
        {
            if (atBase) Stations.LateTick();
            GearEffects.Tick(); // gear works on every moon, not only at the Company
            CompanyDecor.Tick();
            EffectsHud.Tick(Local);
            RobotNames.Tick(Local, atBase);
        }

        /// <summary>The game's build-mode key (B by default), read through its own input action so rebinds work.</summary>
        static bool BuildPressed()
        {
            try
            {
                var a = IngamePlayerSettings.Instance?.playerInput?.actions?.FindAction("BuildMode");
                if (a != null) return a.WasPressedThisFrame();
            }
            catch { /* the input system isn't ready or the action is missing: use the default key below */ }
            return Pressed(Key.B);
        }

        /// <summary>Has the Company moon's map finished loading? Checks the scene itself (instant), not objects in it.</summary>
        static bool CompanyLoaded()
        {
            var scene = UnityEngine.SceneManagement.SceneManager.GetSceneByName(Research.CompanyScene);
            return scene.IsValid() && scene.isLoaded;
        }

        /// <summary>Works out the crosshair prompt ("Verb : [KEY]") and the control tips, and handles the keys.</summary>
        static void Decide(PlayerControllerB p)
        {
            string E = Keys.Label("Interact", "E");
            Stations.Sync();

            if (Mover.Robot >= 0)
            {
                // like moving furniture on the ship: B (or a click) places, R rotates
                bool place = (!Mover.JustStarted && BuildPressed()) || (Mouse.current?.leftButton.wasPressedThisFrame ?? false);
                Mover.Update(p, place, Pressed(Key.Tab) || Pressed(Key.Escape) || p.isPlayerDead, Pressed(Key.R));
                prompt = $"Place : {Keys.Label("BuildMode", "B")}";
                tips = new[] { "Rotate : [R]", "Cancel : [Tab]" };
                return;
            }

            if (Movables.Moving != null)
            {
                // another mod's thing: the same keys as moving a bench
                bool place = (!Movables.JustStarted && BuildPressed()) || (Mouse.current?.leftButton.wasPressedThisFrame ?? false);
                Movables.Update(p, place, Pressed(Key.Tab) || Pressed(Key.Escape) || p.isPlayerDead, Pressed(Key.R));
                prompt = $"Place : {Keys.Label("BuildMode", "B")}";
                tips = new[] { "Rotate : [R]", "Cancel : [Tab]" };
                return;
            }

            if (TerminalMenu.IsOpen)
            {
                if (p.isPlayerDead || menuRobot >= Stations.All.Count
                    || Vector3.Distance(p.transform.position, Stations.All[menuRobot].Root.transform.position) > 5f) CloseMenu();
                else TerminalMenu.Update();
                if (!TerminalMenu.IsOpen) menuRobot = -1;
                return;
            }

            FindLookTarget(p);
            if (lookRobot < 0 && !p.inTerminalMenu && !p.isTypingChat)
            {
                // looking at another mod's movable thing; its own hover prompt stays, the B tip goes top right
                var m = Movables.LookedAt(p);
                if (m != null && p.currentlyHeldObjectServer == null && CanManage)
                {
                    tips = new[] { m.Name, $"Move : {Keys.Label("BuildMode", "B")}" };
                    if (BuildPressed()) Movables.Begin(m);
                    return;
                }
            }
            if (Pressed(Key.R))
            {
                var h = p.currentlyHeldObjectServer;
                TestLog.Log("KEY", $"R lookRobot={lookRobot} lookScrap={lookScrap} lookReady={lookReady} held=\"{h?.itemProperties?.itemName}\" " +
                    $"researchable={(h != null && Researchable(h))} options={(h != null ? Options(h.itemProperties.itemName).Count : 0)} busy={(lookRobot >= 0 && Store.S.Robots[lookRobot].Busy)}");
            }
            if (lookRobot < 0 || p.inTerminalMenu || p.isTypingChat) return;
            var robot = Store.S.Robots[lookRobot];

            if (lookReady)
            {
                var gid = robot.Ready.Where(kv => kv.Value > 0 && Rules.On(kv.Key)).Select(kv => kv.Key).FirstOrDefault();
                var rg = Catalog.Get(gid);
                if (rg != null)
                {
                    prompt = $"Take {rg.Name} : {E}";
                    tips = new[] { $"{robot.Ready[gid]} on {robot.Name}'s bench", rg.Effect };
                    if (Pressed(Key.E)) Net.Send(new Request { Type = "take", Robot = lookRobot, GearId = gid, Player = Effects.PlayerKey(p) });
                }
                return;
            }

            if (robot.Current != null && robot.Current.Done)
            {
                // finished research waits here until someone confirms it; then the result and the celebration
                var dg = Catalog.Get(robot.Current.GearId);
                prompt = $"Confirm research : {E}";
                tips = new[] { $"{robot.Name} finished researching", dg != null ? $"{dg.Name} ({Research.TrackName(robot.Current.Track)})" : robot.Current.InputItem };
                if (Pressed(Key.E)) Net.Send(new Request { Type = "confirm", Robot = lookRobot });
                return;
            }

            if (lookScrap)
            {
                var pr = robot.Current;
                if (pr.CancelAllowed && CanManage)
                {
                    if (p.FirstEmptyItemSlot(null) < 0 || (p.currentlyHeldObjectServer != null && p.currentlyHeldObjectServer.itemProperties.twoHanded))
                        prompt = "[Hands full]";
                    else
                    {
                        // the project is chosen AFTER placing, with R, shown in the centre of the screen
                        var opts = Options(pr.InputItem);
                        int cur = Mathf.Max(0, opts.FindIndex(o => o.g.Id == pr.GearId && o.track == pr.Track));
                        var label = opts.Count > 0 ? opts[cur].label : $"{Catalog.Get(pr.GearId)?.Name} ({Research.TrackName(pr.Track)})";
                        var g0 = Catalog.Get(pr.GearId);
                        var detail = g0 != null ? Research.Explain(g0, pr.Track) : "";
                        prompt = opts.Count > 1
                            ? $"{label}\n{detail}\nNext project ({cur + 1}/{opts.Count}) : [R]     Take back : {E}"
                            : $"{label}\n{detail}\nTake back : {E}";
                        // (the owner: "there doesn't appear to be a way to swap between research projects"): the
                        // switch key is in the top-right tips too, not only in the crosshair prompt
                        tips = opts.Count > 1
                            ? new[] { label, $"Next project ({cur + 1}/{opts.Count}) : [R]", $"Take back : {E}", "Change it today; it locks when you leave" }
                            : new[] { label, detail, "Taking it back cancels research" };
                        if (opts.Count > 1 && Pressed(Key.R)) NextProject(lookRobot, opts, cur);
                        else if (Pressed(Key.E)) Net.Send(new Request { Type = "cancel", Robot = lookRobot });
                    }
                }
                else
                {
                    prompt = "Researching";
                    tips = new[] { $"{pr.InputItem} is locked in", "Done on the deadline day", "Projects change only the day they start" };
                }
                return;
            }

            // holding researchable scrap at an idle bench: E puts it down, R picks the project
            var held = p.currentlyHeldObjectServer;
            var options = !robot.Busy && CanManage && held?.itemProperties != null && Researchable(held)
                ? Options(held.itemProperties.itemName) : new List<(GearDef g, string track, string label)>();
            if (options.Count > 0)
            {
                var o = options[0];
                // say what it researches while you hold it ("use this to research plating")
                var names = ResearchHints.Projects(held.itemProperties.itemName);
                prompt = $"Research {ResearchHints.List(names)} with {held.itemProperties.itemName} : {E}";
                tips = options.Count > 1 ? new[] { "Place it, then pick the project with [R]" } : new[] { $"Project: {o.label}" };
                if (Pressed(Key.E))
                    Net.Send(new Request
                    {
                        Type = "start",
                        Robot = lookRobot,
                        GearId = o.g.Id,
                        Track = o.track,
                        Item = held.itemProperties.itemName,
                        Value = held.scrapValue,
                        Slot = p.currentItemSlot,
                        NetId = held.NetworkObjectId,
                        Palette = held.itemProperties.itemName == BrokenRobotItem.ItemName ? BrokenRobotItem.PaletteFor(held.NetworkObjectId) : null
                    });
                return;
            }

            prompt = $"Use bench : {E}";
            bool emptyHanded = held == null;
            // bought in a store, or money: say so, instead of nothing happening
            var refused = held?.itemProperties != null && !robot.Busy && KindResearchable(held) ? Bought.Refusal(held) : null;
            if (refused != null) prompt = $"{refused}\nUse bench : {E}";
            tips = refused != null ? new[] { $"{robot.Name}", refused, "Scrap found on moons, or from CRD SCRAP, can be" }
                : held?.itemProperties != null && Researchable(held) && !robot.Busy
                ? new[] { $"{robot.Name}", $"{held.itemProperties.itemName} can't be researched" }
                : emptyHanded && CanManage ? new[] { $"{robot.Name}", $"Move : {Keys.Label("BuildMode", "B")}" } : new[] { $"{robot.Name}" };
            // looking at the bench (not the scrap on it) while its project can still change: R switches it here too
            var cp = robot.Current;
            var swap = cp != null && !cp.Done && cp.CancelAllowed && CanManage ? Options(cp.InputItem) : null;
            if (swap != null && swap.Count > 1)
            {
                int at = Mathf.Max(0, swap.FindIndex(o => o.g.Id == cp.GearId && o.track == cp.Track));
                tips = tips.Concat(new[] { swap[at].label, $"Next project ({at + 1}/{swap.Count}) : [R]" }).ToArray();
                if (Pressed(Key.R)) { NextProject(lookRobot, swap, at); return; }
            }
            if (Pressed(Key.E)) OpenMenu(p, lookRobot);
            else if (emptyHanded && CanManage && BuildPressed()) Mover.Begin(lookRobot);
        }

        /// <summary>R at a bench whose project can still change: on to the next project this scrap can research.</summary>
        static void NextProject(int robot, List<(GearDef g, string track, string label)> opts, int cur)
        {
            var nx = opts[(cur + 1) % opts.Count];
            Net.Send(new Request { Type = "retarget", Robot = robot, GearId = nx.g.Id, Track = nx.track });
            TestLog.Log("RESEARCH", $"cycle item=\"{Store.S.Robots[robot].Current?.InputItem}\" to={nx.g.Id}/{nx.track} option={(cur + 1) % opts.Count + 1}/{opts.Count}");
        }

        /// <summary>Shows our lines in the game's top-right control tips while they apply, then gives the
        /// tips back to whatever the player is holding.</summary>
        static GrabbableObject tipsHeld;
        static void ApplyTips(PlayerControllerB p)
        {
            var hud = HUDManager.Instance;
            if (hud == null) return;
            // what you hold sets its own tips when you switch to it, covering ours: show ours again whenever that changes
            var holding = p?.currentlyHeldObjectServer;
            bool same = holding == tipsHeld && (tips == null ? shownTips == null : shownTips != null && tips.SequenceEqual(shownTips));
            tipsHeld = holding;
            if (same) return;
            if (tips != null) hud.ChangeControlTipMultiple(tips, false, null);
            else if (p?.currentlyHeldObjectServer != null) p.currentlyHeldObjectServer.SetControlTipsForItem();
            else hud.ClearControlTips();
            shownTips = tips;
        }

        public static void LogItemNamesOnce()
        {
            if (loggedItems || StartOfRound.Instance?.allItemsList == null) return;
            loggedItems = true;
            var names = StartOfRound.Instance.allItemsList.itemsList.Where(i => i != null && i.isScrap).Select(i => i.itemName);
            Plugin.Log.LogInfo("Scrap items in this game: " + string.Join(" | ", names));
        }

        /// <summary>What the crosshair hover tip should say this frame (shown by HoverTipPatch, in the game's own style).</summary>
        public static string HoverTip => TerminalMenu.IsOpen ? null : atBase ? prompt : TrapItems.Prompt;
    }
}
