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
        static Material dotMat;

        public static float Range(int lvl) => 15f + 5f * lvl;
        public static float Seconds(int lvl) => 4f + 2f * lvl;

        public static void Pulse(Vector3 from, int lvl)
        {
            var mat = DotMaterial();
            if (mat == null) { Plugin.Log.LogWarning("LIDAR: no material for the dots"); return; }
            int rays = 600 + 200 * lvl;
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
            if (hits.Count == 0) return;
            var go = new GameObject("CompanyRnD.LidarDots");
            go.AddComponent<MeshFilter>().sharedMesh = Dots(hits, 0.045f);
            var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = mat;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mr.receiveShadows = false;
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
        static Mesh Dots(List<Vector3> pts, float s)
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

        /// <summary>A glowing cyan copy of one of our bundle materials (they already use the game's own Lit shader).</summary>
        static Material DotMaterial()
        {
            if (dotMat != null) return dotMat;
            Stations.FixShaders();
            var src = Stations.Bundle?.LoadAsset<Material>("Prop_TeleporterCore");
            if (src == null) return null;
            dotMat = new Material(src) { name = "CompanyRnD_LidarDot" };
            var cyan = new Color(0.3f, 0.95f, 1f);
            dotMat.SetTexture("_BaseColorMap", null); dotMat.SetColor("_BaseColor", cyan);
            dotMat.SetTexture("_EmissiveColorMap", null);
            dotMat.SetColor("_EmissiveColor", cyan * 6f); dotMat.SetColor("_EmissiveColorLDR", cyan);
            return dotMat;
        }
    }
}
