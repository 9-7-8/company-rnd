using System.Collections.Generic;
using System.Linq;
using GameNetcodeStuff;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CompanyRnD
{
    /// <summary>Shows the stations at the Company and handles looking at them: E puts held scrap on an idle bench
    /// (R picks which project), E on a busy bench's scrap takes it back, E otherwise opens the bench menu.
    /// Also ticks research on the host.</summary>
    internal class Runner : MonoBehaviour
    {
        static bool atBase;
        static int menuRobot = -1;
        static string lastNotice = "";
        static float tickTimer;
        static bool loggedItems;
        static string prompt;
        static int lookRobot = -1; static bool lookScrap, lookReady;
        static int optionIndex; static string optionItem; // which project R has picked for the held item

        static PlayerControllerB Local => GameNetworkManager.Instance?.localPlayerController;
        static bool Pressed(Key k) => Keyboard.current != null && Keyboard.current[k].wasPressedThisFrame;
        static bool CanManage => Plugin.Config2.AnyoneCanUse.Value || Net.IsHost;

        static string[] tips, shownTips; // top-right control tips while they apply

        void Update()
        {
            if ((tickTimer -= Time.deltaTime) <= 0f) { tickTimer = 2f; Research.Tick(); }
            ResearchHints.Tick(Local);
            TestLog.TickHeld(Local);
            // Headlamp on/off key (not while typing in chat, at the terminal or in the bench menu)
            var me = Local;
            if (me != null && !me.isTypingChat && !me.inTerminalMenu && !TerminalMenu.IsOpen && Effects.LevelOf(me, "headlamp") > 0
                && System.Enum.TryParse<Key>(Plugin.Config2.HeadlampKey.Value, true, out var lampKey) && Keyboard.current != null && Keyboard.current[lampKey].wasPressedThisFrame)
                GearEffects.ToggleLamp(me);
            VanillaUpgrades.Tick();

            var sor = StartOfRound.Instance;
            // as soon as the Company moon is loaded (during the landing), not after touchdown
            bool want = sor != null && Research.AtCompany && !sor.inShipPhase && CompanyLoaded();
            if (want != atBase)
            {
                atBase = want;
                Plugin.Log.LogInfo($"At the Company: {want} (ship landed: {sor?.shipHasLanded}, t={Time.time:0.0})");
                if (!want) { CloseMenu(); Mover.Cancel(); Stations.Clear(); }
            }
            prompt = null; tips = null;
            var p = Local;
            PaintShop.Pump();
            CompanyStorage.Tick(atBase);
            if (atBase && p != null) Decide(p);
            ApplyTips(p);
        }

        void LateUpdate()
        {
            if (atBase) Stations.LateTick();
            GearEffects.Tick(); // gear works on every moon, not only at the Company
            CompanyDecor.Tick();
        }

        /// <summary>The game's build-mode key (B by default), read through its own input action so rebinds work.</summary>
        static bool BuildPressed()
        {
            try
            {
                var a = IngamePlayerSettings.Instance?.playerInput?.actions?.FindAction("BuildMode");
                if (a != null) return a.WasPressedThisFrame();
            }
            catch { }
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

            if (TerminalMenu.IsOpen)
            {
                if (p.isPlayerDead || menuRobot >= Stations.All.Count
                    || Vector3.Distance(p.transform.position, Stations.All[menuRobot].Root.transform.position) > 5f) CloseMenu();
                else TerminalMenu.Update();
                if (!TerminalMenu.IsOpen) menuRobot = -1;
                return;
            }

            FindLookTarget(p);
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
                var gid = robot.Ready.Where(kv => kv.Value > 0).Select(kv => kv.Key).FirstOrDefault();
                var rg = Catalog.Get(gid);
                if (rg != null)
                {
                    prompt = $"Take {rg.Name} : {E}";
                    tips = new[] { $"{robot.Ready[gid]} on {robot.Name}'s bench", rg.Effect };
                    if (Pressed(Key.E)) Net.Send(new Request { Type = "take", Robot = lookRobot, GearId = gid, Player = Effects.PlayerKey(p) });
                }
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
                        prompt = $"Take back : {E}";
                        tips = new[] { "Taking it back cancels research" };
                        if (Pressed(Key.E)) Net.Send(new Request { Type = "cancel", Robot = lookRobot });
                    }
                }
                else
                {
                    prompt = "Researching";
                    tips = new[] { $"{pr.InputItem} is locked in", "Done on the deadline day" };
                }
                return;
            }

            // holding researchable scrap at an idle bench: E puts it down, R picks the project
            var held = p.currentlyHeldObjectServer;
            var options = !robot.Busy && CanManage && held?.itemProperties != null && Researchable(held)
                ? Options(held.itemProperties.itemName) : new List<(GearDef g, string track, string label)>();
            if (options.Count > 0)
            {
                if (optionItem != held.itemProperties.itemName) { optionItem = held.itemProperties.itemName; optionIndex = 0; }
                if (Pressed(Key.R)) { optionIndex = (optionIndex + 1) % options.Count; TestLog.Log("RESEARCH", $"cycle item=\"{held.itemProperties.itemName}\" option={optionIndex + 1}/{options.Count} label=\"{options[optionIndex].label}\""); }
                optionIndex %= options.Count;
                var o = options[optionIndex];
                // the project is named in the centre prompt too, so the choice shows even if the top-right tips are covered
                prompt = options.Count > 1 ? $"{o.label}  [R: next {optionIndex + 1}/{options.Count}]\nResearch : {E}" : $"{o.label}\nResearch : {E}";
                tips = options.Count > 1
                    ? new[] { $"Project: {o.label}", $"Next project ({optionIndex + 1}/{options.Count}) : [R]" }
                    : new[] { $"Project: {o.label}" };
                if (Pressed(Key.E))
                    Net.Send(new Request { Type = "start", Robot = lookRobot, GearId = o.g.Id, Track = o.track,
                        Item = held.itemProperties.itemName, Value = held.scrapValue, Slot = p.currentItemSlot,
                        Palette = held.itemProperties.itemName == BrokenRobotItem.ItemName ? BrokenRobotItem.PaletteFor(held.NetworkObjectId) : null });
                return;
            }

            prompt = $"Use bench : {E}";
            bool emptyHanded = held == null;
            tips = held?.itemProperties != null && Researchable(held) && !robot.Busy
                ? new[] { $"{robot.Name}", $"{held.itemProperties.itemName} can't be researched" }
                : emptyHanded && CanManage ? new[] { $"{robot.Name}", $"Move : {Keys.Label("BuildMode", "B")}" } : new[] { $"{robot.Name}" };
            if (Pressed(Key.E)) OpenMenu(p, lookRobot);
            else if (emptyHanded && CanManage && BuildPressed()) Mover.Begin(lookRobot);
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

        /// <summary>Scrap, or any item a recipe asks for (vanilla gear for its upgrades, stun grenades, specimens). Not our own gear.</summary>
        static bool Researchable(GrabbableObject held) =>
            held != null && !(held is GearItem) && (held.itemProperties.isScrap || Catalog.GearFedBy(held.itemProperties.itemName).Any());

        /// <summary>Every project this item could start, in a sensible order: unlocks first.</summary>
        static List<(GearDef g, string track, string label)> Options(string itemName)
        {
            var list = new List<(GearDef, string, string)>();
            foreach (var g in Catalog.GearFedBy(itemName))
            {
                if (g.Id == "robot") { list.Add((g, "repair", "Repair into a new robot")); continue; }
                var pr = Store.S.Progress(g.Id);
                if (g.Vanilla != null)
                {
                    // vanilla gear: straight to its upgrade tracks
                    if (Catalog.Has(g, "effect") && (g.MaxEffect == 0 || pr.EffectLevel < g.MaxEffect))
                        list.Add((g, "effect", $"{g.Vanilla}: stronger ({pr.EffectCopies + 1}/{Research.CopiesNeeded(pr.EffectLevel)} to level {pr.EffectLevel + 1})"));
                    if (Catalog.Has(g, "duration") && pr.DurationLevel < VanillaUpgrades.MaxDuration)
                        list.Add((g, "duration", g.Id == "v_shotgun"
                            ? $"Shotgun: more shells ({pr.DurationCopies + 1}/{Research.CopiesNeeded(pr.DurationLevel + 1)} to {3 + pr.DurationLevel})"
                            : $"{g.Vanilla}: lasts longer ({pr.DurationCopies + 1}/{Research.CopiesNeeded(pr.DurationLevel + 1)} to {VanillaUpgrades.Lasts(g, pr.DurationLevel + 1):0.#}x)"));
                    if (Catalog.Has(g, "cooldown") && pr.CooldownLevel < VanillaUpgrades.MaxCooldown)
                        list.Add((g, "cooldown", $"{g.Vanilla}: faster ({pr.CooldownCopies + 1}/{Research.CopiesNeeded(pr.CooldownLevel + 1)} to level {pr.CooldownLevel + 1})"));
                    continue;
                }
                if (!pr.Unlocked)
                {
                    if (g.Requires == null || Store.S.Progress(g.Requires).Unlocked) list.Add((g, "unlock", $"Unlock {g.Name}"));
                    continue;
                }
                if (Catalog.Has(g, "effect") && (g.MaxEffect == 0 || pr.EffectLevel < g.MaxEffect))
                    list.Add((g, "effect", $"{g.Name} {(g.Battery > 0 ? "damage" : "effect")} ({pr.EffectCopies + 1}/{Research.CopiesNeeded(pr.EffectLevel)} to level {pr.EffectLevel + 1})"));
                if (Catalog.Has(g, "duration") && pr.DurationLevel < 11)
                    list.Add((g, "duration", $"{g.Name} {(g.Look != null ? "uses" : "duration")} ({pr.DurationCopies + 1}/{Research.CopiesNeeded(pr.DurationLevel + 1)} to {Research.DurationName(g, pr.DurationLevel + 1)})"));
                if (Catalog.Has(g, "yield") && pr.YieldLevel < Research.MaxYield)
                    list.Add((g, "yield", $"{g.Name} yield ({pr.YieldCopies + 1}/{Research.CopiesNeeded(pr.YieldLevel + 1)} to +{pr.YieldLevel + 1} each time)"));
                if (Catalog.Has(g, "cooldown"))
                {
                    if (g.Battery > 0 && pr.CooldownLevel < Weapons.MaxBatteryLevel)
                        list.Add((g, "cooldown", $"{g.Name} battery ({pr.CooldownCopies + 1}/{Research.CopiesNeeded(pr.CooldownLevel + 1)} to {Weapons.Shots(g, pr.CooldownLevel + 1)} shots)"));
                    else if (g.Battery <= 0 && Research.CooldownFor(g, pr.CooldownLevel) > 1f)
                        list.Add((g, "cooldown", $"{g.Name} cooldown ({pr.CooldownCopies + 1}/{Research.CopiesNeeded(pr.CooldownLevel + 1)} to {Research.CooldownFor(g, pr.CooldownLevel + 1):0.#} s)"));
                }
            }
            return list.OrderBy(o => o.Item2 == "unlock" ? 0 : 1).ToList();
        }

        static void FindLookTarget(PlayerControllerB p)
        {
            lookRobot = -1; lookScrap = false; lookReady = false;
            if (p.gameplayCamera == null) return;
            var cam = p.gameplayCamera.transform;
            var ray = new Ray(cam.position, cam.forward);
            float best = 3f;
            for (int i = 0; i < Stations.All.Count && i < Store.S.Robots.Count; i++)
            {
                var st = Stations.All[i];
                if (Stations.LookingAtReady(st, ray)) { lookRobot = i; lookReady = true; return; }
                if (Stations.LookingAtScrap(st, ray)) { lookRobot = i; lookScrap = true; return; }
                if (st.BenchCol != null && st.BenchCol.Raycast(ray, out var hit, best)) { best = hit.distance; lookRobot = i; }
            }
        }

        // ---------------- the bench menu ----------------
        static void OpenMenu(PlayerControllerB p, int robot)
        {
            menuRobot = robot;
            if (Store.S.Robots[robot].Current == null) Stations.PlayOnce(robot, "Wave", 1.8f);
            TerminalMenu.Open(p, $"Company R&D  //  {Store.S.Robots[robot].Name}", () => MenuRows(p, robot));
        }

        static void CloseMenu()
        {
            TerminalMenu.Close();
            menuRobot = -1;
        }

        static List<TerminalMenu.Row> MenuRows(PlayerControllerB p, int i)
        {
            var S = Store.S;
            var rows = new List<TerminalMenu.Row>();
            void Line(string t) => rows.Add(new TerminalMenu.Row { Text = t });
            if (i >= S.Robots.Count) return rows;
            var robot = S.Robots[i];

            if (robot.Making != null)
            {
                var mg = Catalog.Get(robot.Making.GearId);
                Line($"Status: making {mg?.Name} ({Research.Yield()} per run, ready on the deadline day, repeats)");
                if (CanManage) rows.Add(new TerminalMenu.Row { Text = $"Stop making {mg?.Name}", OnChoose = () => Net.Send(new Request { Type = "stopmake", Robot = i }) });
            }
            else if (robot.Current != null)
            {
                var g = Catalog.Get(robot.Current.GearId);
                Line($"Status: researching {g?.Name} ({Research.TrackName(robot.Current.Track)})");
                Line($"Sample: {robot.Current.InputItem}");
                Line(robot.Current.CancelAllowed ? "Take the sample back off the bench to cancel (today only)." : "Locked in. Done on the deadline day.");
            }
            else
            {
                Line("Status: idle");
                Line("To research: hold scrap at the bench, press [E]. [R] changes the project.");
            }
            Line("");
            if (CanManage)
            {
                rows.Add(new TerminalMenu.Row { Text = "Rename robot", OnChoose = () => TerminalMenu.StartTyping(robot.Name, n => Net.Send(new Request { Type = "rename", Robot = i, Name = n })) });
                rows.Add(new TerminalMenu.Row { Text = "Random name", OnChoose = () => Net.Send(new Request { Type = "rename", Robot = i, Name = Names.Random() }) });
                rows.Add(new TerminalMenu.Row { Text = "Move station", OnChoose = () => { CloseMenu(); Mover.Begin(i); } });
            }
            Line("");
            // gear is made by the robots, for free (the user, 2026-11-27): take what's ready, or have this robot make more
            var term = Object.FindObjectOfType<Terminal>();
            Line("Gear  (buy one now, or have this robot make them for free)");
            bool any = false;
            foreach (var g in Catalog.Gear)
            {
                if (g.Id == "robot") continue;
                var pr = S.Progress(g.Id);
                if (!pr.Unlocked) continue;
                any = true;
                var gear = g;
                int mine = Effects.LevelOf(p, g.Id);
                string about = Catalog.Summary(g, pr);
                Line($"{g.Name}  // {about}" + (mine > 0 ? "  [you have it]" : ""));
                int price = Research.Price(g, pr);
                rows.Add(new TerminalMenu.Row
                {
                    Text = $"  Buy one  ${price}",
                    Enabled = term != null && term.groupCredits >= price,
                    OnChoose = () => Net.Send(new Request { Type = "buy", GearId = gear.Id, Player = Effects.PlayerKey(p) }),
                });
                if (CanManage && !robot.Busy)
                    rows.Add(new TerminalMenu.Row
                    {
                        Text = $"  Have {robot.Name} make it  ({Research.Yield()} per run, free, ready on the deadline day)",
                        OnChoose = () => Net.Send(new Request { Type = "make", Robot = i, GearId = gear.Id }),
                    });
            }
            if (!any) Line("  Nothing unlocked yet.");
            else if (term != null) Line($"  Credits: ${term.groupCredits}");

            if (Plugin.Config2.Spoilers.Value)
            {
                Line("");
                Line("All projects (spoilers on)");
                foreach (var g in Catalog.Gear) Line($"  {g.Name}: {string.Join(", ", g.Items)} or [{string.Join(", ", g.Tags)}]");
            }
            return rows;
        }

        // ---------------- replies from host ----------------
        public static void OnReply(Reply r)
        {
            if (r == null) return;
            if (r.Type == "shrink") { Weapons.Shrink(r.NetId, r.Slot); return; }
            if (r.Type == "lamp") { GearEffects.SetLamp(r.NetId, r.Slot != 0); return; }
            if (r.Type == "beam" && r.Pos != null && r.Pos.Length >= 6)
            {
                if (r.Item == "hook")
                {
                    if (Local != null && (int)Local.playerClientId != r.Slot)
                    {
                        var holder = new GameObject("CompanyRnD.RopeStart"); holder.transform.position = new Vector3(r.Pos[0], r.Pos[1], r.Pos[2]);
                        Object.Destroy(holder, 2f);
                        // other players see the claw leave that player's gun, if it's in view
                        var shooter = StartOfRound.Instance.allPlayerScripts.FirstOrDefault(x => x != null && (int)x.playerClientId == r.Slot);
                        var gunItem = shooter?.currentlyHeldObjectServer;
                        var claw = UsableItems.ClawOf(gunItem);
                        StartOfRound.Instance.StartCoroutine(Specimens.Rope(gunItem != null ? gunItem.transform : holder.transform, new Vector3(r.Pos[3], r.Pos[4], r.Pos[5]), 1f, claw));
                    }
                    return;
                }
                Weapons.Beam(r.Item, r.Pos); return;
            }
            if (r.Type == "jam" && r.Pos != null && r.Pos.Length >= 5) { GearUse.Jam(r.Pos); return; }
            if (r.Type == "stun" && r.Pos != null && r.Pos.Length > 0) { Weapons.StunHere(r.NetId, r.Pos[0]); return; }
            if (r.Type == "chill" && r.Pos != null && r.Pos.Length > 0) { FreezeRay.Chill(r.NetId, r.Slot, r.Pos[0]); return; }
            if (r.Type == "frozen" && r.Pos != null && r.Pos.Length > 0) { FreezeRay.Freeze(r.NetId, r.Pos[0]); return; }
            if (r.Type == "cloak" && r.Pos != null && r.Pos.Length > 0) { Specimens.Cloak(r.NetId, r.Pos[0]); return; }
            if (r.Type == "placedgone") { Specimens.Gone(r.NetId); return; }
            if (r.Type == "placed" && r.Pos != null && r.Pos.Length >= 4) { Specimens.Placed(r.Item, r.Slot, r.Pos, r.NetId); return; }
            if (r.Type == "sampled") { Specimens.MarkSampled(r.NetId); return; }
            if (r.Type == "uses")
            {
                // the host set how many uses a gear item has (crd test: unlimited)
                if (Unity.Netcode.NetworkManager.Singleton != null && Unity.Netcode.NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(r.NetId, out var no))
                {
                    var gi = no.GetComponent<GearItem>();
                    if (gi != null)
                    {
                        gi.UsesLeft = r.Slot;
                        gi.RefreshTips();
                        // someone who thought it had uses left (joined late, or was handed it) finds out it's empty
                        if (r.Slot <= 0 && gi.playerHeldBy != null && gi.playerHeldBy == Local && Local.currentlyHeldObjectServer == gi) Local.DespawnHeldObject();
                    }
                }
                return;
            }
            if (r.Type == "consume")
            {
                var p = Local;
                // slot 50 is the game's utility-belt slot, where one-handed tools like the boombox go
                var held = p == null ? null : r.Slot == 50 ? p.ItemOnlySlot
                    : p.ItemSlots != null && r.Slot >= 0 && r.Slot < p.ItemSlots.Length ? p.ItemSlots[r.Slot] : null;
                if (held != null && held.itemProperties.itemName == r.Item)
                {
                    try
                    {
                        if (r.Slot == 50)
                        {
                            // the game's own "destroy item in slot" crashes on the belt slot (2026-11-27): drop it, then the host deletes it
                            var id = held.NetworkObjectId;
                            if (p.currentlyHeldObjectServer == held) p.DiscardHeldObject();
                            Net.Send(new Request { Type = "despawn", Name = id.ToString() });
                        }
                        else p.DestroyItemInSlotAndSync(r.Slot);
                        TestLog.Log("RESEARCH", $"consumed item=\"{r.Item}\" slot={r.Slot}");
                    }
                    catch (System.Exception e) { TestLog.Log("RESEARCH", $"consume_error item=\"{r.Item}\" slot={r.Slot} {e.GetType().Name}"); Plugin.Log.LogError(e); }
                }
                else TestLog.Log("RESEARCH", $"consume_failed item=\"{r.Item}\" slot={r.Slot} found=\"{held?.itemProperties?.itemName}\"");
            }
            else if (r.Type == "grab")
            {
                var p = Local;
                if (p != null) p.StartCoroutine(GrabReturned(p, r.NetId));
            }
            else if (r.Type == "flare" && r.Pos != null && r.Pos.Length >= 4) GearUse.Flare(r.Pos);
            else if (r.Type == "notice")
            {
                if (r.Robot >= 0 && r.Anim != null) Stations.PlayOnce(r.Robot, r.Anim, 1.6f);
                if (r.Text != lastNotice)
                {
                    lastNotice = r.Text;
                    HUDManager.Instance?.DisplayTip("Company R&D", r.Text, false, false, "");
                }
            }
        }

        /// <summary>The host put the scrap back on the bench; pick it up the normal way (you're looking right at it).</summary>
        static System.Collections.IEnumerator GrabReturned(PlayerControllerB p, ulong id)
        {
            var sm = Unity.Netcode.NetworkManager.Singleton?.SpawnManager;
            float until = Time.time + 3f;
            Unity.Netcode.NetworkObject no = null;
            while (Time.time < until && (sm == null || !sm.SpawnedObjects.TryGetValue(id, out no))) yield return null;
            yield return new WaitForSeconds(0.25f); // let it settle on the bench
            if (no == null || p.FirstEmptyItemSlot(null) < 0) yield break;
            var g = no.GetComponent<GrabbableObject>();
            if (g == null || g.isHeld) yield break;
            // aim the grab ray at it for this one call, then put the view back
            var cam = p.gameplayCamera.transform;
            var keep = cam.rotation;
            cam.rotation = Quaternion.LookRotation(g.transform.position - cam.position);
            p.BeginGrabObject();
            cam.rotation = keep;
        }

        public static void LogItemNamesOnce()
        {
            if (loggedItems || StartOfRound.Instance?.allItemsList == null) return;
            loggedItems = true;
            var names = StartOfRound.Instance.allItemsList.itemsList.Where(i => i != null && i.isScrap).Select(i => i.itemName);
            Plugin.Log.LogInfo("Scrap items in this game: " + string.Join(" | ", names));
        }

        /// <summary>What the crosshair hover tip should say this frame (shown by HoverTipPatch, in the game's own style).</summary>
        public static string HoverTip => atBase && !TerminalMenu.IsOpen ? prompt : null;

        static class Styles
        {
            static GUIStyle prompt;
            public static GUIStyle Prompt
            {
                get
                {
                    if (prompt != null) return prompt;
                    var bg = new Texture2D(1, 1); bg.SetPixel(0, 0, new Color(0, 0, 0, 0.6f)); bg.Apply();
                    prompt = new GUIStyle(GUI.skin.label) { fontSize = 18, alignment = TextAnchor.MiddleCenter, wordWrap = true };
                    prompt.normal.textColor = new Color(1f, 0.42f, 0f); prompt.normal.background = bg;
                    return prompt;
                }
            }
        }
    }
}
