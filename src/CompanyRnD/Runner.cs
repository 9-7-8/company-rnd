using System.Linq;
using GameNetcodeStuff;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CompanyRnD
{
    /// <summary>Spawns the placeholder bench at the Company, runs the menu, and ticks research on the host.</summary>
    internal class Runner : MonoBehaviour
    {
        static GameObject bench;
        static Collider benchCollider;
        public static Vector3? BenchPosition => bench != null ? bench.transform.position : (Vector3?)null;

        static bool menuOpen;
        static string renameText = "";
        static Vector2 scroll;
        static string lastNotice = "";
        static float tickTimer;
        static bool loggedItems;

        static PlayerControllerB Local => GameNetworkManager.Instance?.localPlayerController;

        void Update()
        {
            var sor = StartOfRound.Instance;
            bool wantBench = sor != null && Research.AtCompany && sor.shipHasLanded && !sor.inShipPhase;
            if (wantBench && bench == null) SpawnBench();
            if (!wantBench && bench != null) { CloseMenu(); Destroy(bench); bench = null; }

            if ((tickTimer -= Time.deltaTime) <= 0f) { tickTimer = 2f; Research.Tick(); }

            var p = Local;
            if (bench == null || p == null) return;
            if (menuOpen)
            {
                if (p.isPlayerDead || Vector3.Distance(p.transform.position, bench.transform.position) > 5f
                    || (Keyboard.current?.tabKey.wasPressedThisFrame ?? false)) CloseMenu();
                else { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
            }
            else if (LookingAtBench(p) && (Keyboard.current?.eKey.wasPressedThisFrame ?? false) && !p.inTerminalMenu && !p.isTypingChat)
                OpenMenu(p);
        }

        static bool LookingAtBench(PlayerControllerB p)
        {
            if (benchCollider == null || p.gameplayCamera == null) return false;
            var cam = p.gameplayCamera.transform;
            return benchCollider.Raycast(new Ray(cam.position, cam.forward), out _, 3f);
        }

        // ---------------- bench placement ----------------
        static void SpawnBench()
        {
            var desk = FindObjectOfType<DepositItemsDesk>();
            Vector3 origin = desk != null ? desk.transform.position : Local != null ? Local.transform.position : Vector3.zero;
            Material mat = desk?.GetComponentInChildren<MeshRenderer>()?.sharedMaterial;
            Vector3 spot = origin + Vector3.forward * 2f;
            bool found = false;
            foreach (float r in new[] { 4f, 6f, 8f })
            {
                for (int i = 0; i < 8 && !found; i++)
                {
                    var dir = Quaternion.Euler(0, i * 45f, 0) * Vector3.right;
                    var from = origin + dir * r + Vector3.up * 2f;
                    if (Physics.Raycast(from, Vector3.down, out var hit, 6f, ~0, QueryTriggerInteraction.Ignore)
                        && hit.normal.y > 0.8f && hit.point.y > origin.y - 2.5f && hit.point.y < origin.y + 1f
                        && !Physics.CheckBox(hit.point + Vector3.up * 1.0f, new Vector3(0.8f, 0.8f, 0.6f), Quaternion.identity, ~0, QueryTriggerInteraction.Ignore))
                    { spot = hit.point; found = true; }
                }
                if (found) break;
            }

            bench = new GameObject("CompanyRnD.Bench");
            bench.transform.position = spot;
            if (desk != null) bench.transform.LookAt(new Vector3(origin.x, spot.y, origin.z));

            var table = GameObject.CreatePrimitive(PrimitiveType.Cube);
            table.transform.SetParent(bench.transform, false);
            table.transform.localScale = new Vector3(1.4f, 0.9f, 0.7f);
            table.transform.localPosition = new Vector3(0, 0.45f, 0);
            benchCollider = table.GetComponent<Collider>();

            var robot = GameObject.CreatePrimitive(PrimitiveType.Capsule); // placeholder until the robot model is in
            robot.transform.SetParent(bench.transform, false);
            robot.transform.localScale = new Vector3(0.6f, 0.8f, 0.6f);
            robot.transform.localPosition = new Vector3(0, 0.8f, -0.75f);
            Destroy(robot.GetComponent<Collider>());

            if (mat != null)
                foreach (var mr in bench.GetComponentsInChildren<MeshRenderer>()) mr.sharedMaterial = mat;
            Plugin.Log.LogInfo($"R&D bench placed at {spot} (found floor: {found})");
        }

        // ---------------- menu ----------------
        static void OpenMenu(PlayerControllerB p)
        {
            menuOpen = true;
            p.inTerminalMenu = true; // stops walking and looking, like the ship terminal
            renameText = Store.S.Robots.FirstOrDefault()?.Name ?? "";
            var held = p.currentlyHeldObjectServer;
            if (held?.itemProperties != null && !Store.S.SeenItems.Contains(held.itemProperties.itemName))
                Store.S.SeenItems.Add(held.itemProperties.itemName); // local "seen" for no-spoilers display
        }

        static void CloseMenu()
        {
            if (!menuOpen) return;
            menuOpen = false;
            if (Local != null) Local.inTerminalMenu = false;
            Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false;
        }

        void OnGUI()
        {
            var p = Local;
            if (bench == null || p == null) return;
            if (!menuOpen)
            {
                if (LookingAtBench(p))
                    GUI.Label(new Rect(Screen.width / 2f - 120, Screen.height * 0.62f, 240, 30), "[E] Use the R&D bench", Styles.Prompt);
                return;
            }
            var w = Mathf.Min(720, Screen.width - 40); var h = Mathf.Min(560, Screen.height - 40);
            GUILayout.BeginArea(new Rect((Screen.width - w) / 2f, (Screen.height - h) / 2f, w, h), GUI.skin.box);
            scroll = GUILayout.BeginScrollView(scroll);
            DrawMenu(p);
            GUILayout.EndScrollView();
            if (GUILayout.Button("Close  [Tab]")) CloseMenu();
            GUILayout.EndArea();
        }

        static void DrawMenu(PlayerControllerB p)
        {
            var S = Store.S;
            bool canManage = Plugin.Config2.AnyoneCanUse.Value || Net.IsHost;
            GUILayout.Label("COMPANY R&D", Styles.Title);
            GUILayout.Label(Research.IsDeadlineDay ? "Today is a 100% buying day. New research finishes on the next one." : "Research started today finishes on this quota's deadline day.");

            for (int i = 0; i < S.Robots.Count; i++)
            {
                var robot = S.Robots[i];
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

                if (robot.Current != null)
                {
                    var g = Catalog.Get(robot.Current.GearId);
                    GUILayout.Label($"Researching: {g?.Name} ({Research.TrackName(robot.Current.Track)}), using {robot.Current.InputItem}. Done on the deadline day after {robot.Current.FinishQuota} completed quotas.");
                    if (robot.Current.CancelAllowed && canManage && GUILayout.Button("Cancel and get the scrap back (only until you leave today)"))
                        Net.Send(new Request { Type = "cancel", Robot = i });
                }
                else DrawResearchOptions(p, i, canManage);
            }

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
            if (!Research.AtCompany || !canManage) { GUILayout.Label("Only the host can start research on this server."); return; }

            GUILayout.Label($"Holding {itemName}. Research it (the scrap is used up):");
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
            else if (r.Type == "notice" && r.Text != lastNotice)
            {
                lastNotice = r.Text;
                HUDManager.Instance?.DisplayTip("Company R&D", r.Text, false, false, "");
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
            public static GUIStyle Prompt => prompt ?? (prompt = new GUIStyle(GUI.skin.box) { fontSize = 16, alignment = TextAnchor.MiddleCenter });
            public static GUIStyle Title => title ?? (title = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold });
            public static GUIStyle Heading => heading ?? (heading = new GUIStyle(GUI.skin.label) { fontSize = 16, fontStyle = FontStyle.Bold });
        }
    }
}
