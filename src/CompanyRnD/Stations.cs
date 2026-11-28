using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>One robot + bench per research robot, placed at the Company. Local objects on every client,
    /// positioned from the shared save data (so no network prefabs are needed).</summary>
    internal static class Stations
    {
        public const float Spacing = 1.15f; // side by side: 0.66 m bench, ~1 m wide robot
        static AssetBundle bundle;
        public static AssetBundle Bundle => bundle;
        static GameObject stationPrefab;
        static Material fallbackMat;

        internal class Station
        {
            public GameObject Root;
            public Animator Anim;
            public Collider BenchCol;
            public Transform ScrapSpot;
            public GameObject ScrapVisual;
            public string ScrapVisualItem;
            public string Palette;
            public string State;      // current looping animation
            public float OneShotUntil; // a one-shot animation (Wave, Celebrate) is playing until then
            public float NextTry;     // when to retry finding a default spot
            public bool ScrapVisualPainted;
            public GameObject ReadyVisual;  // a package on the bench: gear this robot made, ready to take
            public Transform Head;     // head bone, turned toward a nearby player after the animation
            public Quaternion Look = Quaternion.identity; // current extra head turn (smoothed)
            public Vector3 FaceLocal = Vector3.forward;   // the face direction in the head bone's own axes
        }
        public static readonly List<Station> All = new List<Station>();

        public static void LoadBundle(string pluginDir)
        {
            var path = Path.Combine(pluginDir, "companyrnd");
            if (!File.Exists(path)) { Plugin.Log.LogWarning($"No asset bundle at {path}; using placeholder boxes."); return; }
            bundle = AssetBundle.LoadFromFile(path);
            stationPrefab = bundle?.LoadAsset<GameObject>("CompanyRnD_Station");
            PaintShop.Load(bundle);
            Plugin.Log.LogInfo($"Asset bundle loaded: station={(stationPrefab != null)}, {PaintShop.All.Count} robot colours");
        }

        /// <summary>All colour names, alphabetical.</summary>
        public static IEnumerable<string> PaletteNames => PaintShop.All.Select(p => p.name).OrderBy(k => k);
        /// <summary>Newest colours first (the list is stored oldest first).</summary>
        public static IEnumerable<string> PalettesNewestFirst => PaintShop.All.Select(p => p.name).Reverse();

        public static Vector3? ScrapSpot(int robot) =>
            robot >= 0 && robot < All.Count && All[robot].ScrapSpot != null ? All[robot].ScrapSpot.position : (Vector3?)null;

        public static void Clear()
        {
            PaintShop.ReleaseAll();
            foreach (var s in All) if (s.Root != null) Object.Destroy(s.Root);
            All.Clear();
        }

        /// <summary>Keep one station per robot, in sync with the save data.</summary>
        public static void Sync()
        {
            var robots = Store.S.Robots;
            while (All.Count > robots.Count) { Object.Destroy(All[All.Count - 1].Root); All.RemoveAt(All.Count - 1); }
            bool placedOne = false; // place at most one new station per frame, so each sees the ones before it
            for (int i = 0; i < robots.Count; i++)
            {
                if (i >= All.Count) All.Add(Spawn(i));
                var st = All[i]; var r = robots[i];
                if (r.Placed && !Mover.IsMoving(i))
                {
                    st.Root.transform.position = new Vector3(r.X, r.Y, r.Z);
                    st.Root.transform.rotation = Quaternion.Euler(0, r.Yaw, 0);
                    if (!st.Root.activeSelf) st.Root.SetActive(true);
                }
                else if (!r.Placed && !st.Root.activeSelf && !placedOne && Time.time >= st.NextTry)
                {
                    st.NextTry = Time.time + 0.5f;
                    var spot = DefaultSpot(i);
                    if (spot != null)
                    {
                        placedOne = true;
                        st.Root.transform.SetPositionAndRotation(spot.Value.pos, Quaternion.Euler(0, spot.Value.yaw, 0));
                        st.Root.SetActive(true);
                        Plugin.Log.LogInfo($"Station {i} ({r.Palette}) placed at {spot.Value.pos}");
                        // the host remembers it, so next time it's there from the start of the landing
                        if (Net.IsHost)
                        {
                            r.Placed = true; r.X = spot.Value.pos.x; r.Y = spot.Value.pos.y; r.Z = spot.Value.pos.z; r.Yaw = spot.Value.yaw;
                            Store.Save(); Net.BroadcastState();
                        }
                    }
                }
                if (!st.Root.activeSelf) continue;
                if (st.Palette != r.Palette) ApplyPalette(st, r.Palette);
                UpdateScrapVisual(st, r);
                UpdateReadyVisual(st, r);
                UpdateAnim(st, r);
            }
        }

        static bool shadersFixed;
        /// <summary>The shader packed in our bundle can come out pink or invisible; swap in the game's own copy by
        /// name. Runs as soon as the game starts (and before any colour is painted), not only when stations appear,
        /// so broken robots spawned in orbit look right too. Only counts as done once the game's shader is found.</summary>
        public static void FixShaders()
        {
            if (shadersFixed || bundle == null) return;
            var mats = bundle.LoadAllAssets<Material>();
            if (mats.Length == 0 || Shader.Find(mats[0].shader.name) == null) return; // game shader not loaded yet: try later
            shadersFixed = true;
            foreach (var m in mats)
            {
                var before = m.shader;
                var game = Shader.Find(before.name);
                if (game != null) m.shader = game;
                Plugin.Log.LogInfo($"Material {m.name}: shader '{before.name}' (supported={before.isSupported}) -> game copy found={game != null}, supported={m.shader.isSupported}");
            }
            PaintShop.FixPaintedShaders(); // colours painted before this point copied the old shader
            UsableItems.FixTintedShaders();  // and so did tinted gear and specimen models
        }

        public static string Describe(int i)
        {
            if (i < 0 || i >= All.Count) return "no station";
            var st = All[i];
            var rs = st.Root.GetComponentsInChildren<Renderer>(true);
            return $"at {st.Root.transform.position}, active={st.Root.activeInHierarchy}, layer={LayerMask.LayerToName(st.Root.layer)}, renderers={rs.Length} " +
                   string.Join("; ", rs.Take(3).Select(r => $"{r.GetType().Name} enabled={r.enabled} visible={r.isVisible} mat={(r.sharedMaterial ? r.sharedMaterial.shader.name : "none")}"));
        }

        static Station Spawn(int index)
        {
            var st = new Station();
            if (stationPrefab != null)
            {
                FixShaders();
                st.Root = Object.Instantiate(stationPrefab);
                st.Anim = st.Root.GetComponentInChildren<Animator>();
                st.BenchCol = st.Root.transform.Find("Bench")?.GetComponent<Collider>();
                st.ScrapSpot = st.Root.transform.Find("Bench/ScrapSpot");
                st.Head = st.Root.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "Head");
                // the prefab is saved in the idle pose, facing +Z: remember which way the face points in head space
                if (st.Head != null) st.FaceLocal = Quaternion.Inverse(st.Head.rotation * Quaternion.Inverse(st.Root.transform.rotation)) * Vector3.forward;
            }
            else st.Root = Placeholder(out st.BenchCol, out st.ScrapSpot);
            st.Root.name = $"CompanyRnD.Station{index}";
            Object.DontDestroyOnLoad(st.Root); // we destroy it ourselves when leaving the Company
            // the bench is on the game's floor layer, so items dropped or returned onto it rest on it
            int room = LayerMask.NameToLayer("Room");
            if (room >= 0)
            {
                foreach (var mc in st.Root.GetComponentsInChildren<MeshCollider>(true)) mc.gameObject.layer = room;
                if (stationPrefab == null && st.BenchCol != null) st.BenchCol.gameObject.layer = room; // placeholder box
            }
            st.Root.SetActive(false); // shown once it has a place
            return st;
        }

        static GameObject Placeholder(out Collider col, out Transform spot)
        {
            var root = new GameObject();
            var desk = Object.FindObjectOfType<DepositItemsDesk>();
            fallbackMat = fallbackMat ?? desk?.GetComponentInChildren<MeshRenderer>()?.sharedMaterial;
            var table = GameObject.CreatePrimitive(PrimitiveType.Cube);
            table.name = "Bench"; table.transform.SetParent(root.transform, false);
            table.transform.localScale = new Vector3(0.66f, 1.0f, 1.1f); table.transform.localPosition = new Vector3(0, 0.5f, 0.9f);
            col = table.GetComponent<Collider>();
            var robot = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            robot.transform.SetParent(root.transform, false);
            robot.transform.localScale = new Vector3(0.5f, 0.8f, 0.5f); robot.transform.localPosition = new Vector3(0, 0.8f, 0);
            Object.Destroy(robot.GetComponent<Collider>());
            spot = new GameObject("ScrapSpot").transform; spot.SetParent(root.transform, false); spot.localPosition = new Vector3(0, 1.02f, 0.9f);
            if (fallbackMat != null) foreach (var mr in root.GetComponentsInChildren<MeshRenderer>()) mr.sharedMaterial = fallbackMat;
            return root;
        }

        /// <summary>Where a station that has never been placed should stand, or null if that can't be worked out yet.
        /// First choice: the floor next to the selling desk, on the side players walk in from (the user, 2026-11-27).
        /// Second: the ground in front of the ship door, once the ship has landed (the ship moves while landing).</summary>
        static (Vector3 pos, float yaw)? DefaultSpot(int index)
        {
            // later stations join the row of one that's already placed: same facing, dead straight
            var robots = Store.S.Robots;
            int anchor = Enumerable.Range(0, robots.Count).Where(j => j != index && robots[j].Placed).DefaultIfEmpty(-1).First();
            if (anchor >= 0) return NextInRow(new Vector3(robots[anchor].X, robots[anchor].Y, robots[anchor].Z), robots[anchor].Yaw, index);
            // the Company is the same map in every save: reuse the spot worked out before, so even a new save's
            // first robot is there during the landing instead of after touchdown
            var known = KnownSpot.Get();
            if (known != null) return known;
            var near = NearDesk(index);
            if (near != null) { KnownSpot.Set(near.Value); return near; }
            var sor = StartOfRound.Instance;
            if (sor == null || !sor.shipHasLanded) return null;
            var door = DoorSpot(index);
            if (door != null) KnownSpot.Set(door.Value);
            return door;
        }

        /// <summary>The first station's default spot at the Company, remembered across saves in the config folder.</summary>
        static class KnownSpot
        {
            static string FilePath => Path.Combine(BepInEx.Paths.ConfigPath, $"CompanyRnD.spot.v{Store.CurrentPlaceVersion}.json");
            static float[] cached;
            public static (Vector3 pos, float yaw)? Get()
            {
                try
                {
                    if (cached == null && File.Exists(FilePath))
                        cached = Newtonsoft.Json.JsonConvert.DeserializeObject<float[]>(File.ReadAllText(FilePath));
                }
                catch { cached = null; }
                return cached != null && cached.Length == 4 ? (new Vector3(cached[0], cached[1], cached[2]), cached[3]) : ((Vector3, float)?)null;
            }
            public static void Set((Vector3 pos, float yaw) s)
            {
                cached = new[] { s.pos.x, s.pos.y, s.pos.z, s.yaw };
                try { File.WriteAllText(FilePath, Newtonsoft.Json.JsonConvert.SerializeObject(cached)); } catch { }
            }
        }

        /// <summary>Solid, upward-facing ground under a point: not the ship, not helper volumes. Highest first,
        /// unless 'below' is given, in which case only hits under that height count.</summary>
        static RaycastHit? Ground(Vector3 at, float fromY, float depth, float below = float.MaxValue)
        {
            var sor = StartOfRound.Instance;
            var skipLayers = new[] { "LineOfSight", "Triggers", "ScanNode", "MapRadar", "InteractableObject", "PhysicsObject", "Player", "Enemies", "Ignore Raycast" }
                .Select(LayerMask.NameToLayer).Where(l => l >= 0).ToArray();
            var hits = Physics.RaycastAll(new Vector3(at.x, fromY, at.z), Vector3.down, depth, ~0, QueryTriggerInteraction.Ignore)
                .Where(h => h.normal.y > 0.7f && h.point.y < below && !skipLayers.Contains(h.collider.gameObject.layer)
                            && (sor?.elevatorTransform == null || !h.transform.IsChildOf(sor.elevatorTransform))
                            && !All.Any(s => s.Root != null && h.transform.IsChildOf(s.Root.transform)))
                .OrderBy(h => h.distance).ToArray();
            return hits.Length > 0 ? hits[0] : (RaycastHit?)null;
        }

        static (Vector3 pos, float yaw)? NearDesk(int index)
        {
            var sor = StartOfRound.Instance;
            var desk = Object.FindObjectOfType<DepositItemsDesk>();
            if (desk == null || sor == null) return null;
            var dp = desk.transform.position;
            // the floor the desk stands on: the first solid surface below the counter top
            var floorHit = Ground(dp, dp.y + 0.2f, 6f, dp.y - 0.3f);
            if (floorHit == null) { Plugin.Log.LogWarning($"Couldn't find the floor under the selling desk (desk at {dp})."); return null; }
            float floorY = floorHit.Value.point.y;
            var from = sor.shipLandingPosition != null ? sor.shipLandingPosition.position : (sor.elevatorTransform != null ? sor.elevatorTransform.position : dp);

            (Vector3 p, float score)? best = null;
            foreach (float r in new[] { 2.5f, 3.2f, 4f, 5f })
                for (int i = 0; i < 16; i++)
                {
                    var dir = Quaternion.Euler(0, i * 22.5f, 0) * Vector3.forward;
                    var g = Ground(dp + dir * r, floorY + 1.5f, 3f);
                    if (g == null || Mathf.Abs(g.Value.point.y - floorY) > 0.4f) continue;
                    var pt = g.Value.point;
                    if (Physics.CheckBox(pt + Vector3.up * 1.1f, new Vector3(0.45f, 0.9f, 0.9f), Quaternion.LookRotation(dir), ~0, QueryTriggerInteraction.Ignore)) continue;
                    float score = Vector3.Distance(pt, from); // the side players come from
                    if (best == null || score < best.Value.score) best = (pt, score);
                }
            if (best == null) { Plugin.Log.LogWarning($"No clear floor next to the selling desk (floor y={floorY:0.00})."); return null; }
            var spot = best.Value.p;
            var toward = Vector3.ProjectOnPlane(from - spot, Vector3.up);
            float yaw = toward.sqrMagnitude > 0.01f ? Quaternion.LookRotation(toward).eulerAngles.y : 0f;
            var pos = Row(spot, yaw, index, floorY);
            Plugin.Log.LogInfo($"Station {index} placed by the selling desk at {pos} (desk at {dp}, floor {floorHit.Value.collider.name} y={floorY:0.00})");
            return (pos, yaw);
        }

        /// <summary>On the ground in front of the ship door (below the catwalk if need be), facing the door.</summary>
        static (Vector3 pos, float yaw)? DoorSpot(int index)
        {
            var sor = StartOfRound.Instance;
            if (sor?.shipDoorNode == null || sor.middleOfShipNode == null) return null;
            var door = sor.shipDoorNode.position;
            var outward = Vector3.ProjectOnPlane(door - sor.middleOfShipNode.position, Vector3.up).normalized;
            float faceDoor = Quaternion.LookRotation(-outward).eulerAngles.y;
            foreach (float d in new[] { 5f, 6.5f, 4f, 8f })
            {
                var g = Ground(door + outward * d, door.y + 1.5f, 6f);
                if (g == null) continue;
                var spot = g.Value.point;
                string against = "nothing";
                // the back wall (the user, 2026-11-27): carry on away from the ship until a wall, stand with our back to it
                var wall = Physics.RaycastAll(spot + Vector3.up * 1.2f, outward, 40f, ~0, QueryTriggerInteraction.Ignore)
                    .Where(h => Mathf.Abs(h.normal.y) < 0.4f && !h.collider.isTrigger
                                && (sor.elevatorTransform == null || !h.transform.IsChildOf(sor.elevatorTransform))
                                && LayerMask.LayerToName(h.collider.gameObject.layer) != "LineOfSight")
                    .OrderBy(h => h.distance).FirstOrDefault();
                if (wall.collider != null && wall.distance > 1f)
                {
                    var wallOut = Vector3.ProjectOnPlane(wall.normal, Vector3.up).normalized;
                    var flush = Ground(wall.point + wallOut * 0.55f, spot.y + 1.5f, 3f);
                    if (flush != null && Mathf.Abs(flush.Value.point.y - spot.y) < 1f)
                    {
                        // back flat against the wall: face straight out from it, so a row runs along the wall
                        spot = flush.Value.point; against = wall.collider.name;
                        faceDoor = Quaternion.LookRotation(wallOut).eulerAngles.y;
                    }
                }
                var pos = Row(spot, faceDoor, index, spot.y);
                Plugin.Log.LogInfo($"Station {index} placed in front of the ship at {pos} (back against: {against})");
                return (pos, faceDoor);
            }
            Plugin.Log.LogWarning("No ground in front of the ship door either.");
            return null;
        }

        /// <summary>The first free spot in the row to the anchor robot's left, at its exact facing and height.</summary>
        static (Vector3 pos, float yaw) NextInRow(Vector3 basePos, float yaw, int index)
        {
            var left = Quaternion.Euler(0, yaw, 0) * Vector3.left;
            var robots = Store.S.Robots;
            for (int k = 1; k < 200; k++)
            {
                var slot = basePos + left * Spacing * k;
                // taken by a saved spot, or by a station standing there right now
                bool taken = robots.Where((r, j) => j != index && r.Placed)
                                 .Any(r => Vector3.Distance(new Vector3(r.X, slot.y, r.Z), slot) < Spacing * 0.5f)
                             || All.Where((s, j) => j != index && s.Root != null && s.Root.activeSelf)
                                 .Any(s => Vector3.Distance(new Vector3(s.Root.transform.position.x, slot.y, s.Root.transform.position.z), slot) < Spacing * 0.5f);
                if (taken) continue;
                var g = Ground(slot, basePos.y + 1.5f, 3f);
                if (g != null && Mathf.Abs(g.Value.point.y - basePos.y) < 0.5f) slot.y = g.Value.point.y;
                return (slot, yaw);
            }
            return (basePos + left * Spacing * index, yaw);
        }

        /// <summary>New stations line up to the first robot's left (the user, 2026-11-27).</summary>
        static Vector3 Row(Vector3 first, float yaw, int index, float floorY)
        {
            if (index == 0) return first;
            var p = first + Quaternion.Euler(0, yaw, 0) * Vector3.left * Spacing * index;
            var g = Ground(p, floorY + 1.5f, 3f);
            return g != null ? g.Value.point : p;
        }

        static void ApplyPalette(Station st, string palette)
        {
            var m = PaintShop.Get(palette);
            if (m == null) return; // still being painted: try again next frame
            st.Palette = palette;
            foreach (var r in st.Root.transform.Find("Robot")?.GetComponentsInChildren<SkinnedMeshRenderer>() ?? new SkinnedMeshRenderer[0])
                r.sharedMaterial = m;
        }

        // ---------------- head follows the nearest player ----------------
        // working: only someone close, in front. idle: anyone in a wide cone, far away (staring expectantly)
        const float WorkRange = 3f, WorkYaw = 70f, IdleRange = 25f, IdleYaw = 90f;

        /// <summary>Run after the Animator (LateUpdate): aim each robot's face at the nearest player's camera,
        /// measured from where the animation has the head facing right now, so it really looks up at you.</summary>
        public static void LateTick()
        {
            var players = StartOfRound.Instance?.allPlayerScripts;
            for (int i = 0; i < All.Count; i++)
            {
                var st = All[i];
                if (st.Head == null || st.Root == null || !st.Root.activeInHierarchy) continue;
                bool idle = i >= Store.S.Robots.Count || Store.S.Robots[i].Current == null;
                float range = idle ? IdleRange : WorkRange, yawLimit = idle ? IdleYaw : WorkYaw;
                var root = st.Root.transform;
                Vector3? target = null;
                float best = range;
                if (players != null)
                    foreach (var pl in players)
                    {
                        if (pl == null || !pl.isPlayerControlled || pl.isPlayerDead) continue;
                        var eye = pl.gameplayCamera != null ? pl.gameplayCamera.transform.position : pl.transform.position + Vector3.up * 1.6f;
                        var to = eye - st.Head.position;
                        float d = to.magnitude;
                        if (d > best || d < 0.2f) continue;
                        var local = root.InverseTransformDirection(to);
                        if (Mathf.Abs(Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg) > yawLimit) continue;
                        best = d; target = eye;
                    }
                Quaternion want = Quaternion.identity;
                if (target != null)
                {
                    var face = st.Head.rotation * st.FaceLocal;      // where the animation has the face pointing
                    var dir = (target.Value - st.Head.position).normalized;
                    want = Quaternion.FromToRotation(face, dir);
                }
                st.Look = Quaternion.Slerp(st.Look, want, 1f - Mathf.Exp(-6f * Time.deltaTime));
                st.Head.rotation = st.Look * st.Head.rotation;
            }
        }

        // ---------------- animation ----------------
        public static void PlayOnce(int robot, string anim, float seconds)
        {
            if (robot < 0 || robot >= All.Count || All[robot].Anim == null) return;
            All[robot].Anim.CrossFade(anim, 0.15f);
            All[robot].OneShotUntil = Time.time + seconds;
            All[robot].State = null;
        }

        /// <summary>A steady 0..1 number from a robot's name (the same on every player's game).</summary>
        static float Quirk(string name, int salt)
        {
            unchecked
            {
                int h = 17 + salt;
                foreach (var ch in name ?? "") h = h * 31 + ch;
                return (h & 0x7fffffff) % 1000 / 1000f;
            }
        }

        static void UpdateAnim(Station st, Robot r)
        {
            // each robot moves at its own slightly different pace (0.92x to 1.08x), so they drift apart
            if (st.Anim != null) st.Anim.speed = 0.92f + 0.16f * Quirk(r.Name, 3);
            if (st.Anim == null || Time.time < st.OneShotUntil) return;
            var want = r.Busy ? "Working" : "Sleep";
            if (st.State == want) return;
            st.State = want;
            // each robot starts its loop at its own point, so a row of robots isn't moving in step
            st.Anim.CrossFade(want, 0.3f, 0, Quirk(r.Name, 7));
        }

        // ---------------- the scrap shown on the bench ----------------
        static void UpdateScrapVisual(Station st, Robot r)
        {
            var want = r.Current?.InputItem;
            if (st.ScrapVisualItem == want)
            {
                if (st.ScrapVisual != null && !st.ScrapVisualPainted)
                {
                    var m = PaintShop.Get(r.Current.Palette);
                    if (m != null) { foreach (var mr in st.ScrapVisual.GetComponentsInChildren<MeshRenderer>()) mr.sharedMaterial = m; st.ScrapVisualPainted = true; }
                }
                return;
            }
            if (st.ScrapVisual != null) Object.Destroy(st.ScrapVisual);
            st.ScrapVisual = null; st.ScrapVisualItem = want;
            if (want == null || st.ScrapSpot == null) return;
            var item = StartOfRound.Instance?.allItemsList?.itemsList?.FirstOrDefault(i => i.itemName == want);
            if (item?.spawnPrefab == null) return;
            st.ScrapVisual = VisualCopy(item.spawnPrefab);
            st.ScrapVisualPainted = string.IsNullOrEmpty(r.Current?.Palette); // broken robots keep their colour on the bench
            st.ScrapVisual.transform.SetParent(st.ScrapSpot, false);
            st.ScrapVisual.transform.localRotation = Quaternion.Euler(item.restingRotation);
            var rs = st.ScrapVisual.GetComponentsInChildren<Renderer>();
            if (rs.Length == 0) return;
            Bounds B() { var b = rs[0].bounds; foreach (var x in rs) b.Encapsulate(x.bounds); return b; }
            // long side along the table (front to back): compare its extent across vs along the bench
            var bench = st.ScrapSpot.parent;
            var b0 = B();
            float across = Mathf.Abs(Vector3.Dot(bench.right, b0.size)), along = Mathf.Abs(Vector3.Dot(bench.forward, b0.size));
            if (across > along) st.ScrapVisual.transform.Rotate(0, 90, 0, Space.World);
            // centred on the bench top
            var b1 = B();
            st.ScrapVisual.transform.position += new Vector3(st.ScrapSpot.position.x - b1.center.x, st.ScrapSpot.position.y - b1.min.y, st.ScrapSpot.position.z - b1.center.z);
        }

        /// <summary>Copies only the meshes of an item prefab: no scripts, no network object, no colliders.</summary>
        /// <summary>Layers that hold helpers rather than the visible model: scan markers, radar dots, trigger boxes.
        /// (Only copying the item's own layer missed models like the apparatus and the zap gun, which use other layers.)</summary>
        static bool HelperLayer(int layer)
        {
            var n = LayerMask.LayerToName(layer);
            return n == "ScanNode" || n == "MapRadar" || n == "Triggers" || n == "InteractableObject";
        }

        internal static GameObject VisualCopy(GameObject prefab)
        {
            var root = new GameObject("ScrapVisual");
            var inv = prefab.transform.worldToLocalMatrix;
            foreach (var mr in prefab.GetComponentsInChildren<MeshRenderer>(true))
            {
                var mf = mr.GetComponent<MeshFilter>();
                // skip helper boxes (scan marker, trigger volumes): only the visible model, on the item's own layer
                if (mf?.sharedMesh == null || !mr.enabled || !mr.gameObject.activeSelf || HelperLayer(mr.gameObject.layer)
                    || mr.name.IndexOf("scan", System.StringComparison.OrdinalIgnoreCase) >= 0) continue;
                AddMesh(root, mf.sharedMesh, mr.sharedMaterials, inv * mr.transform.localToWorldMatrix, prefab.transform.lossyScale);
            }
            foreach (var smr in prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                if (smr.sharedMesh != null && smr.enabled && !HelperLayer(smr.gameObject.layer)) AddMesh(root, smr.sharedMesh, smr.sharedMaterials, inv * smr.transform.localToWorldMatrix, prefab.transform.lossyScale);
            return root;
        }

        static void AddMesh(GameObject root, Mesh mesh, Material[] mats, Matrix4x4 m, Vector3 rootScale)
        {
            var go = new GameObject("part");
            go.transform.SetParent(root.transform, false);
            go.transform.localPosition = Vector3.Scale(m.GetColumn(3), rootScale);
            if (m.determinant < 0f)
            {
                // a mirrored part (negative scale): splitting it into rotation and scale loses the mirroring and turns the
                // part inside out, so you see through it (the Turret SMG looked "weirdly transparent", 2026-11-27).
                // Take the mirror off one axis first, then put it back as a negative scale.
                var flip = Matrix4x4.Scale(new Vector3(-1f, 1f, 1f));
                var m2 = m * flip;
                go.transform.localRotation = m2.rotation;
                var sc = m2.lossyScale; sc.x = -sc.x;
                go.transform.localScale = Vector3.Scale(sc, rootScale);
                TestLog.Log("MODEL", $"mirrored_part mesh=\"{mesh?.name}\" kept_mirrored=True");
            }
            else
            {
                go.transform.localRotation = m.rotation;
                go.transform.localScale = Vector3.Scale(m.lossyScale, rootScale);
            }
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterials = mats;
        }

        /// <summary>Gear a robot made sits on its bench as a gift-wrapped package, at the end nearer you.</summary>
        static void UpdateReadyVisual(Station st, Robot r)
        {
            bool want = r.Ready.Any(kv => kv.Value > 0 && Rules.On(kv.Key)) && st.ScrapSpot != null;
            if (want == (st.ReadyVisual != null)) return;
            if (!want) { Object.Destroy(st.ReadyVisual); st.ReadyVisual = null; return; }
            var gift = StartOfRound.Instance?.allItemsList?.itemsList?.FirstOrDefault(i => i != null && i.itemName == "Gift");
            GameObject v;
            if (gift?.spawnPrefab != null) v = VisualCopy(gift.spawnPrefab);
            else { v = GameObject.CreatePrimitive(PrimitiveType.Cube); v.transform.localScale = Vector3.one * 0.25f; Object.Destroy(v.GetComponent<Collider>()); }
            v.name = "ReadyGear";
            var bench = st.ScrapSpot.parent;
            v.transform.SetParent(st.ScrapSpot, false);
            v.transform.position = st.ScrapSpot.position + bench.forward * 0.35f;
            var rs = v.GetComponentsInChildren<Renderer>();
            if (rs.Length > 0)
            {
                var b = rs[0].bounds; foreach (var x in rs) b.Encapsulate(x.bounds);
                v.transform.position += Vector3.up * (st.ScrapSpot.position.y - b.min.y);
            }
            st.ReadyVisual = v;
        }

        public static bool LookingAtReady(Station st, Ray ray)
        {
            if (st.ReadyVisual == null) return false;
            foreach (var r in st.ReadyVisual.GetComponentsInChildren<Renderer>())
            {
                var b = r.bounds; b.Expand(0.08f);
                if (b.IntersectRay(ray, out var d) && d < 3f) return true;
            }
            return false;
        }

        /// <summary>Is the player looking at this station's scrap (within reach)?</summary>
        public static bool LookingAtScrap(Station st, Ray ray)
        {
            if (st.ScrapVisual == null) return false;
            foreach (var r in st.ScrapVisual.GetComponentsInChildren<Renderer>())
            {
                var b = r.bounds; b.Expand(0.08f);
                if (b.IntersectRay(ray, out var d) && d < 3f) return true;
            }
            return false;
        }
    }

    /// <summary>Moving a station: it follows where you look; R rotates, E or click places, Tab cancels.</summary>
    internal static class Mover
    {
        public static int Robot = -1;
        static float yaw;
        const float SnapRadius = 0.9f; // how close to a free slot beside another station before it snaps
        static int startFrame;
        /// <summary>True on the frame moving started, so the key that started it doesn't also place it.</summary>
        public static bool JustStarted => Time.frameCount == startFrame;
        public static bool IsMoving(int robot) => Robot == robot;

        public static void Begin(int robot)
        {
            if (robot < 0 || robot >= Stations.All.Count) return;
            Robot = robot;
            startFrame = Time.frameCount;
            yaw = Stations.All[robot].Root.transform.eulerAngles.y;
        }

        public static void Cancel() => Robot = -1;

        /// <summary>Called each frame while moving. Returns true when finished (placed or cancelled).</summary>
        public static bool Update(GameNetcodeStuff.PlayerControllerB p, bool place, bool cancel, bool rotate)
        {
            if (Robot < 0 || Robot >= Stations.All.Count) { Robot = -1; return true; }
            var st = Stations.All[Robot];
            if (cancel) { Robot = -1; Stations.Sync(); return true; }
            if (rotate) yaw = (yaw + 45f) % 360f;
            var cam = p.gameplayCamera.transform;
            var target = cam.position + Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized * 2.2f + Vector3.up;
            var cols = st.Root.GetComponentsInChildren<Collider>();
            foreach (var c in cols) c.enabled = false; // don't hit our own station
            if (Physics.Raycast(target, Vector3.down, out var hit, 4f, ~0, QueryTriggerInteraction.Ignore)) target = hit.point;
            foreach (var c in cols) c.enabled = true;
            float placeYaw = yaw;
            // snap into line beside another station: evenly spaced, same facing (the user, 2026-11-27)
            float bestD = SnapRadius;
            for (int i = 0; i < Stations.All.Count; i++)
            {
                if (i == Robot || Stations.All[i].Root == null || !Stations.All[i].Root.activeSelf) continue;
                var other = Stations.All[i].Root.transform;
                foreach (var side in new[] { -1f, 1f })
                {
                    var slot = other.position + other.right * Stations.Spacing * side;
                    if (Stations.All.Where((s, j) => j != Robot && j != i && s.Root != null && s.Root.activeSelf)
                        .Any(s => Vector3.Distance(s.Root.transform.position, slot) < Stations.Spacing * 0.5f)) continue; // taken
                    float d = Vector3.Distance(new Vector3(target.x, slot.y, target.z), slot);
                    if (d < bestD) { bestD = d; target = slot; placeYaw = other.eulerAngles.y; }
                }
            }
            st.Root.transform.SetPositionAndRotation(target, Quaternion.Euler(0, placeYaw, 0));
            if (place)
            {
                Net.Send(new Request { Type = "move", Robot = Robot, Pos = new[] { target.x, target.y, target.z, placeYaw } });
                Robot = -1;
                return true;
            }
            return false;
        }
    }
}
