using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using Object = UnityEngine.Object;

namespace CompanyRnD
{
    /// <summary>The second wiki test (--rnd-selftest --rnd-wiki-play, from tools/selftest.sh wikiplay): pictures of terminal
    /// pages and of gear being used, a Flare Pack dropped by a player, and how much scrap really spawns over several
    /// landings. It saves to CompanyRnD-wiki-play and only uses the throwaway save.</summary>
    internal static partial class SelfTest
    {
        internal static bool WikiPlay => Environment.GetCommandLineArgs().Any(a => a.Equals("--rnd-wiki-play", StringComparison.OrdinalIgnoreCase));
        static string PlayFolder => Path.Combine(BepInEx.Paths.BepInExRootPath, "CompanyRnD-wiki-play");
        static string PlayFile(string name) => Path.Combine(PlayFolder, name + ".png");

        static IEnumerator WikiPlayRun()
        {
            try { if (Directory.Exists(PlayFolder)) Directory.Delete(PlayFolder, true); Directory.CreateDirectory(PlayFolder); }
            catch (Exception e) { Fail("wiki play: folder", e.GetBaseException().Message); yield break; }
            var sor = StartOfRound.Instance;
            sor.allowLocalPlayerDeath = false;
            Store.S.DebugUnlimited = true;
            foreach (var g in Catalog.Gear) Store.S.Progress(g.Id).Unlocked = true;
            yield return TerminalPictures();

            var landed = new bool[1];
            yield return LandAt("Level1Experimentation", landed);
            if (landed[0])
            {
                CountScrap();
                Teleport(OpenGround(), inside: false);
                yield return new WaitForSecondsRealtime(1.5f);
                yield return DropFlarePack();
                foreach (var id in new[] { "flare", "sporebomb", "slimetrap", "stasis", "decoy" }) yield return PlaceAndShow(id);
                foreach (var id in new[] { "arc", "shrink", "freeze" }) yield return ShootAndShow(id);
                yield return LidarInside();
            }
            yield return TakeOff("the first moon");

            // Two visits to Dine, and to moons with each kind of building
            foreach (var scene in new[] { "Level7Dine", "Level7Offense", "Level5Rend", "Level7Dine", "Level4March", "Level2Assurance" }.Select(Scene).Where(s => s != null))
            {
                landed[0] = false;
                yield return LandAt(scene, landed);
                if (landed[0]) CountScrap();
                yield return TakeOff(scene);
            }
            File.WriteAllLines(Path.Combine(PlayFolder, "scrap.txt"), scrapLines);
            Check("wiki play: scrap was counted on at least 5 landings", () => scrapLines.Count(l => l.StartsWith("LANDING")) >= 5 ? null : $"{scrapLines.Count(l => l.StartsWith("LANDING"))}");
            sor.allowLocalPlayerDeath = true;
        }

        /// <summary>The scene for this name. Dine's scene name isn't what you'd expect from its number, so it's found by its planet name.</summary>
        static string Scene(string name)
        {
            var levels = StartOfRound.Instance.levels.Where(l => l != null).ToList();
            var l0 = name == "Level7Dine" ? levels.FirstOrDefault(l => l.PlanetName != null && l.PlanetName.Contains("Dine")) : levels.FirstOrDefault(l => l.sceneName == name);
            if (l0 == null) Fail($"wiki play: find {name}", "no moon with that name");
            return l0?.sceneName;
        }

        // ------------------------------------------------------------ landing

        static IEnumerator LandAt(string scene, bool[] ok)
        {
            var sor = StartOfRound.Instance;
            for (float t = 0; t < 60 && UnityEngine.SceneManagement.SceneManager.sceneCount > 1; t += 0.5f) yield return new WaitForSecondsRealtime(0.5f);
            NeverFired();
            int moon = Array.FindIndex(sor.levels, l => l != null && l.sceneName == scene);
            if (moon < 0) { Fail($"wiki play: land on {scene}", "there's no such moon"); yield break; }
            if (sor.currentLevelID != moon)
            {
                var term = Object.FindObjectOfType<Terminal>();
                sor.ChangeLevelServerRpc(moon, term != null ? term.groupCredits : 0);
                yield return new WaitForSecondsRealtime(2f);
                for (float t = 0; t < 30 && sor.travellingToNewLevel; t += 0.5f) yield return new WaitForSecondsRealtime(0.5f);
                yield return new WaitForSecondsRealtime(4f);
            }
            sor.currentLevel.currentWeather = LevelWeatherType.None;
            sor.StartGameServerRpc();
            for (float t = 0; t < 120 && !(sor.shipHasLanded && RoundManager.Instance.dungeonCompletedGenerating); t += 1f) yield return new WaitForSecondsRealtime(1f);
            ok[0] = sor.shipHasLanded && RoundManager.Instance.dungeonCompletedGenerating;
            Check($"wiki play: land on {scene}", () => ok[0] ? null : $"landed={sor.shipHasLanded} building={RoundManager.Instance.dungeonCompletedGenerating}");
            if (ok[0]) yield return new WaitForSecondsRealtime(14f); // scrap values are sent about 11 s after it spawns
        }

        static IEnumerator TakeOff(string where)
        {
            NeverFired();
            if (StartOfRound.Instance.inShipPhase) yield break;
            Teleport(StartOfRound.Instance.playerSpawnPositions[0].position, inside: false);
            P.isInElevator = true; P.isInHangarShipRoom = true;
            yield return new WaitForSecondsRealtime(1f);
            yield return LeaveMoon(where);
        }

        /// <summary>The trips take more days than a quota allows, so the deadline is kept far away.</summary>
        static void NeverFired()
        {
            var time = TimeOfDay.Instance;
            time.timeUntilDeadline = time.totalTime * time.quotaVariables.deadlineDaysAmount;
            time.UpdateProfitQuotaCurrentTime();
        }

        // ------------------------------------------------------------ scrap

        static readonly List<string> scrapLines = new List<string>();

        /// <summary>Writes down what scrap has just spawned. Things that aren't from the normal list are marked "other",
        /// because the game places them separately (like the Apparatus). Broken robots can be normal or the extra one.</summary>
        static void CountScrap()
        {
            var rm = RoundManager.Instance; var level = rm.currentLevel;
            var normal = new HashSet<string>(level.spawnableScrap.Where(s => s?.spawnableItem != null && s.rarity > 0).Select(s => s.spawnableItem.itemName));
            var found = Object.FindObjectsOfType<GrabbableObject>().Where(g => g.itemProperties != null && g.itemProperties.isScrap && !g.isInShipRoom && !g.isInElevator
                && g.NetworkObject != null && g.NetworkObject.IsSpawned).ToList();
            var list = found.Where(g => normal.Contains(g.itemProperties.itemName)).ToList();
            scrapLines.Add($"LANDING|{level.PlanetName}|{level.sceneName}|building={rm.currentDungeonType}|min={level.minScrap}|max={level.maxScrap}|multiplier={rm.scrapAmountMultiplier}"
                + $"|single={rm.increasedScrapSpawnRateIndex}|seed={StartOfRound.Instance.randomMapSeed}|normal={list.Count}|other={found.Count - list.Count}"
                + $"|robots={found.Count(g => g.itemProperties == BrokenRobotItem.Item)}|inside={list.Count(g => g.transform.position.y < -80f)}");
            foreach (var x in found.GroupBy(g => g.itemProperties.itemName).OrderBy(x => x.Key)) scrapLines.Add($"  {x.Key}|{x.Count()}|{(normal.Contains(x.Key) ? "normal" : "other")}");
            Note(scrapLines.Last(l => l.StartsWith("LANDING")));
        }

        // ------------------------------------------------------------ pictures

        /// <summary>The terminal's pages, typed as a player would.</summary>
        static IEnumerator TerminalPictures()
        {
            var term = Object.FindObjectOfType<Terminal>();
            if (term == null) { Fail("wiki play: terminal", "none"); yield break; }
            term.groupCredits = 5000;
            string opened = null;
            try { term.BeginUsingTerminal(); } catch (Exception e) { opened = e.GetBaseException().Message; }
            if (opened != null) { Fail("wiki play: open the terminal", opened); yield break; }
            yield return new WaitForSecondsRealtime(2f);
            foreach (var (file, text) in new[] { ("terminal-rnd", "rnd"), ("terminal-store", "crd store"), ("terminal-unlocked", "rnd unlocked"), ("terminal-collection", "rnd collection") })
            {
                string err = null; TerminalNode node = null;
                try
                {
                    term.modifyingText = true; // so the game doesn't react to the text changing
                    term.screenText.text = "\n" + text;
                    term.textAdded = text.Length;
                    node = term.ParsePlayerSentence();
                    if (node != null) term.LoadNewNode(node);
                }
                catch (Exception e) { err = e.GetBaseException().Message; }
                if (err != null || node == null) { Fail($"wiki play: {text}", err ?? "nothing came up"); continue; }
                yield return new WaitForSecondsRealtime(1.5f);
                var screen = term.terminalUIScreen.transform;
                yield return PlainPicture(PlayFile(file), screen.position - screen.forward * 0.75f, screen.position);
            }
            string closed = null;
            try { term.QuitTerminal(); } catch (Exception e) { closed = e.GetBaseException().Message; }
            if (closed != null) Note("wiki play: closing the terminal: " + closed);
            yield return new WaitForSecondsRealtime(1.5f);
        }

        /// <summary>A picture without a lamp, from one place to another (for screens).</summary>
        static IEnumerator PlainPicture(string path, Vector3 from, Vector3 to)
        {
            var rt = new RenderTexture(1200, 900, 24);
            var go = new GameObject("RnDWikiPicture");
            var cam = go.AddComponent<Camera>();
            cam.CopyFrom(P.gameplayCamera); cam.targetTexture = rt; cam.fieldOfView = 55f; cam.nearClipPlane = 0.02f;
            go.transform.position = from; go.transform.rotation = Quaternion.LookRotation(to - from);
            for (float end = Time.realtimeSinceStartup + 1.2f; Time.realtimeSinceStartup < end;) yield return new WaitForEndOfFrame();
            var was = RenderTexture.active; RenderTexture.active = rt;
            var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); tex.Apply();
            RenderTexture.active = was;
            try { File.WriteAllBytes(path, tex.EncodeToPNG()); } catch (Exception e) { Fail("wiki play: " + Path.GetFileName(path), e.Message); }
            Object.Destroy(tex); cam.targetTexture = null; Object.Destroy(go); Object.Destroy(rt);
        }

        /// <summary>A player picks up a Flare Pack and drops it. Spawned ones were buried, but the game adds 4 cm for dropped ones.</summary>
        static IEnumerator DropFlarePack()
        {
            var it = UsableItems.SpawnByName("Flare Pack", P.transform.position + P.transform.forward * 1.2f);
            if (it == null) { Fail("wiki play: Flare Pack", "couldn't make one"); yield break; }
            yield return new WaitForSecondsRealtime(2f);
            Note("wiki play: spawned Flare Pack: " + GroundGap(it));
            Check("wiki play: a spawned Flare Pack can be seen", () => Gap(it) is float g0 && g0 > -0.015f && g0 < 0.06f ? null : GroundGap(it));
            yield return Runner.GrabReturned(P, it.NetworkObjectId);
            for (float t = 0; t < 5 && P.currentlyHeldObjectServer != it; t += 0.25f) yield return new WaitForSecondsRealtime(0.25f);
            if (P.currentlyHeldObjectServer != it) { Fail("wiki play: pick up the Flare Pack", "couldn't"); Despawn(it); yield break; }
            yield return new WaitForSecondsRealtime(1f);
            P.DiscardHeldObject();
            yield return new WaitForSecondsRealtime(2.5f);
            Note("wiki play: dropped Flare Pack: " + GroundGap(it));
            var b = Box(it.gameObject);
            if (b != null)
            {
                yield return WikiPicture(PlayFile("flare-pack-dropped-a"), b.Value.center, 35f, 0.6f);
                yield return WikiPicture(PlayFile("flare-pack-dropped-b"), b.Value.center, 215f, 0.6f);
            }
            Check("wiki play: a dropped Flare Pack can be seen", () => b == null ? "it's invisible" : Gap(it) is float g && g > -0.015f ? null : GroundGap(it));
            Despawn(it);
        }

        static Bounds? Box(GameObject go)
        {
            var rends = go.GetComponentsInChildren<MeshRenderer>().Where(r => r.enabled && r.gameObject.activeInHierarchy && LayerMask.LayerToName(r.gameObject.layer) != "ScanNode").ToList();
            if (rends.Count == 0) return null;
            var b = rends[0].bounds; foreach (var r in rends) b.Encapsulate(r.bounds);
            return b;
        }

        /// <summary>How far its lowest point is above the ground (negative: below it).</summary>
        static float? Gap(GrabbableObject it)
        {
            var b = it != null ? Box(it.gameObject) : null;
            return b != null && Physics.Raycast(b.Value.center + Vector3.up * 0.5f, Vector3.down, out var hit, 4f, StartOfRound.Instance.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore)
                ? b.Value.min.y - hit.point.y : (float?)null;
        }
        static string GroundGap(GrabbableObject it) => Gap(it) is float g ? $"its lowest point is {g * 100f:0.0} cm from the ground" : "no ground found";
        static void Despawn(GrabbableObject it) { if (it != null && it.NetworkObject != null && it.NetworkObject.IsSpawned) it.NetworkObject.Despawn(true); }

        /// <summary>Uses something that stays where it's put, and takes a picture of it. The player moves away first.</summary>
        static IEnumerator PlaceAndShow(string id)
        {
            P.gameplayCamera.transform.localEulerAngles = Vector3.zero;
            var at = P.transform.position;
            var it = SpawnGear(id);
            if (it == null) { Fail($"wiki play: {id}", "didn't spawn"); yield break; }
            int errs = errors.Count; string threw = null;
            try { GearUse.Use(it); } catch (Exception e) { threw = e.GetBaseException().Message; }
            yield return new WaitForSecondsRealtime(2.5f);
            if (threw != null || errors.Count > errs) { Fail($"wiki play: use {id}", threw ?? errors[errs]); Drop(it); yield break; }
            // it's somewhere between the player and 2 m ahead; the picture shows all of that
            var middle = at + P.transform.forward * 0.8f + Vector3.up * 0.4f;
            float far = id == "sporebomb" ? 9f : 4f;
            Teleport(at - P.transform.forward * 5f, inside: false);
            yield return WikiPicture(PlayFile("use-" + id), middle, P.transform.eulerAngles.y + 60f, far);
            Pass($"wiki play: use {id}", "");
            Drop(it);
            // somewhere new for the next one, so they don't overlap
            var next = at + P.transform.right * 9f;
            Teleport(NavMesh.SamplePosition(next, out var hit, 6f, NavMesh.AllAreas) ? hit.position : at, inside: false);
            yield return new WaitForSecondsRealtime(1f);
        }

        /// <summary>Shoots a Hoarding bug and takes a picture of it: frozen, shrunk (beside a normal one) or stunned.</summary>
        static IEnumerator ShootAndShow(string id)
        {
            var ahead = P.transform.position + P.transform.forward * 4f;
            if (NavMesh.SamplePosition(ahead, out var hit, 4f, NavMesh.AllAreas)) ahead = hit.position;
            var bug = SpawnBug(ahead, P.transform.eulerAngles.y + 180f);
            if (bug == null) { Fail($"wiki play: {id}", "couldn't make a Hoarding bug"); yield break; }
            yield return new WaitForSecondsRealtime(1.5f);
            var it = SpawnGear(id);
            if (it == null) { Fail($"wiki play: {id}", "didn't spawn"); Kill(bug); yield break; }
            float scale = bug.transform.localScale.x;
            bool done = false;
            for (int n = 0; n < (id == "freeze" ? 14 : 3) && !done; n++)
            {
                if (bug == null || bug.isEnemyDead) break;
                LookAt(bug.transform.position);
                yield return new WaitForSecondsRealtime(0.2f);
                it.NextUse = 0f;
                if (it.insertedBattery != null) it.insertedBattery.charge = 1f;
                string threw = null;
                try { GearUse.Use(it); } catch (Exception e) { threw = e.GetBaseException().Message; }
                if (threw != null) { Fail($"wiki play: {id}", "threw " + threw); break; }
                yield return new WaitForSecondsRealtime(0.8f);
                done = bug != null && (id == "freeze" ? FreezeRay.IsFrozen(bug) : id == "shrink" ? bug.transform.localScale.x < scale - 0.01f : bug.stunNormalizedTimer > 0f || bug.isEnemyDead);
            }
            Check($"wiki play: {id} works on a Hoarding bug", () => done ? null : State(bug));
            if (done && bug != null)
            {
                EnemyAI normal = null;
                if (id == "shrink") { normal = SpawnBug(bug.transform.position + P.transform.right * 1.2f, P.transform.eulerAngles.y + 180f); yield return new WaitForSecondsRealtime(0.6f); }
                yield return WikiPicture(PlayFile("enemy-" + id), bug.transform.position + Vector3.up * 0.5f, P.transform.eulerAngles.y + 160f, 2.8f);
                Kill(normal);
            }
            Drop(it); Kill(bug);
            yield return new WaitForSecondsRealtime(1f);
        }

        static IEnumerator LidarInside()
        {
            var node = RoundManager.Instance.insideAINodes?.FirstOrDefault(n => n != null);
            if (node == null) { Fail("wiki play: LIDAR inside", "no inside nodes"); yield break; }
            Teleport(node.transform.position, inside: true);
            yield return new WaitForSecondsRealtime(2f);
            P.gameplayCamera.transform.localEulerAngles = Vector3.zero;
            var it = SpawnGear("lidar");
            if (it == null) { Fail("wiki play: LIDAR inside", "didn't spawn"); yield break; }
            GearUse.Use(it);
            yield return new WaitForSecondsRealtime(1.2f);
            ScreenCapture.CaptureScreenshot(PlayFile("use-lidar"));
            yield return new WaitForSecondsRealtime(1f);
            Drop(it);
        }
    }
}
