using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>Two-player check for Company furniture (Debug builds only), run with --rnd-mp-decor on both
    /// sides of a two-client LAN run that lands at the Company (lan.py run ... --mb-moon=CompanyBuilding --rnd-mp-decor).
    /// The host moves a piece of ship furniture outside the ship at the Company (the same calls as build mode's confirm).
    /// Both sides check it is recorded and shown at its spot. The client then asks the host for the join sync
    /// (SyncShipUnlockablesServerRpc, what a joining player's game asks for; it used to delete the client's record) and checks
    /// the piece is still recorded and at its spot. Once the ship is back in orbit, both sides check the piece is hidden.
    /// With --mb-late-join the client also checks the state it got on joining mid-round.
    /// Results: BepInEx/CompanyRnD-mp-decor.txt on each side.</summary>
    internal static class MpDecorTest
    {
        const string Flag = "--rnd-mp-decor";
        static bool Requested => Environment.GetCommandLineArgs().Any(a => a.Equals(Flag, StringComparison.OrdinalIgnoreCase));
        /// <summary>Negative control: turns the fix off, so the checks can be seen to fail.</summary>
        internal static bool NoFix => Environment.GetCommandLineArgs().Any(a => a.Equals("--rnd-nofix-5fi", StringComparison.OrdinalIgnoreCase));
        static string ResultsPath => Path.Combine(BepInEx.Paths.BepInExRootPath, "CompanyRnD-mp-decor.txt");
        static readonly List<string> lines = new List<string>();
        static int passed, failed;

        public static void Start(MonoBehaviour runner)
        {
            if (!Requested) return;
            try { File.WriteAllText(ResultsPath, $"RUNNING {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n"); } catch { /* a missing results file is itself the failure the test runner reports */ }
            runner.StartCoroutine(Run());
            Plugin.Log.LogInfo("[MPDECOR] started" + (NoFix ? " (5fi fix OFF: negative control)" : ""));
        }

        static void Add(string s) { lines.Add(s); Plugin.Log.LogInfo("[MPDECOR] " + s); }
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
            Plugin.Log.LogInfo("[MPDECOR] " + head);
        }

        static bool CompanyLoaded()
        {
            var s = UnityEngine.SceneManagement.SceneManager.GetSceneByName(Research.CompanyScene);
            return s.IsValid() && s.isLoaded;
        }

        static PlaceableShipObject Piece(int id) => UnityEngine.Object.FindObjectsOfType<PlaceableShipObject>().FirstOrDefault(p => p.unlockableID == id);
        static Renderer Look(PlaceableShipObject p) => p.mainMesh != null ? p.mainMesh.GetComponent<Renderer>() : null;
        static bool Shown(PlaceableShipObject p) { var r = Look(p); return r != null && r.enabled && r.gameObject.activeInHierarchy; }
        static DecorSpot Record(int id) => Store.S.CompanyDecor.FirstOrDefault(d => d.Id == id);
        static string Where(PlaceableShipObject p) => p.mainMesh != null ? p.mainMesh.transform.position.ToString("F1") : "?";

        static IEnumerator Run()
        {
            StartOfRound sor = null;
            bool ready = false;
            for (float t = 0; t < 1200 && !ready; t += 0.5f)
            {
                sor = StartOfRound.Instance;
                ready = sor != null && sor.localPlayerController != null && Research.AtCompany && sor.shipHasLanded && CompanyLoaded();
                yield return new WaitForSecondsRealtime(0.5f);
            }
            if (!ready) { Add("FAIL  never landed at the Company"); failed++; Write("DONE"); yield break; }
            Add($"NOTE  at the Company as {(Net.IsHost ? "host" : "client")}");
            if (Net.IsHost) yield return HostSide(sor); else yield return ClientSide(sor);
            Write("DONE");
        }

        // ---------------- host ----------------
        static IEnumerator HostSide(StartOfRound sor)
        {
            yield return new WaitForSecondsRealtime(3f);
            var list = sor.unlockablesList.unlockables;
            var all = UnityEngine.Object.FindObjectsOfType<PlaceableShipObject>()
                .Where(p => p.parentObject != null && p.mainMesh != null && p.placeObjectCollider != null && p.unlockableID >= 0 && p.unlockableID < list.Count
                    && !list[p.unlockableID].inStorage && (list[p.unlockableID].alreadyUnlocked || list[p.unlockableID].hasBeenUnlockedByPlayer)
                    && p.parentObject.GetComponent<NetworkObject>() != null && Record(p.unlockableID) == null).ToList();
            string[] prefer = { "Cupboard", "File Cabinet", "Bunkbeds" };
            var piece = prefer.Select(n => all.FirstOrDefault(p => list[p.unlockableID].unlockableName == n)).FirstOrDefault(p => p != null)
                     ?? all.FirstOrDefault(p => !list[p.unlockableID].unlockableName.Contains("Terminal"));
            if (piece == null) { Add("FAIL  host: no ship furniture to move (" + all.Count + " candidates)"); failed++; yield break; }
            int id = piece.unlockableID;
            Add($"NOTE  host: moving {list[id].unlockableName} (id {id}) outside the ship");

            // a floor spot by the Company's sell counter, toward the ship (sure to be walkable ground outside the ship)
            var desk = UnityEngine.Object.FindObjectOfType<DepositItemsDesk>();
            var ship = sor.elevatorTransform.position;
            // candidates: by the counter toward the ship, then rings around the ship; the first with solid ground that isn't the ship
            var tries = new List<Vector3>();
            if (desk != null) { var d0 = ship - desk.transform.position; d0.y = 0; foreach (var k in new[] { 4f, 6f, 8f, 3f }) tries.Add(desk.transform.position + d0.normalized * k); }
            foreach (var k in new[] { 10f, 13f, 16f })
                foreach (var v in new[] { sor.elevatorTransform.right, -sor.elevatorTransform.right, sor.elevatorTransform.forward, -sor.elevatorTransform.forward })
                    tries.Add(ship + v * k);
            RaycastHit floor = default; bool found = false;
            foreach (var spot in tries)
            {
                if (!Physics.Raycast(spot + Vector3.up * 15f, Vector3.down, out var hit, 40f, Physics.AllLayers, QueryTriggerInteraction.Ignore)) continue;
                if (hit.collider.transform.IsChildOf(sor.elevatorTransform) || Mathf.Abs(hit.point.y - ship.y) > 6f) continue;
                floor = hit; found = true; break;
            }
            if (!found) { Add("FAIL  host: no floor found outside the ship (" + tries.Count + " spots tried)"); failed++; yield break; }
            Add($"NOTE  host: floor at {floor.point:F1} ({floor.collider.name})");
            var col = piece.placeObjectCollider;
            var at = floor.point + Vector3.up * (col.transform.position.y - col.bounds.min.y + 0.05f);
            var rot = piece.mainMesh.transform.eulerAngles;
            // what build mode's confirm does
            ShipBuildModeManager.Instance.PlaceShipObject(at, rot, piece);
            ShipBuildModeManager.Instance.PlaceShipObjectServerRpc(at, rot, piece.parentObject.GetComponent<NetworkObject>(), (int)sor.localPlayerController.playerClientId);
            Add($"NOTE  host: placed at {at:F1} (ship at {ship:F1})");
            yield return new WaitForSecondsRealtime(2f);
            Check("host: the piece is recorded as standing at the Company", () => Record(id) != null ? null : "no record");
            Check("host: the piece is shown at the Company", () => Shown(piece) ? null : "hidden");
            Check("host: the piece is at its spot", () => Vector3.Distance(piece.mainMesh.transform.position, at) < 3f ? null : $"at {Where(piece)}, placed at {at:F1}");
            // the client checks the join sync now; then the ship leaves (lan.py's host pulls the lever)
            for (float t = 0; t < 300 && CompanyLoaded(); t += 0.5f) yield return new WaitForSecondsRealtime(0.5f);
            yield return new WaitForSecondsRealtime(1f);
            Check("host: in orbit, the piece is still recorded", () => Record(id) != null ? null : "record gone");
            Check("host: in orbit, the piece is hidden", () => !Shown(piece) ? null : $"shown at {Where(piece)}");
            // route the ship away from the Company (to Experimentation, free), as when a friend joined: the client then
            // checks the join sync there
            var exp = sor.levels.FirstOrDefault(l => l.sceneName == "Level1Experimentation");
            var term = UnityEngine.Object.FindObjectOfType<Terminal>();
            // the game refuses a route while it's still finishing the takeoff: ask again every 2 s
            for (float t = 0; t < 30 && Research.AtCompany && exp != null && term != null; t += 2f)
            {
                if (!sor.travellingToNewLevel) sor.ChangeLevelServerRpc(exp.levelID, term.groupCredits);
                yield return new WaitForSecondsRealtime(2f);
            }
            Add($"NOTE  host: route state: level {sor.currentLevel?.PlanetName}, travelling {sor.travellingToNewLevel}, began loading {sor.beganLoadingNewLevel}, in orbit {sor.inShipPhase}");
            Check("host: routed away from the Company", () => !Research.AtCompany ? null : "still routed to the Company");
            yield return new WaitForSecondsRealtime(10f);
            Check("host: away from the Company, the piece is still recorded", () => Record(id) != null ? null : "record gone");
            Check("host: away from the Company, the piece is hidden", () => !Shown(piece) ? null : $"shown at {Where(piece)}");
        }

        // ---------------- client ----------------
        static IEnumerator ClientSide(StartOfRound sor)
        {
            DecorSpot rec = null;
            for (float t = 0; t < 120 && rec == null; t += 0.5f) { rec = Store.S.CompanyDecor.LastOrDefault(); yield return new WaitForSecondsRealtime(0.5f); }
            Check("client: the host's record of the piece arrived", () => rec != null ? null : "no record");
            if (rec == null) yield break;
            int id = rec.Id;
            yield return new WaitForSecondsRealtime(3f);
            var piece = Piece(id);
            Check("client: the piece exists here", () => piece != null ? null : "not found");
            if (piece == null) yield break;
            Check("client: the piece is shown at the Company", () => Shown(piece) ? null : "hidden");
            var before = piece.mainMesh.transform.position;
            Add($"NOTE  client: piece {id} at {Where(piece)}");

            // what a joining player's game asks for: the host sends every piece's place (this deleted our record)
            sor.SyncShipUnlockablesServerRpc();
            yield return new WaitForSecondsRealtime(5f);
            Check("client: after the join sync, the piece is still recorded", () => Record(id) != null ? null : "record deleted");
            Check("client: after the join sync, the piece is shown at the Company", () => Shown(piece) ? null : "hidden");
            Check("client: after the join sync, the piece is at its spot", () => Vector3.Distance(piece.mainMesh.transform.position, before) < 0.5f ? null : $"moved from {before:F1} to {Where(piece)}");

            // the ship leaves: away from the Company the piece must be hidden on our screen too (what the other player saw)
            for (float t = 0; t < 300 && CompanyLoaded(); t += 0.5f) yield return new WaitForSecondsRealtime(0.5f);
            yield return new WaitForSecondsRealtime(1f);
            Check("client: in orbit, the piece is still recorded", () => Record(id) != null ? null : "record gone");
            Check("client: in orbit, the piece is hidden", () => !Shown(piece) ? null : $"shown at {Where(piece)}");

            // the case a friend hit: joining (or rejoining) while the ship is away from the Company. There the game's placing
            // doesn't count as "at the Company", so a deleted record isn't made again (at the Company it is, see above)
            for (float t = 0; t < 30 && Research.AtCompany; t += 0.5f) yield return new WaitForSecondsRealtime(0.5f);
            Check("client: the ship is routed away from the Company", () => !Research.AtCompany ? null : "still routed to the Company");
            sor.SyncShipUnlockablesServerRpc();
            yield return new WaitForSecondsRealtime(5f);
            Check("client: join sync away from the Company, the piece is still recorded", () => Record(id) != null ? null : "record deleted");
            Check("client: join sync away from the Company, the piece stays hidden", () => !Shown(piece) ? null : $"shown at {Where(piece)}");
        }
    }
}
