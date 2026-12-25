using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Unity.Netcode;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CompanyRnD
{
    /// <summary>Two-player check of our items' parenting (Debug builds only), run with --rnd-mp-items on both
    /// sides of a two-client LAN run that lands on a moon (lan.py run ... --mb-lan-nodie --rnd-mp-items).
    /// The host spawns one of each kind of our item outside the ship (a teleporter core, a thruster, a gear item, a kit, a
    /// specimen, a sample, a trap part, the broken robot, a weapon copy and a store copy). The CLIENT picks each one up, carries
    /// it into the ship and drops it there; both sides check it's on the ship (parented to it, in the ship room). After
    /// take-off both sides check they all went with the ship, and the client picks one up and drops it again in orbit. Each side
    /// counts "Only the server can reparent NetworkObjects" errors. --rnd-keep-parent-sync leaves parent syncing on (the negative control).
    /// Results: BepInEx/CompanyRnD-mp-items.txt on each side.</summary>
    internal static class MpItemsTest
    {
        const string Flag = "--rnd-mp-items";
        static bool Requested => Environment.GetCommandLineArgs().Any(a => a.Equals(Flag, StringComparison.OrdinalIgnoreCase));
        static string ResultsPath => Path.Combine(BepInEx.Paths.BepInExRootPath, "CompanyRnD-mp-items.txt");
        static readonly List<string> lines = new List<string>();
        static int passed, failed, reparentErrors;

        public static void Start(MonoBehaviour runner)
        {
            if (!Requested) return;
            try { File.WriteAllText(ResultsPath, $"RUNNING {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n"); } catch { /* a missing results file is itself the failure the test runner reports */ }
            Application.logMessageReceived += (msg, stack, type) => { if (msg != null && msg.Contains("Only the server can reparent")) reparentErrors++; };
            runner.StartCoroutine(Run());
            bool keep = Environment.GetCommandLineArgs().Any(a => a.Equals("--rnd-keep-parent-sync", StringComparison.OrdinalIgnoreCase));
            Plugin.Log.LogInfo("[MPITEMS] started" + (keep ? " (parent sync left ON: before 5gj)" : ""));
        }

        static void Add(string s) { lines.Add(s); Plugin.Log.LogInfo("[MPITEMS] " + s); }
        static void Check(string name, Func<string> test)
        {
            string why;
            try { why = test(); } catch (Exception e) { why = e.GetType().Name + ": " + e.Message; }
            if (why == null) { passed++; Add("PASS  " + name); } else { failed++; Add($"FAIL  {name}: {why}"); }
        }
        static void Write(string status)
        {
            var head = $"{status} {DateTime.Now:yyyy-MM-dd HH:mm:ss}  side={(Net.IsHost ? "host" : "client")}  passed={passed} failed={failed}  reparent_errors={reparentErrors}";
            try { File.WriteAllText(ResultsPath, head + "\n" + string.Join("\n", lines) + "\n"); } catch { /* a missing results file is itself the failure the test runner reports */ }
            Plugin.Log.LogInfo("[MPITEMS] " + head);
        }
        static IEnumerator Until(Func<bool> ok, float seconds)
        {
            for (float end = Time.realtimeSinceStartup + seconds; Time.realtimeSinceStartup < end && !ok();) yield return null;
        }

        /// <summary>The same list on both sides: one item of each kind.</summary>
        static List<Item> Chosen()
        {
            var made = (IList)typeof(UsableItems).GetField("made", BindingFlags.NonPublic | BindingFlags.Static).GetValue(null);
            var list = made.Cast<UsableItems.Made>().ToList();
            var pick = new List<Item>();
            void Take(UsableItems.Made m) { if (m?.Item != null && !pick.Contains(m.Item)) pick.Add(m.Item); }
            Take(list.FirstOrDefault(m => m.Item.itemName == UsableItems.CoreName));
            Take(list.FirstOrDefault(m => m.Item.itemName == UsableItems.ThrusterName));
            Take(list.FirstOrDefault(m => m.Id != null));
            Take(list.FirstOrDefault(m => m.Look == "Gift"));
            Take(list.FirstOrDefault(m => m.Look == "Jar of pickles"));
            Take(list.FirstOrDefault(m => m.Look == "Flask"));
            Take(list.FirstOrDefault(m => m.Look == "V-type engine" && !m.Item.twoHanded) ?? list.FirstOrDefault(m => m.Look == "V-type engine"));
            if (BrokenRobotItem.Item != null) pick.Add(BrokenRobotItem.Item);
            var all = StartOfRound.Instance.allItemsList.itemsList.Where(i => i?.spawnPrefab != null && i.spawnPrefab.name.StartsWith("CompanyRnD_")).ToList();
            var copy = all.FirstOrDefault(i => !i.spawnPrefab.name.StartsWith("CompanyRnD_stock_") && !list.Any(m => m.Item == i) && i != BrokenRobotItem.Item);
            if (copy != null) pick.Add(copy);
            var stock = all.FirstOrDefault(i => i.spawnPrefab.name.StartsWith("CompanyRnD_stock_"));
            if (stock != null) pick.Add(stock);
            return pick;
        }

        /// <summary>Where the row of items starts: an outdoor spot about 15 m from the ship (same on both sides).</summary>
        static Vector3 RowStart(StartOfRound sor)
        {
            var ship = sor.elevatorTransform.position;
            var nodes = RoundManager.Instance.outsideAINodes.Where(n => n != null).Select(n => n.transform.position).ToList();
            var best = nodes.Where(p => Vector3.Distance(p, ship) > 10f).OrderBy(p => Mathf.Abs(Vector3.Distance(p, ship) - 15f)).FirstOrDefault();
            return best == default ? ship + sor.elevatorTransform.forward * 15f : best;
        }

        static Vector3 Spot(StartOfRound sor, int i)
        {
            var start = RowStart(sor);
            var away = start - sor.elevatorTransform.position; away.y = 0f; // the row runs away from the ship, so every spot is outdoors
            var at = start + (away.sqrMagnitude > 0.01f ? away.normalized : Vector3.forward) * (i * 1.3f);
            return Physics.Raycast(at + Vector3.up * 4f, Vector3.down, out var hit, 12f, sor.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore) ? hit.point : at;
        }

        static IEnumerator Run()
        {
            StartOfRound sor = null;
            bool ready = false;
            for (float t = 0; t < 1200 && !ready; t += 0.5f)
            {
                sor = StartOfRound.Instance;
                ready = sor != null && sor.localPlayerController != null && sor.shipHasLanded && !sor.inShipPhase && RoundManager.Instance != null
                    && RoundManager.Instance.dungeonCompletedGenerating && sor.currentLevel != null && sor.currentLevel.sceneName != "CompanyBuilding"
                    && sor.allPlayerScripts.Count(p => p != null && p.isPlayerControlled) >= 2;
                yield return new WaitForSecondsRealtime(0.5f);
            }
            if (!ready) { Add("FAIL  never landed on a moon with two players"); failed++; Write("DONE"); yield break; }
            var items = Chosen();
            string side = Net.IsHost ? "host" : "client";
            Add($"NOTE  {side} on {sor.currentLevel.PlanetName}; {items.Count} kinds: {string.Join(", ", items.Select(i => i.itemName))}");
            if (Net.IsHost) yield return HostSide(sor, items); else yield return ClientSide(sor, items);
            Write("DONE");
        }

        static readonly Dictionary<Item, GrabbableObject> ours = new Dictionary<Item, GrabbableObject>();

        static bool OnShip(GrabbableObject g, StartOfRound sor) => g != null && g.transform.parent == sor.elevatorTransform && sor.shipBounds.bounds.Contains(g.transform.position);

        // ---------------- host ----------------
        static IEnumerator HostSide(StartOfRound sor, List<Item> items)
        {
            for (int i = 0; i < items.Count; i++)
            {
                var item = items[i];
                var go = Object.Instantiate(item.spawnPrefab, Spot(sor, i) + Vector3.up * 0.4f, Quaternion.identity, RoundManager.Instance.spawnedScrapContainer);
                var g = go.GetComponent<GrabbableObject>(); g.fallTime = 0f;
                go.GetComponent<NetworkObject>().Spawn();
                if (item.isScrap) g.SetScrapValue(Mathf.Max(1, item.minValue));
                ours[item] = g;
            }
            Add($"NOTE  host spawned {ours.Count} items in a row at {RowStart(sor):F0}");
            yield return Until(() => ours.Values.All(g => g != null && g.isInShipRoom && !g.isHeld), 150f);
            foreach (var kv in ours) Check($"host: {kv.Key.itemName} carried in by the client is on the ship here", () => OnShip(kv.Value, sor) && kv.Value.isInShipRoom ? null : Where(kv.Value, sor));
            yield return Until(() => sor.inShipPhase, 300f);
            yield return new WaitForSecondsRealtime(8f);
            foreach (var kv in ours) Check($"host: {kv.Key.itemName} went with the ship to orbit", () => OnShip(kv.Value, sor) ? null : Where(kv.Value, sor));
            yield return new WaitForSecondsRealtime(10f); // the client picks one up and drops it again
            Check("host: no \"Only the server can reparent\" errors on this side", () => reparentErrors == 0 ? null : $"{reparentErrors}");
        }

        static string Where(GrabbableObject g, StartOfRound sor) => g == null ? "gone" :
            $"parent {(g.transform.parent != null ? g.transform.parent.name : "none")}, in ship bounds {sor.shipBounds.bounds.Contains(g.transform.position)}, ship room {g.isInShipRoom}, held {g.isHeld}, at {g.transform.position:F1}";

        // ---------------- client ----------------
        static IEnumerator ClientSide(StartOfRound sor, List<Item> items)
        {
            var row = RowStart(sor);
            GrabbableObject Find(Item item) => Object.FindObjectsOfType<GrabbableObject>()
                .Where(g => g.itemProperties == item && g.NetworkObject != null && g.NetworkObject.IsSpawned && !g.isInShipRoom && Vector3.Distance(g.transform.position, row) < 25f)
                .OrderBy(g => Vector3.Distance(g.transform.position, row)).FirstOrDefault();
            yield return Until(() => items.All(i => Find(i) != null), 30f);
            yield return new WaitForSecondsRealtime(1.5f);
            var me = sor.localPlayerController;
            var box = sor.shipInnerRoomBounds.bounds;
            for (int i = 0; i < items.Count; i++)
            {
                var item = items[i];
                var g = Find(item);
                Check($"client: sees the host's {item.itemName}", () => g != null ? null : "not here");
                if (g == null) continue;
                ours[item] = g;
                yield return Grab(g);
                Check($"client: picked up {item.itemName}", () => me.currentlyHeldObjectServer == g ? null : $"holding {me.currentlyHeldObjectServer?.itemProperties?.itemName ?? "nothing"}");
                if (me.currentlyHeldObjectServer != g) continue;
                var inside = new Vector3(box.center.x + (i % 4 - 1.5f) * 0.6f, box.min.y + 0.3f, box.center.z + (i / 4 - 1f) * 0.6f);
                me.TeleportPlayer(inside);
                me.isInElevator = true; me.isInHangarShipRoom = true; me.isInsideFactory = false;
                yield return new WaitForSecondsRealtime(0.6f);
                me.DiscardHeldObject();
                yield return new WaitForSecondsRealtime(1.2f);
                Check($"client: {item.itemName} dropped in the ship is on the ship", () => OnShip(g, sor) && g.isInShipRoom && !g.isHeld ? null : Where(g, sor));
            }
            int during = reparentErrors;
            Add($"NOTE  client: {during} reparent errors while carrying");
            yield return Until(() => sor.inShipPhase, 300f);
            yield return new WaitForSecondsRealtime(3f);
            foreach (var kv in ours) Check($"client: {kv.Key.itemName} went with the ship to orbit", () => OnShip(kv.Value, sor) ? null : Where(kv.Value, sor));
            var again = ours.Values.FirstOrDefault(g => g != null);
            if (again != null)
            {
                yield return Grab(again);
                Check($"client: picked up {again.itemProperties.itemName} again in orbit", () => me.currentlyHeldObjectServer == again ? null : "not held");
                me.DiscardHeldObject();
                yield return new WaitForSecondsRealtime(1.2f);
                Check($"client: dropped it on the ship again", () => OnShip(again, sor) ? null : Where(again, sor));
            }
            Check("client: no \"Only the server can reparent\" errors on this side", () => reparentErrors == 0 ? null : $"{reparentErrors}");
        }

        static IEnumerator Grab(GrabbableObject g)
        {
            var me = StartOfRound.Instance.localPlayerController;
            if (me.currentlyHeldObjectServer != null && me.currentlyHeldObjectServer != g) { me.DiscardHeldObject(); yield return new WaitForSecondsRealtime(1f); }
            me.TeleportPlayer(g.transform.position + Vector3.right * 0.8f + Vector3.up * 0.1f);
            me.isInElevator = me.isInHangarShipRoom = StartOfRound.Instance.shipInnerRoomBounds.bounds.Contains(g.transform.position);
            yield return new WaitForSecondsRealtime(0.4f);
            var off = Object.FindObjectsOfType<GrabbableObject>().Where(o => o != g).SelectMany(o => o.GetComponentsInChildren<Collider>()).Where(c => c.enabled).ToList();
            foreach (var c in off) c.enabled = false;
            var cam = me.gameplayCamera.transform; var was = cam.rotation;
            var hits = g.GetComponentsInChildren<Collider>().Where(c => c.enabled && !c.isTrigger).ToList();
            var aim = hits.Count > 0 ? hits[0].bounds.center : g.transform.position;
            cam.rotation = Quaternion.LookRotation(aim - cam.position);
            me.BeginGrabObject();
            cam.rotation = was;
            foreach (var c in off) if (c != null) c.enabled = true;
            yield return Until(() => me.currentlyHeldObjectServer == g && !me.isGrabbingObjectAnimation, 5f);
            yield return new WaitForSecondsRealtime(0.3f);
        }
    }
}
