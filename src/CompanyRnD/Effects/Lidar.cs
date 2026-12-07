using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>LIDAR Pulse: casts rays all around the player and marks every wall, floor and ceiling hit with a small
    /// glowing dot for a few seconds. All the dots are one mesh with one material (one draw call), so it stays cheap.
    /// Only the player who used it sees the dots.</summary>
    internal static class Lidar
    {

        public static float Range(float lvl) => 15f + 5f * lvl;
        public static float Seconds(float lvl) => 4f + 2f * lvl;

        public static void Pulse(Vector3 from, float lvl)
        {
            var mat = Glow(new Color(0.3f, 0.95f, 1f));
            if (mat == null) { Plugin.Log.LogWarning("LIDAR: no material for the dots"); return; }
            int rays = Mathf.Min(10000, 600 + Mathf.RoundToInt(200 * lvl)); // capped, so a big gain in the config can't stall the game
            float range = Range(lvl);
            int mask = StartOfRound.Instance != null ? StartOfRound.Instance.collidersAndRoomMaskAndDefault : ~0;
            var hits = new List<Vector3>(rays);
            float golden = Mathf.PI * (3f - Mathf.Sqrt(5f));
            for (int i = 0; i < rays; i++)
            {
                // evenly spread directions (Fibonacci sphere)
                float y = 1f - (i + 0.5f) * 2f / rays, r = Mathf.Sqrt(1f - y * y), a = golden * i;
                var dir = new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r);
                if (Physics.Raycast(from, dir, out var hit, range, mask, QueryTriggerInteraction.Ignore))
                    hits.Add(hit.point + hit.normal * 0.02f);
            }
            TestLog.Log("LIDAR", $"rays={rays} hits={hits.Count} range={range:0}");
            if (hits.Count == 0) return;
            var go = new GameObject("CompanyRnD.LidarDots");
            go.AddComponent<MeshFilter>().sharedMesh = Dots(hits, 0.045f);
            var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = mat;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mr.receiveShadows = false;
            EffectsHud.Start("lidar", Seconds(lvl), lvl);
            StartOfRound.Instance.StartCoroutine(FadeOut(go, Seconds(lvl)));
        }

        static IEnumerator FadeOut(GameObject go, float seconds)
        {
            float end = Time.time + seconds;
            while (go != null && Time.time < end)
            {
                // shrink the dots over the last second
                float left = end - Time.time;
                if (left < 1f) go.transform.localScale = Vector3.one; // mesh is in world space: just let it vanish at the end
                yield return null;
            }
            if (go != null) { Object.Destroy(go.GetComponent<MeshFilter>().sharedMesh); Object.Destroy(go); }
        }

        /// <summary>A small octahedron at every point, all in one mesh (8 triangles each).</summary>
        internal static Mesh Dots(List<Vector3> pts, float s)
        {
            var v = new List<Vector3>(pts.Count * 6); var t = new List<int>(pts.Count * 24);
            int[] faces = { 0, 2, 4, 2, 1, 4, 1, 3, 4, 3, 0, 4, 2, 0, 5, 1, 2, 5, 3, 1, 5, 0, 3, 5 };
            foreach (var p in pts)
            {
                int b = v.Count;
                v.Add(p + new Vector3(s, 0, 0)); v.Add(p + new Vector3(-s, 0, 0));
                v.Add(p + new Vector3(0, 0, s)); v.Add(p + new Vector3(0, 0, -s));
                v.Add(p + new Vector3(0, s, 0)); v.Add(p + new Vector3(0, -s, 0));
                foreach (var f in faces) t.Add(b + f);
            }
            var m = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            m.SetVertices(v); m.SetTriangles(t, 0); m.RecalculateNormals(); m.RecalculateBounds();
            return m;
        }

        static readonly Dictionary<Color, Material> glows = new Dictionary<Color, Material>();
        /// <summary>A glowing copy of one of our bundle materials in one colour (they already use the game's own Lit shader).</summary>
        internal static Material Glow(Color c) => Glow(c, 6f);
        static readonly Dictionary<(Color, float), Material> glowsBy = new Dictionary<(Color, float), Material>();
        internal static Material Glow(Color c, float emission)
        {
            if (emission != 6f)
            {
                if (glowsBy.TryGetValue((c, emission), out var d) && d != null) return d;
                var b = Glow(c, 6f); if (b == null) return null;
                d = new Material(b) { name = "CompanyRnD_Dim" };
                d.SetColor("_EmissiveColor", c * emission);
                glowsBy[(c, emission)] = d;
                return d;
            }
            if (glows.TryGetValue(c, out var m) && m != null) return m;
            Stations.FixShaders();
            var src = Stations.Bundle?.LoadAsset<Material>("Prop_TeleporterCore");
            if (src == null) return null;
            m = new Material(src) { name = "CompanyRnD_Glow" };
            m.SetTexture("_BaseColorMap", null); m.SetColor("_BaseColor", c);
            m.SetTexture("_EmissiveColorMap", null);
            m.SetColor("_EmissiveColor", c * 6f); m.SetColor("_EmissiveColorLDR", c);
            glows[c] = m;
            return m;
        }
    }
}
