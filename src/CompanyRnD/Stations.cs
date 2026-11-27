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
        const float Spacing = 1.15f; // side by side: 0.55 m bench, ~1 m wide robot
        static AssetBundle bundle;
        static GameObject stationPrefab;
        static readonly Dictionary<string, Material> palettes = new Dictionary<string, Material>();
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
        }
        public static readonly List<Station> All = new List<Station>();

        public static void LoadBundle(string pluginDir)
        {
            var path = Path.Combine(pluginDir, "companyrnd");
            if (!File.Exists(path)) { Plugin.Log.LogWarning($"No asset bundle at {path}; using placeholder boxes."); return; }
            bundle = AssetBundle.LoadFromFile(path);
            stationPrefab = bundle?.LoadAsset<GameObject>("CompanyRnD_Station");
            foreach (var m in bundle?.LoadAllAssets<Material>() ?? new Material[0])
                if (m.name.StartsWith("Robot_")) palettes[m.name.Substring(6)] = m;
            Plugin.Log.LogInfo($"Asset bundle loaded: station={(stationPrefab != null)}, {palettes.Count} robot palettes");
        }

        public static IEnumerable<string> PaletteNames => palettes.Keys.OrderBy(k => k);

        public static Vector3? ScrapSpot(int robot) =>
            robot >= 0 && robot < All.Count && All[robot].ScrapSpot != null ? All[robot].ScrapSpot.position : (Vector3?)null;

        public static void Clear()
        {
            foreach (var s in All) if (s.Root != null) Object.Destroy(s.Root);
            All.Clear();
        }

        /// <summary>Keep one station per robot, in sync with the save data.</summary>
        public static void Sync()
        {
            var robots = Store.S.Robots;
            while (All.Count > robots.Count) { Object.Destroy(All[All.Count - 1].Root); All.RemoveAt(All.Count - 1); }
            for (int i = 0; i < robots.Count; i++)
            {
                if (i >= All.Count) All.Add(Spawn(i));
                var st = All[i]; var r = robots[i];
                if (r.Placed && !Mover.IsMoving(i))
                {
                    st.Root.transform.position = new Vector3(r.X, r.Y, r.Z);
                    st.Root.transform.rotation = Quaternion.Euler(0, r.Yaw, 0);
                }
                if (st.Palette != r.Palette) ApplyPalette(st, r.Palette);
                UpdateScrapVisual(st, r);
                UpdateAnim(st, r);
            }
        }

        static bool shadersFixed;
        /// <summary>The shader packed in our bundle can come out invisible; swap in the game's own copy by name.</summary>
        static void FixShaders()
        {
            if (shadersFixed || bundle == null) return;
            shadersFixed = true;
            foreach (var m in bundle.LoadAllAssets<Material>())
            {
                var before = m.shader;
                var game = Shader.Find(before.name);
                if (game != null) m.shader = game;
                Plugin.Log.LogInfo($"Material {m.name}: shader '{before.name}' (supported={before.isSupported}) -> game copy found={game != null}, supported={m.shader.isSupported}");
            }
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
            }
            else st.Root = Placeholder(out st.BenchCol, out st.ScrapSpot);
            st.Root.name = $"CompanyRnD.Station{index}";
            Object.DontDestroyOnLoad(st.Root); // we destroy it ourselves when leaving the Company
            var p = DefaultSpot(index);
            st.Root.transform.SetPositionAndRotation(p.pos, Quaternion.Euler(0, p.yaw, 0));
            return st;
        }

        static GameObject Placeholder(out Collider col, out Transform spot)
        {
            var root = new GameObject();
            var desk = Object.FindObjectOfType<DepositItemsDesk>();
            fallbackMat = fallbackMat ?? desk?.GetComponentInChildren<MeshRenderer>()?.sharedMaterial;
            var table = GameObject.CreatePrimitive(PrimitiveType.Cube);
            table.name = "Bench"; table.transform.SetParent(root.transform, false);
            table.transform.localScale = new Vector3(0.55f, 1.0f, 1.1f); table.transform.localPosition = new Vector3(0, 0.5f, 0.9f);
            col = table.GetComponent<Collider>();
            var robot = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            robot.transform.SetParent(root.transform, false);
            robot.transform.localScale = new Vector3(0.5f, 0.8f, 0.5f); robot.transform.localPosition = new Vector3(0, 0.8f, 0);
            Object.Destroy(robot.GetComponent<Collider>());
            spot = new GameObject("ScrapSpot").transform; spot.SetParent(root.transform, false); spot.localPosition = new Vector3(0, 1.02f, 0.9f);
            if (fallbackMat != null) foreach (var mr in root.GetComponentsInChildren<MeshRenderer>()) mr.sharedMaterial = fallbackMat;
            return root;
        }

        /// <summary>First station on the floor next to the selling desk (the user, 2026-11-27), on the side players
        /// walk in from, facing them; others in a row beside it. Falls back to the ship door, then anywhere.</summary>
        static (Vector3 pos, float yaw) DefaultSpot(int index)
        {
            var near = NearDesk(index);
            if (near != null) return near.Value;
            return DoorSpot(index);
        }

        static (Vector3 pos, float yaw)? NearDesk(int index)
        {
            var sor = StartOfRound.Instance;
            var desk = Object.FindObjectOfType<DepositItemsDesk>();
            if (desk == null || sor == null) return null;
            int mask = sor.collidersAndRoomMaskAndDefault;
            var dp = desk.transform.position;
            // the floor the desk stands on
            var below = Physics.RaycastAll(dp + Vector3.up * 0.5f, Vector3.down, 6f, mask, QueryTriggerInteraction.Ignore)
                .Where(h => h.normal.y > 0.7f && !h.transform.IsChildOf(desk.transform)).OrderBy(h => h.distance).FirstOrDefault();
            if (below.collider == null) { Plugin.Log.LogWarning("Couldn't find the floor under the selling desk."); return null; }
            float floorY = below.point.y;
            var from = sor.shipDoorNode != null ? sor.shipDoorNode.position : (sor.elevatorTransform != null ? sor.elevatorTransform.position : dp);

            (Vector3 p, float score)? best = null;
            foreach (float r in new[] { 2.5f, 3.2f, 4f })
                for (int i = 0; i < 16; i++)
                {
                    var dir = Quaternion.Euler(0, i * 22.5f, 0) * Vector3.forward;
                    var at = dp + dir * r;
                    var hit = Physics.RaycastAll(new Vector3(at.x, floorY + 2f, at.z), Vector3.down, 3f, mask, QueryTriggerInteraction.Ignore)
                        .Where(h => h.normal.y > 0.7f).OrderBy(h => h.distance).FirstOrDefault();
                    if (hit.collider == null || Mathf.Abs(hit.point.y - floorY) > 0.4f) continue;
                    // room for a 2 m robot and its bench
                    if (Physics.CheckBox(hit.point + Vector3.up * 1.1f, new Vector3(0.45f, 0.9f, 0.9f), Quaternion.LookRotation(dir), mask, QueryTriggerInteraction.Ignore)) continue;
                    float score = Vector3.Distance(hit.point, from); // the side players come from
                    if (best == null || score < best.Value.score) best = (hit.point, score);
                }
            if (best == null) { Plugin.Log.LogWarning("No clear floor next to the selling desk."); return null; }
            var spot = best.Value.p;
            // robot faces the way players walk in, so the bench is between them
            var toward = Vector3.ProjectOnPlane(from - spot, Vector3.up);
            float yaw = toward.sqrMagnitude > 0.01f ? Quaternion.LookRotation(toward).eulerAngles.y : 0f;
            var side = Quaternion.Euler(0, yaw, 0) * Vector3.right;
            int slot = index == 0 ? 0 : ((index + 1) / 2) * (index % 2 == 1 ? 1 : -1);
            var pos = spot + side * Spacing * slot;
            Plugin.Log.LogInfo($"Station {index} placed by the selling desk at {pos} (desk at {dp}, floor y={floorY:0.00})");
            return (pos, yaw);
        }

        static (Vector3 pos, float yaw) DoorSpot(int index)
        {
            var sor = StartOfRound.Instance;
            if (sor?.shipDoorNode != null && sor.middleOfShipNode != null)
            {
                var door = sor.shipDoorNode.position;
                var outward = Vector3.ProjectOnPlane(door - sor.middleOfShipNode.position, Vector3.up).normalized;
                float faceDoor = Quaternion.LookRotation(-outward).eulerAngles.y; // robot looks at the door, bench in between
                foreach (float d in new[] { 5f, 6.5f, 8f, 4f })
                {
                    var floor = Floor(sor, door + outward * d, door.y);
                    if (floor == null) continue;
                    var here = floor.Value;
                    // back the robot up to the wall behind it (away from the ship), if there's one within 6 m
                    var chest = here + Vector3.up * 1f;
                    var wall = Physics.RaycastAll(chest, outward, 6f, sor.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore)
                        .Where(h => !h.transform.IsChildOf(sor.elevatorTransform)).OrderBy(h => h.distance).FirstOrDefault();
                    if (wall.collider != null && wall.distance > 0.5f)
                    {
                        var back = Floor(sor, wall.point - outward * 0.45f, here.y);
                        if (back != null) here = back.Value;
                    }
                    var side = Quaternion.Euler(0, faceDoor, 0) * Vector3.right;
                    // later robots alternate either side of the first: 0, +1, -1, +2, -2...
                    int slot = index == 0 ? 0 : ((index + 1) / 2) * (index % 2 == 1 ? 1 : -1);
                    var pos = here + side * Spacing * slot;
                    var fl = Floor(sor, pos, here.y); if (fl != null) pos = fl.Value;
                    Plugin.Log.LogInfo($"Station {index} placed at {pos} ({d} m out from the door; wall behind: {(wall.collider != null ? wall.collider.name : "none")})");
                    return (pos, faceDoor);
                }
                // nothing walkable found: log what is out there, then use the nearest solid surface in front of the door
                foreach (float d in new[] { 2.8f, 4f, 5f, 6.5f })
                {
                    var at = door + outward * d;
                    var all = Physics.RaycastAll(new Vector3(at.x, door.y + 3f, at.z), Vector3.down, 12f, ~0, QueryTriggerInteraction.Ignore).OrderBy(h => h.distance);
                    Plugin.Log.LogInfo($"Floor probe {d} m out: " + string.Join(" | ", all.Select(h =>
                        $"{h.collider.name} layer={LayerMask.LayerToName(h.collider.gameObject.layer)} y={h.point.y:0.00} ny={h.normal.y:0.00} ship={(sor.elevatorTransform != null && h.transform.IsChildOf(sor.elevatorTransform))}")));
                }
                foreach (float d in new[] { 3.5f, 2.8f, 5f })
                {
                    var at = door + outward * d;
                    var hit = Physics.RaycastAll(new Vector3(at.x, door.y + 1.5f, at.z), Vector3.down, 6f, ~0, QueryTriggerInteraction.Ignore)
                        .Where(h => h.normal.y > 0.7f).OrderBy(h => h.distance).FirstOrDefault();
                    if (hit.collider == null) continue;
                    var side = Quaternion.Euler(0, faceDoor, 0) * Vector3.right;
                    int slot = index == 0 ? 0 : ((index + 1) / 2) * (index % 2 == 1 ? 1 : -1);
                    Plugin.Log.LogWarning($"No walkable floor outside the ship door; standing station {index} on {hit.collider.name} {d} m out.");
                    return (hit.point + side * Spacing * slot, faceDoor);
                }
                Plugin.Log.LogWarning("Nothing solid outside the ship door at all; using the area by the selling desk.");
            }
            var desk = Object.FindObjectOfType<DepositItemsDesk>();
            Vector3 origin = desk != null ? desk.transform.position : StartOfRound.Instance.localPlayerController.transform.position;
            Vector3 spot = origin + Vector3.forward * 2f; float yaw = 0;
            bool found = false;
            foreach (float r in new[] { 4f, 6f, 8f })
            {
                for (int i = 0; i < 8 && !found; i++)
                {
                    var dir = Quaternion.Euler(0, i * 45f, 0) * Vector3.right;
                    var from = origin + dir * r + Vector3.up * 2f;
                    if (Physics.Raycast(from, Vector3.down, out var hit, 6f, ~0, QueryTriggerInteraction.Ignore)
                        && hit.normal.y > 0.8f && hit.point.y > origin.y - 2.5f && hit.point.y < origin.y + 1f
                        && !Physics.CheckBox(hit.point + new Vector3(0, 1f, 0), new Vector3(0.5f, 0.8f, 0.8f), Quaternion.identity, ~0, QueryTriggerInteraction.Ignore))
                    { spot = hit.point; found = true; yaw = Quaternion.LookRotation(origin - spot).eulerAngles.y; }
                }
                if (found) break;
            }
            // later robots stand in a row to the right of the first
            var right = Quaternion.Euler(0, yaw, 0) * Vector3.right;
            return (spot + right * Spacing * index, yaw);
        }

        /// <summary>Walkable floor under a point (not the ship itself), within 3 m of the given height.</summary>
        static Vector3? Floor(StartOfRound sor, Vector3 at, float nearY)
        {
            int mask = sor.walkableSurfacesMask != 0 ? sor.walkableSurfacesMask : sor.collidersAndRoomMaskAndDefault;
            var hit = Physics.RaycastAll(new Vector3(at.x, nearY + 3f, at.z), Vector3.down, 8f, mask, QueryTriggerInteraction.Ignore)
                .Where(h => h.normal.y > 0.7f && Mathf.Abs(h.point.y - nearY) < 3f
                            && (sor.elevatorTransform == null || !h.transform.IsChildOf(sor.elevatorTransform)))
                .OrderBy(h => h.distance).FirstOrDefault();
            return hit.collider != null ? hit.point : (Vector3?)null;
        }

        static void ApplyPalette(Station st, string palette)
        {
            st.Palette = palette;
            if (!palettes.TryGetValue(palette ?? "factory", out var m) && !palettes.TryGetValue("factory", out m)) return;
            foreach (var r in st.Root.transform.Find("Robot")?.GetComponentsInChildren<SkinnedMeshRenderer>() ?? new SkinnedMeshRenderer[0])
                r.sharedMaterial = m;
        }

        // ---------------- animation ----------------
        public static void PlayOnce(int robot, string anim, float seconds)
        {
            if (robot < 0 || robot >= All.Count || All[robot].Anim == null) return;
            All[robot].Anim.CrossFade(anim, 0.15f);
            All[robot].OneShotUntil = Time.time + seconds;
            All[robot].State = null;
        }

        static void UpdateAnim(Station st, Robot r)
        {
            if (st.Anim == null || Time.time < st.OneShotUntil) return;
            var want = r.Current != null ? "Working" : "Sleep";
            if (st.State == want) return;
            st.State = want;
            st.Anim.CrossFade(want, 0.3f);
        }

        // ---------------- the scrap shown on the bench ----------------
        static void UpdateScrapVisual(Station st, Robot r)
        {
            var want = r.Current?.InputItem;
            if (st.ScrapVisualItem == want) return;
            if (st.ScrapVisual != null) Object.Destroy(st.ScrapVisual);
            st.ScrapVisual = null; st.ScrapVisualItem = want;
            if (want == null || st.ScrapSpot == null) return;
            var item = StartOfRound.Instance?.allItemsList?.itemsList?.FirstOrDefault(i => i.itemName == want);
            if (item?.spawnPrefab == null) return;
            st.ScrapVisual = VisualCopy(item.spawnPrefab);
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
        static GameObject VisualCopy(GameObject prefab)
        {
            var root = new GameObject("ScrapVisual");
            var inv = prefab.transform.worldToLocalMatrix;
            foreach (var mr in prefab.GetComponentsInChildren<MeshRenderer>(true))
            {
                var mf = mr.GetComponent<MeshFilter>();
                if (mf?.sharedMesh == null || !mr.enabled) continue;
                AddMesh(root, mf.sharedMesh, mr.sharedMaterials, inv * mr.transform.localToWorldMatrix, prefab.transform.lossyScale);
            }
            foreach (var smr in prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                if (smr.sharedMesh != null) AddMesh(root, smr.sharedMesh, smr.sharedMaterials, inv * smr.transform.localToWorldMatrix, prefab.transform.lossyScale);
            return root;
        }

        static void AddMesh(GameObject root, Mesh mesh, Material[] mats, Matrix4x4 m, Vector3 rootScale)
        {
            var go = new GameObject("part");
            go.transform.SetParent(root.transform, false);
            go.transform.localPosition = Vector3.Scale(m.GetColumn(3), rootScale);
            go.transform.localRotation = m.rotation;
            go.transform.localScale = Vector3.Scale(m.lossyScale, rootScale);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterials = mats;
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
        public static bool IsMoving(int robot) => Robot == robot;

        public static void Begin(int robot)
        {
            if (robot < 0 || robot >= Stations.All.Count) return;
            Robot = robot;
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
            st.Root.transform.SetPositionAndRotation(target, Quaternion.Euler(0, yaw, 0));
            if (place)
            {
                Net.Send(new Request { Type = "move", Robot = Robot, Pos = new[] { target.x, target.y, target.z, yaw } });
                Robot = -1;
                return true;
            }
            return false;
        }
    }
}
