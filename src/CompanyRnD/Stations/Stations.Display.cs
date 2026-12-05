using System.IO;
using System.Linq;
using UnityEngine;

namespace CompanyRnD
{
    // What a station shows each frame: the robot's head and animations, the scrap and finished gear on the bench. See Stations.cs.
    internal static partial class Stations
    {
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
                bool idle = i >= Store.S.Robots.Count || Store.S.Robots[i].Current == null || Store.S.Robots[i].Current.Done; // done: looking out for someone to come and confirm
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

        /// <summary>Seconds between waves while a finished research waits to be confirmed.</summary>
        const float DoneWaveEvery = 4f;

        static void UpdateAnim(Station st, Robot r)
        {
            // each robot moves at its own slightly different pace (0.92x to 1.08x), so they drift apart
            if (st.Anim != null) st.Anim.speed = 0.92f + 0.16f * Quirk(r.Name, 3);
            if (st.Anim == null || Time.time < st.OneShotUntil) return;
            if (r.Current != null && r.Current.Done)
            {
                // finished research waiting to be confirmed: stands idle and waves you over now and then
                if (st.State == "Idle" && Time.time >= st.NextWave) { PlayOnce(All.IndexOf(st), "Wave", 1.8f); st.NextWave = Time.time + 1.8f + DoneWaveEvery; return; }
                if (st.State != "Idle") { st.State = "Idle"; st.Anim.CrossFade("Idle", 0.3f); if (st.NextWave < Time.time) st.NextWave = Time.time + 1f; }
                return;
            }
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
}
