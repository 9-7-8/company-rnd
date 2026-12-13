using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>One robot + bench per research robot, placed at the Company. Local objects on every client,
    /// positioned from the shared save data (so no network prefabs are needed).</summary>
    internal static partial class Stations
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
            public float NextWave;    // finished research waiting to be confirmed: when it waves again
            public float NextTry;     // when to retry finding a default spot
            public bool SaidNoSpot;   // logged once per visit that no default spot was found yet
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
                    if (spot == null && !st.SaidNoSpot)
                    {
                        st.SaidNoSpot = true;
                        Plugin.Log.LogInfo($"Station {i} ({r.Palette}): no spot for it yet (ship landed: {StartOfRound.Instance?.shipHasLanded}); trying again every 0.5 s");
                    }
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

        static void ApplyPalette(Station st, string palette)
        {
            var m = PaintShop.Get(palette);
            if (m == null) return; // still being painted: try again next frame
            st.Palette = palette;
            foreach (var r in st.Root.transform.Find("Robot")?.GetComponentsInChildren<SkinnedMeshRenderer>() ?? new SkinnedMeshRenderer[0])
                r.sharedMaterial = m;
        }
    }
}
