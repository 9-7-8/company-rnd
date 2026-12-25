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
            DebugCommands.GoToCompany();
            for (float t = 0; t < 120 && !(StartOfRound.Instance.shipHasLanded && Research.AtCompany); t += 1f) yield return new WaitForSecondsRealtime(1f);
            if (!Research.AtCompany || !StartOfRound.Instance.shipHasLanded) { Fail("wiki: land at the Company", "didn't land"); yield break; }
            yield return new WaitForSecondsRealtime(12f); // until the stations are placed
            if (!WikiSpot(out wikiSpot)) { Fail("wiki: a clear spot for pictures", "none found"); yield break; }
            Note($"wiki: pictures taken at {wikiSpot:F1}");
            yield return WikiTurret();
            yield return WikiPictures();
            yield return StorageTrip();
        }

        static object WikiNumbers()
        {
            // Everything unlocked, at its starting levels, so every project an item can start shows up
            Store.S.Gear.Clear();
            foreach (var g in Catalog.Gear) Store.S.Progress(g.Id).Unlocked = true;
            var items = StartOfRound.Instance.allItemsList.itemsList.Where(i => i != null).ToList();
            var gear = Catalog.Gear.Where(g => g.Id != "robot").Select(g => new
            {
                id = g.Id,
                name = g.Name,
                vanilla = g.Vanilla,
                requires = g.Requires,
                spawns = g.SpawnItem,
                price = g.Vanilla != null ? (int?)null : Research.Price(g, new GearProgress()),
                wait = g.Cooldown,
                battery = g.Battery,
                max_effect = g.MaxEffect,
                uses = GearUse.UsesFor(g.Id, 0),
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
                copies = x.Count(),
                x.First().minValue,
                x.First().maxValue,
                x.First().weight,
                two_handed = x.First().twoHanded,
                conductive = x.First().isConductiveMetal,
                scrap = x.First().isScrap,
                credits = x.First().creditsWorth,
                battery = x.First().requiresBattery,
                battery_seconds = x.First().batteryUsage,
            });
            var moons = StartOfRound.Instance.levels.Where(l => l != null).Select(l => new
            {
                name = l.PlanetName,
                scene = l.sceneName,
                min = l.minScrap,
                max = l.maxScrap,
                spawns = l.spawnEnemiesAndScrap,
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
                if (t == TrackId.Effect) { if (l >= 1) d["effect"] = g.DescribeLevel != null ? g.DescribeLevel(Rules.Effect(g.Id, l)) : g.Effect; }
                else if (t == TrackId.Duration) d["duration"] = g.Id == "v_shotgun" ? VanillaUpgrades.Shells(l).ToString() : g.Vanilla != null ? VanillaUpgrades.Lasts(g, l).ToString("0.######") : Research.DurationName(g, l);
                else if (t == TrackId.Yield) d["yield"] = Research.Price(g, new GearProgress { Unlocked = true, YieldLevel = l });   // the price of one
                else if (t == TrackId.Cooldown) d["cooldown"] = g.Battery > 0 ? (object)Weapons.Shots(g, l) : g.Vanilla != null ? (double)VanillaUpgrades.TimeShare(g, l) : Research.CooldownFor(g, l);
                // the pieces needed to reach this level from the one before
                int first = t == TrackId.Effect ? 1 : 0;
                if (l > first) d["cost_" + t] = Research.CopiesNeeded(g.Id, t, l - first);
            }
            if (g.Vanilla == null) d["price"] = Research.Price(g, new GearProgress { DurationLevel = l });
            return d;
        }

        static Vector3 wikiSpot;

        /// <summary>A flat, open spot on the ground at the Company, away from the ship and stations, with room for the camera
        /// on every side.</summary>
        static bool WikiSpot(out Vector3 spot)
        {
            spot = Vector3.zero;
            var sor = StartOfRound.Instance;
            int mask = sor.collidersAndRoomMaskAndDefault;
            var from = Stations.All.Count > 0 && Stations.All[0].Root != null ? Stations.All[0].Root.transform.position : sor.elevatorTransform.position;
            float best = float.MaxValue;
            for (float r = 4f; r <= 24f; r += 1f)
                for (float a = 0f; a < 360f; a += 15f)
                {
                    var at = from + Quaternion.Euler(0f, a, 0f) * Vector3.forward * r;
                    if (!Physics.Raycast(at + Vector3.up * 3f, Vector3.down, out var hit, 6f, mask, QueryTriggerInteraction.Ignore)) continue;
                    if (hit.normal.y < 0.995f || Mathf.Abs(hit.point.y - from.y) > 1.5f) continue;
                    if (Stations.All.Any(st => st.Root != null && Vector3.Distance(st.Root.transform.position, hit.point) < 3.5f)) continue;
                    if (sor.shipInnerRoomBounds != null && sor.shipInnerRoomBounds.bounds.SqrDistance(hit.point) < 9f) continue;
                    if (Physics.CheckSphere(hit.point + Vector3.up * 2.7f, 2.5f, mask, QueryTriggerInteraction.Ignore)) continue;
                    // flat all around, so nothing sinks in or hangs over an edge
                    bool flat = true;
                    for (float b = 0f; flat && b < 360f; b += 45f)
                        flat = Physics.Raycast(hit.point + Quaternion.Euler(0f, b, 0f) * Vector3.forward * 1.2f + Vector3.up, Vector3.down, out var edge, 2f, mask, QueryTriggerInteraction.Ignore) && Mathf.Abs(edge.point.y - hit.point.y) < 0.05f;
                    if (!flat) continue;
                    float d = Vector3.Distance(hit.point, from);
                    if (d < best) { best = d; spot = hit.point; }
                }
            return best < float.MaxValue;
        }

        /// <summary>The Turret SMG and Disarmed turret only showed as dark see-through outlines. This takes a
        /// picture of the turret's model after each step the mod takes, and logs its materials, to find which step does it.</summary>
        static IEnumerator WikiTurret()
        {
            var prefab = TrapItems.Prefab<Turret>();
            if (prefab == null) { Fail("wiki: turret materials", "no turret found"); yield break; }
            var log = new List<string>();
            foreach (var r in prefab.GetComponentsInChildren<Renderer>(true)) log.Add("ORIGINAL " + WikiDescribe(r));
            var mine = TrapItems.Prefab<Landmine>();
            if (mine != null) foreach (var r in mine.GetComponentsInChildren<Renderer>(true)) log.Add("LANDMINE (looks right) " + WikiDescribe(r));
            Func<Material, Material>[] steps =
            {
                m => m,                                          // the game's own materials
                m => new Material(m),                            // copied, nothing changed
                m => { var c = new Material(m); var sh = Shader.Find(c.shader.name); if (sh != null) c.shader = sh; return c; }, // copied, then the shader found by name again
            };
            for (int n = 0; n < 4; n++)
            {
                GameObject go = null; string err = null;
                try
                {
                    if (n < 3)
                    {
                        go = Stations.VisualCopy(prefab);
                        UsableItems.RemoveSeeThrough(go);
                        foreach (var r in go.GetComponentsInChildren<MeshRenderer>()) r.sharedMaterials = r.sharedMaterials.Select(m => m == null ? null : steps[n](m)).ToArray();
                    }
                    else
                    {
                        var item = StartOfRound.Instance.allItemsList.itemsList.First(x => x != null && x.itemName == TrapItems.TurretName); // what the mod makes
                        go = Object.Instantiate(item.spawnPrefab.transform.Find("Look").gameObject);
                        go.SetActive(true);
                    }
                    go.transform.position = wikiSpot;
                    foreach (var r in go.GetComponentsInChildren<MeshRenderer>()) log.Add($"STEP {n} " + WikiDescribe(r));
                }
                catch (Exception e) { err = e.GetBaseException().Message; }
                if (err != null || go == null) { Fail($"wiki: turret step {n}", err ?? "nothing made"); if (go != null) Object.Destroy(go); continue; }
                yield return null;
                var rends = go.GetComponentsInChildren<MeshRenderer>();
                if (rends.Length == 0) { Fail($"wiki: turret step {n}", "no parts"); Object.Destroy(go); continue; }
                var b = rends[0].bounds; foreach (var r in rends) b.Encapsulate(r.bounds);
                go.transform.position += Vector3.up * (wikiSpot.y - b.min.y + 0.02f);
                b.center += Vector3.up * (wikiSpot.y - b.min.y + 0.02f);
                yield return WikiPicture(Path.Combine(WikiFolder, $"turret-step-{n}.png"), b.center, 35f, Mathf.Clamp(b.extents.magnitude * 2.6f, 0.45f, 4f));
                Object.Destroy(go);
                yield return null;
            }
            File.WriteAllLines(Path.Combine(WikiFolder, "turret.txt"), log);
            Check("wiki: the turret's materials are saved", () => log.Count > 3 ? null : "not enough in the log");
        }

        static string WikiDescribe(Renderer r)
        {
            var mesh = r is SkinnedMeshRenderer sk ? sk.sharedMesh : r.GetComponent<MeshFilter>()?.sharedMesh;
            string Float(Material m, string p) => m.HasProperty(p) ? m.GetFloat(p).ToString("0.###") : "-";
            string Colour(Material m) => m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor").ToString("F2") : "-";
            return $"{r.GetType().Name} {r.name} layer={LayerMask.LayerToName(r.gameObject.layer)} on={r.enabled} active={r.gameObject.activeSelf} lights={r.renderingLayerMask} shadows={r.shadowCastingMode} mesh={mesh?.name}"
                + $" submeshes={mesh?.subMeshCount} points={mesh?.vertexCount} scale={r.transform.lossyScale:F2} materials=[" + string.Join("; ", r.sharedMaterials.Select(m => m == null ? "none"
                : $"{m.name} shader={m.shader.name} supported={m.shader.isSupported} queue={m.renderQueue} type={Float(m, "_SurfaceType")} cutoff={Float(m, "_AlphaCutoffEnable")} zwrite={Float(m, "_ZWrite")} cull={Float(m, "_CullMode")}"
                + $" stencil={Float(m, "_StencilRef")},{Float(m, "_StencilRefGBuffer")},{Float(m, "_StencilRefDepth")} id={Float(m, "_MaterialID")} colour={Colour(m)} texture={(m.HasProperty("_BaseColorMap") ? m.GetTexture("_BaseColorMap")?.name : "-")} keywords={string.Join(",", m.shaderKeywords)}"
                + $" passes off={string.Join(",", Enumerable.Range(0, m.passCount).Select(m.GetPassName).Where(p => !m.GetShaderPassEnabled(p)))}")) + "]";
        }

        /// <summary>Two pictures of each item on open ground, from opposite sides. All the kits look the same, so only the first one is taken.</summary>
        static IEnumerator WikiPictures()
        {
            var want = new List<(string page, string item)>();
            foreach (var g in Catalog.Gear.Where(g => g.Id != "robot"))
                want.Add((g.Vanilla ?? g.Name, g.Vanilla ?? (g.SpawnItem ?? (UsableItems.IsItemGear(g.Id) ? g.Name : Kits.NameFor(g)))));
            want.AddRange(Specimens.Kinds.Select(k => (k.Item, k.Item)));
            want.AddRange(new[] { UsableItems.CoreName, UsableItems.ThrusterName, BrokenRobotItem.ItemName, TrapItems.TurretName, TrapItems.MineName }.Select(n => (n, n)));
            var list = new List<string>();
            bool kitDone = false;
            int items = 0;
            int taken = 0;
            foreach (var w in want)
            {
                bool kit = w.item.EndsWith(" kit");
                if (kit && kitDone) { list.Add($"{w.page}|{w.item}|same as the first kit"); continue; }
                kitDone |= kit;
                items++;
                NetworkObject no = null; string err = null;
                try { no = UsableItems.SpawnByName(w.item, wikiSpot)?.NetworkObject; } catch (Exception e) { err = e.GetBaseException().Message; }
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
                if (w.item == "Flare Pack")
                {
                    Note($"wiki: Flare Pack's lowest point is {b.min.y - wikiSpot.y:0.000} m from the ground, its middle is {b.center:F2}, and the picture spot is {wikiSpot:F2}");
                    foreach (var r in rends) Note("wiki: Flare Pack " + WikiDescribe(r));
                }
                if (no != null && no.IsSpawned) no.Despawn(true);
                yield return new WaitForSecondsRealtime(0.3f);
            }
            File.WriteAllLines(Path.Combine(WikiFolder, "pictures.txt"), list);
            Check("wiki: pictures of every item", () => taken == items * 2 && Directory.GetFiles(WikiFolder, "*.png").Count(f => !Path.GetFileName(f).StartsWith("turret-step-")) == taken ? null
                : $"{taken} taken and {Directory.GetFiles(WikiFolder, "*.png").Length} saved, for {items} items");
        }

        /// <summary>What's in the research file right now: a crash or quitting would go back to this.</summary>
        static List<StoredItem> StoredOnDisk()
        {
            var f = Path.Combine(Application.persistentDataPath, "CompanyRnD", SaveName + ".json");
            return File.Exists(f) ? JsonConvert.DeserializeObject<SaveState>(File.ReadAllText(f)).StoredItems : new List<StoredItem>();
        }

        static string StoredNames(IEnumerable<StoredItem> l) => "[" + string.Join(", ", l.Select(x => x.Name).OrderBy(x => x)) + "]";

        static GrabbableObject Outside(string item) => Object.FindObjectsOfType<GrabbableObject>().FirstOrDefault(g => g.itemProperties != null && g.itemProperties.itemName == item && !g.isInShipRoom && g.NetworkObject != null && g.NetworkObject.IsSpawned);
        static int CountOf(string item) => Object.FindObjectsOfType<GrabbableObject>().Count(g => g.itemProperties != null && g.itemProperties.itemName == item && g.NetworkObject != null && g.NetworkObject.IsSpawned);

        /// <summary>Stored items and the game's save should always match. This starts at the Company and makes two trips back. It
        /// checks the research file where a crash, or quitting, would go back to it: after landing, and in the middle of a visit.</summary>
        static IEnumerator StorageTrip()
        {
            string a = UsableItems.CoreName, b = UsableItems.ThrusterName, all = $"[{a}, {b}]";
            var sor = StartOfRound.Instance;
            Check("storage: nothing is stored at the start", () => StoredOnDisk().Count == 0 ? null : StoredNames(StoredOnDisk()));
            foreach (var n in new[] { a, b }) UsableItems.SpawnByName(n, wikiSpot + (n == a ? Vector3.left : Vector3.right));
            yield return new WaitForSecondsRealtime(3f);
            GameNetworkManager.Instance.SaveGame(); // what quitting does
            Check("storage: saving during a visit doesn't change the list", () => StoredOnDisk().Count == 0 ? null : StoredNames(StoredOnDisk()));
            yield return LeaveMoon("the Company (storage, first visit)");
            yield return new WaitForSecondsRealtime(3f);
            Check("storage: in orbit, both items are saved", () => StoredNames(StoredOnDisk()) == all ? null : StoredNames(StoredOnDisk()));

            yield return BackToCompany();
            Check("storage: both came back once", () => CountOf(a) == 1 && CountOf(b) == 1 && Outside(a) != null && Outside(b) != null ? null : $"{CountOf(a)} and {CountOf(b)}");
            Store.Save(); // the mod saves its file often, such as when research changes
            Check("storage: a crash after landing wouldn't lose them", () => StoredNames(StoredOnDisk()) == all ? null : StoredNames(StoredOnDisk()));
            // take one into the ship, then save as if quitting
            var taken = Outside(a);
            if (taken == null) { Fail("storage: take one into the ship", "it's not there"); yield break; }
            taken.transform.SetParent(sor.elevatorTransform, true);
            taken.isInShipRoom = taken.isInElevator = true;
            GameNetworkManager.Instance.SaveGame();
            Check("storage: taking one and then quitting wouldn't lose it", () => StoredNames(StoredOnDisk()) == all ? null : StoredNames(StoredOnDisk()));
            yield return LeaveMoon("the Company (storage, second visit)");
            yield return new WaitForSecondsRealtime(3f);
            Check("storage: in orbit, only the one left behind is saved", () => StoredNames(StoredOnDisk()) == $"[{b}]" ? null : StoredNames(StoredOnDisk()));
            Check("storage: the one taken is still in the ship", () => CountOf(a) == 1 && CountOf(b) == 0 ? null : $"{CountOf(a)} of {a} and {CountOf(b)} of {b}");

            yield return BackToCompany();
            Check("storage: no lost or doubled items after the second trip", () => CountOf(a) == 1 && CountOf(b) == 1 && Outside(a) == null && Outside(b) != null ? null : $"{CountOf(a)} of {a} and {CountOf(b)} of {b}");
        }

        static IEnumerator BackToCompany()
        {
            for (float t = 0; t < 60 && !StartOfRound.Instance.inShipPhase; t += 0.5f) yield return new WaitForSecondsRealtime(0.5f);
            yield return new WaitForSecondsRealtime(4f);
            DebugCommands.GoToCompany();
            for (float t = 0; t < 120 && !(StartOfRound.Instance.shipHasLanded && Research.AtCompany); t += 1f) yield return new WaitForSecondsRealtime(1f);
            Check("storage: landed at the Company again", () => Research.AtCompany && StartOfRound.Instance.shipHasLanded ? null : "didn't land");
            yield return new WaitForSecondsRealtime(8f);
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
            var l = lamp.GetComponent<Light>(); l.enabled = true; l.range = 20f; l.spotAngle = 110f;
            // don't let it light up the fog, which washed out pictures of big items (this setting is on the game's own light component)
            foreach (var part in lamp.GetComponents<Component>())
                part?.GetType().GetProperty("affectsVolumetric")?.SetValue(part, false);
            // this brightness looks right from about 2.2 m. Light gets four times stronger at half the distance, so it's dimmed to match
            l.intensity *= Mathf.Min(1f, far / 2.2f * (far / 2.2f));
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
