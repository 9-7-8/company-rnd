using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>Two-player check (Debug builds only), run with --rnd-mp on both sides of a two-client LAN run that lands at the
    /// Company (modpack-builder/tools/smoketest/lan.py run ... --mb-moon=CompanyBuilding --mb-lan-nodie --rnd-mp).
    /// The client picks up a Big bolt and hands it to robot 0 with the same request as the E key; both sides check that the
    /// bolt has left the client's hand and slots and is deleted (a given bolt stayed visible). The host then
    /// finishes the research; the client walks up and confirms it with the same request as the E key, and both sides check
    /// that the result is applied and the robot celebrates. Results: BepInEx/CompanyRnD-mp.txt on each side.</summary>
    internal static class MpTest
    {
        const string Flag = "--rnd-mp";
        static bool Requested => Environment.GetCommandLineArgs().Any(a => a.Equals(Flag, StringComparison.OrdinalIgnoreCase));
        static string ResultsPath => Path.Combine(BepInEx.Paths.BepInExRootPath, "CompanyRnD-mp.txt");
        static readonly List<string> lines = new List<string>();
        static int passed, failed;
        const string Bolt = "Big bolt";

        public static void Start(MonoBehaviour runner)
        {
            if (!Requested) return;
            try { File.WriteAllText(ResultsPath, $"RUNNING {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n"); } catch { /* a missing results file is itself the failure the test runner reports */ }
            runner.StartCoroutine(Run());
            Plugin.Log.LogInfo("[MPTEST] started");
        }

        static void Add(string s) { lines.Add(s); Plugin.Log.LogInfo("[MPTEST] " + s); }
        static void Check(string name, Func<string> test)
        {
            string why;
            try { why = test(); } catch (Exception e) { why = e.GetType().Name + ": " + e.Message; }
            if (why == null) { passed++; Add("PASS  " + name); } else { failed++; Add($"FAIL  {name}: {why}"); }
        }
        static void Write(string status)
        {
            var head = $"{status} {DateTime.Now:yyyy-MM-dd HH:mm:ss}  side={(Net.IsHost ? "host" : "client")}  passed={passed} failed={failed}";
            try { File.WriteAllText(ResultsPath, head + "\n" + string.Join("\n", lines) + "\n"); } catch { /* a missing results file is itself the failure the test runner reports */ }
            Plugin.Log.LogInfo("[MPTEST] " + head);
        }

        static IEnumerator Run()
        {
            // at the Company, landed, two players, robot 0's station shown
            StartOfRound sor = null;
            bool ready = false;
            for (float t = 0; t < 1200 && !ready; t += 0.5f)
            {
                sor = StartOfRound.Instance;
                ready = sor != null && sor.localPlayerController != null && Research.AtCompany && sor.shipHasLanded
                    && sor.allPlayerScripts.Count(p => p != null && p.isPlayerControlled) >= 2
                    && Stations.All.Count > 0 && Stations.All[0].Root != null && Stations.All[0].Root.activeInHierarchy && Store.S.Robots.Count > 0;
                yield return new WaitForSecondsRealtime(0.5f);
            }
            if (!ready) { Add("FAIL  never at the Company with two players and a robot"); failed++; Write("DONE"); yield break; }
            Add($"NOTE  at the Company as {(Net.IsHost ? "host" : "client")} (player {sor.localPlayerController.playerClientId})");
            if (Net.IsHost) yield return HostSide(sor); else yield return ClientSide(sor);
            Write("DONE");
        }

        static bool Celebrating(Stations.Station st)
        {
            if (st?.Anim == null) return false;
            return st.Anim.GetCurrentAnimatorStateInfo(0).IsName("Celebrate") || st.Anim.GetNextAnimatorStateInfo(0).IsName("Celebrate");
        }

        // ---------------- host ----------------
        static IEnumerator HostSide(StartOfRound sor)
        {
            var S = Store.S;
            var robot = S.Robots[0];
            if (robot.Busy) { robot.Current = null; robot.Making = null; Store.Save(); Net.BroadcastState(); }
            var client = sor.allPlayerScripts.First(p => p != null && p.isPlayerControlled && p != sor.localPlayerController);
            var st = Stations.All[0];
            // the client walks up to the bench; then a Big bolt appears at its feet
            for (float t = 0; t < 30 && Vector3.Distance(client.transform.position, st.Root.transform.position) > 4f; t += 0.5f) yield return new WaitForSecondsRealtime(0.5f);
            Check("host: the client came to the bench", () => Vector3.Distance(client.transform.position, st.Root.transform.position) <= 4f ? null : $"{Vector3.Distance(client.transform.position, st.Root.transform.position):0.0} m away");
            var bolt = UsableItems.SpawnScrapByName(Bolt, client.transform.position + client.transform.forward * 0.7f + Vector3.up * 0.5f);
            if (bolt == null) { Add("FAIL  host: spawn a Big bolt"); failed++; yield break; }
            ulong id = bolt.NetworkObjectId;
            Add($"NOTE  host: spawned a Big bolt (id {id})");
            // it's picked up by the client, then handed in
            bool wasHeld = false;
            for (float t = 0; t < 40 && robot.Current == null; t += 0.25f) { wasHeld |= bolt != null && (object)bolt.playerHeldBy == client; yield return new WaitForSecondsRealtime(0.25f); }
            Check("host: the client picked the bolt up (host's view)", () => wasHeld ? null : "never saw it in the client's hands");
            Check("host: research started with it", () => robot.Current?.InputItem == Bolt ? null : $"robot 0: {robot.Current?.InputItem ?? "idle"}");
            yield return new WaitForSecondsRealtime(3f);
            var sm = NetworkManager.Singleton.SpawnManager;
            Check("host: the bolt is deleted", () => sm.SpawnedObjects.ContainsKey(id) ? "still spawned" : bolt != null ? "the object is still there" : null);
            Check("host: not in any of the client's slots (host's copy)", () =>
                client.ItemSlots.Any(x => (object)x == bolt) || (object)client.ItemOnlySlot == bolt ? "still in a slot" : null);
            Check("host: the client's hand is empty (host's copy)", () =>
                client.currentlyHeldObjectServer != null ? $"holding {client.currentlyHeldObjectServer.itemProperties.itemName}" : client.isHoldingObject ? "isHoldingObject is still on" : null);

            // finish it: it waits at the robot
            var pr = robot.Current;
            if (pr == null) yield break;
            var g = Catalog.Get(pr.GearId); string track = pr.Track;
            bool unlockedBefore = S.Progress(g.Id).Unlocked;
            pr.FinishQuota = -1;
            Research.Tick();
            Check("host: finished research waits at the robot", () => robot.Current == pr && pr.Done ? null : "it didn't wait");
            Check("host: the result isn't applied before it's confirmed", () => track != TrackId.Unlock || S.Progress(g.Id).Unlocked == unlockedBefore ? null : "it was");
            // the client confirms it as soon as it sees it waiting: watch from now on (run 1 started watching too late)
            bool waved = false, celebrated = false;
            for (float t = 0; t < 40 && !(robot.Current == null && celebrated && t > 1f); t += 0.1f)
            {
                if (st.Anim != null && robot.Current != null)
                    waved |= st.Anim.GetCurrentAnimatorStateInfo(0).IsName("Wave") || st.Anim.GetCurrentAnimatorStateInfo(0).IsName("Idle") || st.Anim.GetNextAnimatorStateInfo(0).IsName("Idle");
                celebrated |= Celebrating(st);
                yield return new WaitForSecondsRealtime(0.1f);
            }
            Check("host: the waiting robot stands and waves (not working)", () => waved ? null : $"state {st.State}");
            Check("host: the client confirmed it", () => robot.Current == null ? null : "still waiting");
            Check("host: the result is applied", () => track != TrackId.Unlock || S.Progress(g.Id).Unlocked ? null : $"{g.Id} still locked");
            Check("host: the robot celebrated", () => celebrated ? null : "no Celebrate animation");
            // give the client time to finish its own checks before the run moves on
            yield return new WaitForSecondsRealtime(5f);
        }

        // ---------------- client ----------------
        static IEnumerator ClientSide(StartOfRound sor)
        {
            var me = sor.localPlayerController;
            var st = Stations.All[0];
            var robot = Store.S.Robots[0];
            // walk up to robot 0's bench (teleport in front of it, on the floor)
            var bench = st.BenchCol != null ? st.BenchCol.bounds.center : st.Root.transform.position;
            var away = me.transform.position - bench; away.y = 0;
            if (away.sqrMagnitude < 0.01f) away = st.Root.transform.forward;
            var spot = bench + away.normalized * 1.4f;
            if (Physics.Raycast(spot + Vector3.up * 2f, Vector3.down, out var floor, 6f, StartOfRound.Instance.collidersAndRoomMaskAndDefault)) spot = floor.point;
            me.TeleportPlayer(spot);
            yield return new WaitForSecondsRealtime(1f);
            // the host spawns a Big bolt at our feet: pick it up the normal way
            GrabbableObject bolt = null;
            for (float t = 0; t < 30 && bolt == null; t += 0.5f)
            {
                bolt = UnityEngine.Object.FindObjectsOfType<GrabbableObject>().FirstOrDefault(x => x.itemProperties != null && x.itemProperties.itemName == Bolt
                    && !x.isHeld && x.NetworkObject != null && x.NetworkObject.IsSpawned && Vector3.Distance(x.transform.position, me.transform.position) < 4f);
                yield return new WaitForSecondsRealtime(0.5f);
            }
            if (bolt == null) { Add("FAIL  client: no Big bolt appeared"); failed++; yield break; }
            yield return new WaitForSecondsRealtime(1.5f); // let it land
            ulong id = bolt.NetworkObjectId;
            for (int tries = 0; tries < 3 && me.currentlyHeldObjectServer != bolt; tries++)
            {
                yield return Runner.GrabReturned(me, id);
                for (float t = 0; t < 4 && me.currentlyHeldObjectServer != bolt; t += 0.25f) yield return new WaitForSecondsRealtime(0.25f);
            }
            Check("client: picked up the bolt", () => me.currentlyHeldObjectServer == bolt ? null : $"holding {me.currentlyHeldObjectServer?.itemProperties?.itemName ?? "nothing"}");
            if (me.currentlyHeldObjectServer != bolt) yield break;
            yield return new WaitForSecondsRealtime(1f);

            // hand it in: the same request as pressing E at the bench
            int slot = me.currentItemSlot;
            var opts = Runner.Options(Bolt);
            Check("client: the bench offers a project for it", () => opts.Count > 0 ? null : "no options");
            if (opts.Count == 0) yield break;
            Net.Send(new Request { Type = "start", Robot = 0, GearId = opts[0].g.Id, Track = opts[0].track, Item = Bolt, Value = bolt.scrapValue, Slot = slot, NetId = id });
            yield return new WaitForSecondsRealtime(3f);
            var gone = bolt; // the reference, even once the object is deleted
            Check("client: the bolt left my slots", () => me.ItemSlots.Any(x => (object)x == gone) || (object)me.ItemOnlySlot == gone ? "still in a slot" : null);
            Check("client: my hand is empty", () => me.currentlyHeldObjectServer != null ? $"holding {me.currentlyHeldObjectServer.itemProperties.itemName}" : me.isHoldingObject ? "isHoldingObject is still on" : null);
            Check("client: the bolt is deleted here too", () => NetworkManager.Singleton.SpawnManager.SpawnedObjects.ContainsKey(id) ? "still spawned" : gone != null ? "the object is still there" : null);
            // switch away and back to that slot (where the old bug showed it again)
            int other = slot == 0 ? 1 : 0;
            me.SwitchToItemSlot(other); yield return new WaitForSecondsRealtime(0.5f);
            me.SwitchToItemSlot(slot); yield return new WaitForSecondsRealtime(0.5f);
            Check("client: back on that slot, nothing in hand", () => me.currentlyHeldObjectServer != null ? $"holding {me.currentlyHeldObjectServer.itemProperties.itemName}" : null);
            Check("client: no Big bolt visible near me", () =>
                UnityEngine.Object.FindObjectsOfType<GrabbableObject>().Any(x => x.itemProperties != null && x.itemProperties.itemName == Bolt
                    && Vector3.Distance(x.transform.position, me.transform.position) < 3f && x.GetComponentsInChildren<Renderer>().Any(r => r.enabled)) ? "one is shown" : null);

            // the host finishes it; we see it waiting, confirm it (the E key's request) and see the celebration
            for (float t = 0; t < 30 && !(robot.Current != null && robot.Current.Done); t += 0.25f) { robot = Store.S.Robots[0]; yield return new WaitForSecondsRealtime(0.25f); }
            Check("client: sees the research finished and waiting", () => robot.Current != null && robot.Current.Done ? null : "not shown as finished");
            if (robot.Current == null || !robot.Current.Done) yield break;
            yield return new WaitForSecondsRealtime(3f); // let the robot be seen waiting first
            Net.Send(new Request { Type = "confirm", Robot = 0 });
            bool celebrated = false;
            for (float t = 0; t < 10 && !celebrated; t += 0.1f) { celebrated |= Celebrating(st); yield return new WaitForSecondsRealtime(0.1f); }
            Check("client: the robot celebrated on my screen", () => celebrated ? null : "no Celebrate animation");
            yield return new WaitForSecondsRealtime(2f);
            Check("client: the robot is free again", () => Store.S.Robots[0].Current == null ? null : "still shows the research");
        }
    }
}
