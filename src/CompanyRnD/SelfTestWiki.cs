using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Unity.Netcode;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CompanyRnD
{
    /// <summary>The wiki test (--rnd-selftest --rnd-wiki, from tools/selftest.sh wiki): takes pictures of every item, and
    /// writes down the game's own numbers (levels, prices, accepted items, item details and each moon's scrap) for
    /// tools/wiki_game_check.py to compare with the wiki. It only uses the throwaway save.</summary>
    internal static partial class SelfTest
    {
        internal static bool WikiOnly => Environment.GetCommandLineArgs().Any(a => a.Equals("--rnd-wiki", StringComparison.OrdinalIgnoreCase));
        static string WikiFolder => Path.Combine(BepInEx.Paths.BepInExRootPath, "CompanyRnD-wiki");

        static IEnumerator WikiRun()
        {
            try { if (Directory.Exists(WikiFolder)) Directory.Delete(WikiFolder, true); Directory.CreateDirectory(WikiFolder); }
            catch (Exception e) { Fail("wiki: folder", e.GetBaseException().Message); yield break; }
            Check("wiki: the game's numbers are saved", () =>
            {
                var before = Store.ToJson();
                object data;
                try { data = WikiNumbers(); }
                finally { Store.FromJson(before); }
                File.WriteAllText(Path.Combine(WikiFolder, "game.json"), JsonConvert.SerializeObject(data, Formatting.Indented));
                return Store.ToJson() == before ? null : "the research changed";
            });
            yield return WikiPictures();
        }

        static object WikiNumbers()
        {
            // Everything unlocked, at its starting levels, so every project an item can start shows up
            Store.S.Gear.Clear();
            foreach (var g in Catalog.Gear) Store.S.Progress(g.Id).Unlocked = true;
            var items = StartOfRound.Instance.allItemsList.itemsList.Where(i => i != null).ToList();
            var gear = Catalog.Gear.Where(g => g.Id != "robot").Select(g => new
            {
                id = g.Id, name = g.Name, vanilla = g.Vanilla, requires = g.Requires, spawns = g.SpawnItem, extra = g.SpawnExtraCount,
                price = g.Vanilla != null ? (int?)null : Research.Price(g, new GearProgress()),
                wait = g.Cooldown, battery = g.Battery, max_effect = g.MaxEffect, uses = GearUse.UsesFor(g.Id, 0),
                tracks = Catalog.AllTracks(g).Where(t => Catalog.Has(g, t)).ToArray(),
                levels = Enumerable.Range(0, 12).ToDictionary(l => l, l => WikiLevel(g, l)),
            }).ToList();
            var accepts = items.GroupBy(i => i.itemName).ToDictionary(x => x.Key, x => new
            {
                scrap = x.First().isScrap,
                bench = WikiBenchTakes(x.First()), // the bench's own rule
                names = Catalog.GearFedBy(x.Key).Select(g => g.Id).Distinct().ToArray(),
                options = Runner.Options(x.Key).Select(o => o.g.Id + ":" + o.track).ToArray(),
            });
            var details = items.GroupBy(i => i.itemName).ToDictionary(x => x.Key, x => new
            {
                copies = x.Count(), x.First().minValue, x.First().maxValue, x.First().weight, two_handed = x.First().twoHanded,
                conductive = x.First().isConductiveMetal, scrap = x.First().isScrap, credits = x.First().creditsWorth, battery = x.First().requiresBattery,
                battery_seconds = x.First().batteryUsage,
            });
            var moons = StartOfRound.Instance.levels.Where(l => l != null).Select(l => new
            {
                name = l.PlanetName, scene = l.sceneName, min = l.minScrap, max = l.maxScrap, spawns = l.spawnEnemiesAndScrap,
                scrap = (l.spawnableScrap ?? new List<SpawnableItemWithRarity>()).Where(s => s?.spawnableItem != null).Select(s => new { item = s.spawnableItem.itemName, rarity = s.rarity }).ToArray(),
                buildings = (l.dungeonFlowTypes ?? new IntWithRarity[0]).Where(d => d != null).Select(d => new { type = d.id, rarity = d.rarity }).ToArray(),
            }).ToList();
            return new { version = Plugin.Version, game = Application.version, net_version = GameNetworkManager.Instance.gameVersionNum, amount_multiplier = RoundManager.Instance.scrapAmountMultiplier, gear, accepts, details, moons };
        }

        /// <summary>Would a bench take this item? It asks the same function the bench uses, about the item's prefab.</summary>
        static bool WikiBenchTakes(Item i)
        {
            var g = i.spawnPrefab != null ? i.spawnPrefab.GetComponent<GrabbableObject>() : null;
            return g != null && g.itemProperties != null && Runner.Researchable(g);
        }

        /// <summary>What the mod says at a level, using the same functions its menus and gear use.</summary>
        static Dictionary<string, object> WikiLevel(GearDef g, int l)
        {
            var d = new Dictionary<string, object>();
            foreach (var t in Catalog.AllTracks(g))
            {
                if (t == "effect") { if (l >= 1) d["effect"] = g.DescribeLevel != null ? g.DescribeLevel(Rules.Effect(g.Id, l)) : g.Effect; }
                else if (t == "duration") d["duration"] = g.Id == "v_shotgun" ? VanillaUpgrades.Shells(l).ToString() : g.Vanilla != null ? VanillaUpgrades.Lasts(g, l).ToString("0.######") : Research.DurationName(g, l);
                else if (t == "yield") d["yield"] = Research.AtATime(g, new GearProgress { YieldLevel = l });
                else if (t == "cooldown") d["cooldown"] = g.Battery > 0 ? (object)Weapons.Shots(g, l) : g.Vanilla != null ? (double)VanillaUpgrades.TimeShare(g, l) : Research.CooldownFor(g, l);
                // the pieces needed to reach this level from the one before
                int first = t == "effect" ? 1 : 0;
                if (l > first) d["cost_" + t] = Research.CopiesNeeded(g.Id, t, l - first);
            }
            if (g.Vanilla == null) d["price"] = Research.Price(g, new GearProgress { DurationLevel = l });
            return d;
        }

        /// <summary>Two pictures of each item on the ship's floor, from opposite sides.</summary>
        static IEnumerator WikiPictures()
        {
            var want = new List<(string page, string item)>();
            foreach (var g in Catalog.Gear.Where(g => g.Id != "robot"))
                want.Add((g.Vanilla ?? g.Name, g.Vanilla ?? (g.SpawnItem ?? (UsableItems.IsItemGear(g.Id) ? g.Name : Kits.NameFor(g)))));
            want.AddRange(Specimens.Kinds.Select(k => (k.Item, k.Item)));
            want.AddRange(new[] { UsableItems.CoreName, UsableItems.ThrusterName, BrokenRobotItem.ItemName, TrapItems.TurretName, TrapItems.MineName }.Select(n => (n, n)));
            var me = StartOfRound.Instance.localPlayerController;
            var list = new List<string>();
            int taken = 0;
            foreach (var w in want)
            {
                List<NetworkObject> got = null; string err = null;
                try { got = DebugCommands.SpawnInShip(w.item, 1, quiet: true); } catch (Exception e) { err = e.GetBaseException().Message; }
                var no = got?.FirstOrDefault();
                if (no == null) { Fail($"wiki picture: {w.page}", err ?? $"couldn't make {w.item}"); continue; }
                yield return new WaitForSecondsRealtime(2f);
                if (no == null) { Fail($"wiki picture: {w.page}", "it disappeared"); continue; }
                var rends = no.GetComponentsInChildren<Renderer>().Where(r => r.enabled && r.gameObject.activeInHierarchy && (r is MeshRenderer || r is SkinnedMeshRenderer)
                    && r.gameObject.layer != 22).ToList(); // layer 22: scan nodes and other unseen things
                if (rends.Count == 0) { Fail($"wiki picture: {w.page}", "it's invisible"); no.Despawn(true); continue; }
                var b = rends[0].bounds; foreach (var r in rends) b.Encapsulate(r.bounds);
                float far = Mathf.Clamp(b.extents.magnitude * 2.6f, 0.45f, 3f);
                foreach (var (tag, turn) in new[] { ("a", 35f), ("b", 215f) })
                {
                    var file = string.Concat(w.page.Select(c => char.IsLetterOrDigit(c) ? c : '-')) + "-" + tag + ".png";
                    yield return WikiPicture(Path.Combine(WikiFolder, file), b.center, turn, far);
                    taken++;
                }
                list.Add($"{w.page}|{w.item}|{b.size.x:0.00},{b.size.y:0.00},{b.size.z:0.00}");
                if (no != null && no.IsSpawned) no.Despawn(true);
                yield return new WaitForSecondsRealtime(0.3f);
            }
            File.WriteAllLines(Path.Combine(WikiFolder, "pictures.txt"), list);
            Check("wiki: pictures of every item", () => taken == want.Count * 2 && Directory.GetFiles(WikiFolder, "*.png").Length == taken ? null
                : $"{taken} taken and {Directory.GetFiles(WikiFolder, "*.png").Length} saved, for {want.Count} items");
        }

        /// <summary>A picture from outside, with a lamp. The camera waits so the game can get the brightness right.</summary>
        static IEnumerator WikiPicture(string path, Vector3 at, float turn, float far)
        {
            var player = StartOfRound.Instance.localPlayerController;
            var rt = new RenderTexture(1200, 900, 24);
            var go = new GameObject("RnDWikiPicture");
            var cam = go.AddComponent<Camera>();
            cam.CopyFrom(player.gameplayCamera); cam.targetTexture = rt; cam.fieldOfView = 45f; cam.nearClipPlane = 0.02f;
            // a copy of the game's own helmet light, so it works with the game's lighting
            var lamp = Object.Instantiate(player.allHelmetLights[0].gameObject, go.transform, false);
            lamp.transform.localPosition = new Vector3(0.1f, 0.15f, 0f); lamp.transform.localRotation = Quaternion.identity; lamp.SetActive(true);
            var l = lamp.GetComponent<Light>(); l.enabled = true; l.range = 12f; l.spotAngle = 110f;
            var offset = (Quaternion.Euler(0f, turn, 0f) * Vector3.forward + Vector3.up * 0.75f).normalized * far;
            for (float end = Time.realtimeSinceStartup + 1.2f; Time.realtimeSinceStartup < end;)
            {
                go.transform.position = at + offset;
                go.transform.rotation = Quaternion.LookRotation(-offset);
                yield return new WaitForEndOfFrame();
            }
            var was = RenderTexture.active; RenderTexture.active = rt;
            var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); tex.Apply();
            RenderTexture.active = was;
            try { File.WriteAllBytes(path, tex.EncodeToPNG()); } catch (Exception e) { Fail("wiki picture " + Path.GetFileName(path), e.Message); }
            Object.Destroy(tex); cam.targetTexture = null; Object.Destroy(go); Object.Destroy(rt);
        }
    }
}
