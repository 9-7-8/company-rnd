using System.Linq;
using GameNetcodeStuff;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CompanyRnD
{
    /// <summary>Shows the stations at the Company, handles looking/pressing E, the bench menu, moving stations,
    /// and ticks research on the host.</summary>
    internal class Runner : MonoBehaviour
    {
        static bool atBase;
        static int menuRobot = -1;
        static string renameText = "";
        static Vector2 scroll;
        static string lastNotice = "";
        static float tickTimer;
        static bool loggedItems;
        static string prompt;
        static int lookRobot = -1; static bool lookScrap;

        static PlayerControllerB Local => GameNetworkManager.Instance?.localPlayerController;
        static bool Pressed(Key k) => Keyboard.current != null && Keyboard.current[k].wasPressedThisFrame;

        void Update()
        {
            if ((tickTimer -= Time.deltaTime) <= 0f) { tickTimer = 2f; Research.Tick(); }

            var sor = StartOfRound.Instance;
            bool want = sor != null && Research.AtCompany && sor.shipHasLanded && !sor.inShipPhase;
            if (want != atBase)
            {
                atBase = want;
                if (!want) { CloseMenu(); Mover.Cancel(); Stations.Clear(); }
            }
            prompt = null;
            var p = Local;
            if (!atBase || p == null) return;
            Stations.Sync();

            if (Mover.Robot >= 0)
            {
                bool place = Pressed(Key.E) || (Mouse.current?.leftButton.wasPressedThisFrame ?? false);
                Mover.Update(p, place, Pressed(Key.Tab) || p.isPlayerDead, Pressed(Key.R));
                prompt = "Moving the station:  [R] rotate   [E] or click to place   [Tab] cancel";
                return;
            }

            if (menuRobot >= 0)
            {
                if (p.isPlayerDead || menuRobot >= Stations.All.Count || Pressed(Key.Tab)
                    || Vector3.Distance(p.transform.position, Stations.All[menuRobot].Root.transform.position) > 5f) CloseMenu();
                else { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
                return;
            }

            FindLookTarget(p);
            if (lookRobot < 0 || p.inTerminalMenu || p.isTypingChat) return;
            var robot = Store.S.Robots[lookRobot];
            if (lookScrap)
            {
                var pr = robot.Current;
                bool canManage = Plugin.Config2.AnyoneCanUse.Value || Net.IsHost;
                if (pr.CancelAllowed && canManage)
                {
                    prompt = $"[E] Take the {pr.InputItem} back (cancels the research)";
                    if (Pressed(Key.E)) Net.Send(new Request { Type = "cancel", Robot = lookRobot });
                }
                else prompt = $"{robot.Name} is busy with the {pr.InputItem}. It stays on the bench until the research is done.";
            }
            else
            {
                prompt = $"[E] Use {robot.Name}'s bench";
                if (Pressed(Key.E)) OpenMenu(p, lookRobot);
            }
        }

        static void FindLookTarget(PlayerControllerB p)
        {
            lookRobot = -1; lookScrap = false;
            if (p.gameplayCamera == null) return;
            var cam = p.gameplayCamera.transform;
            var ray = new Ray(cam.position, cam.forward);
            float best = 3f;
            for (int i = 0; i < Stations.All.Count && i < Store.S.Robots.Count; i++)
            {
                var st = Stations.All[i];
                if (Stations.LookingAtScrap(st, ray)) { lookRobot = i; lookScrap = true; return; }
                if (st.BenchCol != null && st.BenchCol.Raycast(ray, out var hit, best)) { best = hit.distance; lookRobot = i; }
            }
        }

        // ---------------- menu ----------------
        static void OpenMenu(PlayerControllerB p, int robot)
        {
            menuRobot = robot;
            p.inTerminalMenu = true; // stops walking and looking, like the ship terminal
            renameText = Store.S.Robots[robot].Name;
            if (Store.S.Robots[robot].Current == null) Stations.PlayOnce(robot, "Wave", 1.8f);
        }

        static void CloseMenu()
        {
            if (menuRobot < 0) return;
            menuRobot = -1;
            if (Local != null) Local.inTerminalMenu = false;
            Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false;
        }

        void OnGUI()
        {
            var p = Local;
            if (!atBase || p == null) return;
            if (menuRobot < 0)
            {
                if (prompt != null)
                    GUI.Label(new Rect(Screen.width / 2f - 260, Screen.height * 0.62f, 520, 32), prompt, Styles.Prompt);
                return;
            }
            var w = Mathf.Min(720, Screen.width - 40); var h = Mathf.Min(560, Screen.height - 40);
            GUILayout.BeginArea(new Rect((Screen.width - w) / 2f, (Screen.height - h) / 2f, w, h), GUI.skin.box);
            scroll = GUILayout.BeginScrollView(scroll);
            DrawMenu(p, menuRobot);
            GUILayout.EndScrollView();
            if (GUILayout.Button("Close  [Tab]")) CloseMenu();
            GUILayout.EndArea();
        }

        static void DrawMenu(PlayerControllerB p, int i)
        {
            var S = Store.S;
            if (i >= S.Robots.Count) return;
            var robot = S.Robots[i];
            bool canManage = Plugin.Config2.AnyoneCanUse.Value || Net.IsHost;
            GUILayout.Label("COMPANY R&D", Styles.Title);
            GUILayout.Label(Research.IsDeadlineDay ? "Today is a 100% buying day. New research finishes on the next one." : "Research started today finishes on this quota's deadline day.");

            GUILayout.Space(8);
            GUILayout.BeginHorizontal();
            GUILayout.Label($"Robot: {robot.Name}", Styles.Heading);
            if (canManage)
            {
                renameText = GUILayout.TextField(renameText, 36, GUILayout.Width(220));
                if (GUILayout.Button("Rename", GUILayout.Width(80))) Net.Send(new Request { Type = "rename", Robot = i, Name = renameText });
                if (GUILayout.Button("Random", GUILayout.Width(80))) { renameText = Names.Random(); Net.Send(new Request { Type = "rename", Robot = i, Name = renameText }); }
            }
            GUILayout.EndHorizontal();
            if (canManage && GUILayout.Button("Move this station (robot and bench together)")) { CloseMenu(); Mover.Begin(i); }

            if (robot.Current != null)
            {
                var g = Catalog.Get(robot.Current.GearId);
                GUILayout.Label($"Researching: {g?.Name} ({Research.TrackName(robot.Current.Track)}), using the {robot.Current.InputItem} on the bench.");
                GUILayout.Label(robot.Current.CancelAllowed
                    ? "To cancel, pick the scrap back up off the bench (only until you leave the Company today)."
                    : "Locked in. It finishes on the deadline day.");
            }
            else DrawResearchOptions(p, i, canManage);

            GUILayout.Space(12);
            GUILayout.Label("GEAR (bought for yourself with ship credits)", Styles.Heading);
            var term = Object.FindObjectOfType<Terminal>();
            bool any = false;
            foreach (var g in Catalog.Gear)
            {
                var pr = S.Progress(g.Id);
                if (!pr.Unlocked) continue;
                any = true;
                int price = Research.Price(g, pr), mine = Effects.LevelOf(p, g.Id);
                GUILayout.BeginHorizontal();
                GUILayout.Label($"{g.Name}: {g.DescribeLevel(pr.EffectLevel)}, lasts {Research.DurationName(pr.DurationLevel)}." + (mine > 0 ? "  (You have it.)" : ""));
                GUI.enabled = term != null && term.groupCredits >= price;
                if (GUILayout.Button($"Buy ${price}", GUILayout.Width(100)))
                    Net.Send(new Request { Type = "buy", GearId = g.Id, Player = Effects.PlayerKey(p) });
                GUI.enabled = true;
                GUILayout.EndHorizontal();
            }
            if (!any) GUILayout.Label("Nothing unlocked yet. Bring scrap to research.");

            if (Plugin.Config2.Spoilers.Value)
            {
                GUILayout.Space(12);
                GUILayout.Label("ALL PROJECTS (spoilers on)", Styles.Heading);
                foreach (var g in Catalog.Gear)
                    GUILayout.Label($"{g.Name}: {g.Effect} Inputs: {string.Join(", ", g.Items)}; or anything tagged [{string.Join(", ", g.Tags)}].");
            }
        }

        static void DrawResearchOptions(PlayerControllerB p, int robotIndex, bool canManage)
        {
            var held = p.currentlyHeldObjectServer;
            if (held?.itemProperties == null || !held.itemProperties.isScrap)
            { GUILayout.Label("Idle. Hold a piece of scrap to see what it can research."); return; }
            var itemName = held.itemProperties.itemName;
            var options = Catalog.GearFedBy(itemName).ToList();
            if (options.Count == 0) { GUILayout.Label($"{itemName} has no research use (yet)."); return; }
            if (!canManage) { GUILayout.Label("Only the host can start research on this server."); return; }

            GUILayout.Label($"Holding {itemName}. Put it on the bench to research it (used up when the research finishes):");
            foreach (var g in options)
            {
                var pr = Store.S.Progress(g.Id);
                if (!pr.Unlocked) Option(robotIndex, held, g, "unlock", $"Unlock {g.Name}: {g.Effect}");
                else
                {
                    if (g.MaxEffect == 0 || pr.EffectLevel < g.MaxEffect)
                        Option(robotIndex, held, g, "effect", $"{g.Name}: improve effect ({pr.EffectCopies}/{Research.CopiesNeeded(pr.EffectLevel)} toward level {pr.EffectLevel + 1}: {g.DescribeLevel(pr.EffectLevel + 1)})");
                    if (pr.DurationLevel < 11)
                        Option(robotIndex, held, g, "duration", $"{g.Name}: improve duration ({pr.DurationCopies}/{Research.CopiesNeeded(pr.DurationLevel + 1)} toward {Research.DurationName(pr.DurationLevel + 1)})");
                }
            }
        }

        static void Option(int robot, GrabbableObject held, GearDef g, string track, string label)
        {
            if (GUILayout.Button(label))
                Net.Send(new Request { Type = "start", Robot = robot, GearId = g.Id, Track = track,
                    Item = held.itemProperties.itemName, Value = held.scrapValue, Slot = Local.currentItemSlot });
        }

        // ---------------- replies from host ----------------
        public static void OnReply(Reply r)
        {
            if (r == null) return;
            if (r.Type == "consume")
            {
                var p = Local;
                var held = p?.ItemSlots != null && r.Slot >= 0 && r.Slot < p.ItemSlots.Length ? p.ItemSlots[r.Slot] : null;
                if (held != null && held.itemProperties.itemName == r.Item) p.DestroyItemInSlotAndSync(r.Slot);
            }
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

        public static void LogItemNamesOnce()
        {
            if (loggedItems || StartOfRound.Instance?.allItemsList == null) return;
            loggedItems = true;
            var names = StartOfRound.Instance.allItemsList.itemsList.Where(i => i != null && i.isScrap).Select(i => i.itemName);
            Plugin.Log.LogInfo("Scrap items in this game: " + string.Join(" | ", names));
        }

        static class Styles
        {
            static GUIStyle prompt, title, heading;
            public static GUIStyle Prompt => prompt ?? (prompt = new GUIStyle(GUI.skin.box) { fontSize = 16, alignment = TextAnchor.MiddleCenter, wordWrap = true });
            public static GUIStyle Title => title ?? (title = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold });
            public static GUIStyle Heading => heading ?? (heading = new GUIStyle(GUI.skin.label) { fontSize = 16, fontStyle = FontStyle.Bold });
        }
    }
}
