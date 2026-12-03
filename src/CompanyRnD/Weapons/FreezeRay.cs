using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>Freeze Ray, "chill, then shatter" (the user, 2026-11-27, so it isn't just a ranged zap gun):
    /// each hit chills an enemy and slows it more; enough hits in a row freeze it solid for a few seconds, and a frozen
    /// enemy takes double damage from anything. Chill wears off 6 s after the last hit.</summary>
    internal static class FreezeRay
    {
        public static int HitsToFreeze(float lvl) => Mathf.Max(2, 5 - Rules.Whole(lvl));
        public static float FrozenSeconds(float lvl) => 2f + lvl;
        public const float ChillFor = 6f;

        static readonly Dictionary<ulong, (int hits, float until)> chill = new Dictionary<ulong, (int, float)>(); // host's count
        static readonly Dictionary<ulong, (int hits, float until)> chilled = new Dictionary<ulong, (int, float)>(); // every game: slowing
        static readonly Dictionary<ulong, float> frozen = new Dictionary<ulong, float>();                          // every game: double damage

        /// <summary>Hit by the Freeze Ray at least once and still slowed (the self-test checks this).</summary>
        public static bool IsChilled(EnemyAI e) => e != null && (IsFrozen(e) || (chilled.TryGetValue(e.NetworkObjectId, out var c) && Time.time < c.until));
        public static bool IsFrozen(EnemyAI e) => e != null && frozen.TryGetValue(e.NetworkObjectId, out var until) && Time.time < until;

        /// <summary>Host: a Freeze Ray hit.</summary>
        public static void OnHostHit(EnemyAI e, float lvl)
        {
            ulong id = e.NetworkObjectId;
            int hits = chill.TryGetValue(id, out var c) && Time.time < c.until ? c.hits + 1 : 1;
            if (hits >= HitsToFreeze(lvl))
            {
                chill.Remove(id);
                float secs = FrozenSeconds(lvl);
                Weapons.StunAll(e, secs);
                Net.NoticeAllRaw(new Reply { Type = "frozen", NetId = id, Pos = new[] { secs, 0f, 0f, 0f } });
                TestLog.Log("FREEZE", $"frozen enemy={TestLog.E(e)} seconds={secs:0} after_hits={hits}");
                return;
            }
            chill[id] = (hits, Time.time + ChillFor);
            TestLog.Log("FREEZE", $"chill enemy={TestLog.E(e)} hits={hits}/{HitsToFreeze(lvl)}");
            Net.NoticeAllRaw(new Reply { Type = "chill", NetId = id, Slot = hits, Pos = new[] { (float)HitsToFreeze(lvl), 0f, 0f, 0f } });
        }

        /// <summary>Every game: slow it (wherever its AI runs) and show frost dots on it.</summary>
        public static void Chill(ulong id, int hits, float needed)
        {
            if (!NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(id, out var no)) return;
            var e = no.GetComponent<EnemyAI>(); if (e == null) return;
            bool running = chilled.ContainsKey(id) && Time.time < chilled[id].until;
            chilled[id] = (hits, Time.time + ChillFor);
            float share = Mathf.Clamp01(hits / Mathf.Max(1f, needed));
            Frost(e, 0.6f + share, ChillFor, new Color(0.55f, 0.85f, 1f));
            Blue(e, 0.25f + 0.5f * share); // bluer with every hit (the user, 2026-11-27: couldn't tell it was working)
            if (!running) StartOfRound.Instance.StartCoroutine(SlowWhileChilled(e, id));
        }

        public static void Freeze(ulong id, float seconds)
        {
            frozen[id] = Time.time + seconds;
            chilled.Remove(id);
            if (NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(id, out var no) && no.GetComponent<EnemyAI>() is EnemyAI e)
            {
                Frost(e, 2.2f, seconds, new Color(0.75f, 0.95f, 1f));
                Blue(e, 1f);
                StartOfRound.Instance.StartCoroutine(UnblueAfter(e, id, seconds));
            }
        }

        static IEnumerator SlowWhileChilled(EnemyAI e, ulong id)
        {
            float baseSpeed = -1f;
            while (e != null && !e.isEnemyDead && chilled.TryGetValue(id, out var c) && Time.time < c.until)
            {
                // enemies set their own speed every frame; this runs right after, in whichever game runs the AI
                if (e.IsOwner && e.agent != null)
                {
                    if (baseSpeed < 0f) baseSpeed = e.agent.speed;
                    e.agent.speed = Mathf.Min(e.agent.speed, Mathf.Max(0.5f, baseSpeed * (1f - 0.2f * c.hits)));
                    TestLog.Log("FREEZE", $"slowing enemy={TestLog.E(e)} speed={e.agent.speed:0.0} base={baseSpeed:0.0}", 2f, "slow" + id);
                }
                yield return null;
            }
            chilled.Remove(id);
            if (e != null && !IsFrozen(e)) Blue(e, 0f);
        }

        static IEnumerator UnblueAfter(EnemyAI e, ulong id, float seconds)
        {
            yield return new WaitForSeconds(seconds);
            if (e != null && !IsFrozen(e) && !chilled.ContainsKey(id)) Blue(e, 0f);
        }

        /// <summary>Tints a monster towards icy blue (0 = its own colours, 1 = frozen blue), per renderer, without
        /// touching the shared materials other monsters use.</summary>
        static void Blue(EnemyAI e, float amount)
        {
            if (e == null) return;
            var ice = new Color(0.45f, 0.75f, 1f);
            foreach (var r in e.GetComponentsInChildren<Renderer>())
            {
                if (r == null || !(r is MeshRenderer || r is SkinnedMeshRenderer)) continue;
                if (amount <= 0f) { r.SetPropertyBlock(null); continue; }
                var mat = r.sharedMaterial; if (mat == null) continue;
                var block = new MaterialPropertyBlock();
                if (mat.HasProperty("_BaseColor")) block.SetColor("_BaseColor", Color.Lerp(mat.GetColor("_BaseColor"), ice, amount));
                if (mat.HasProperty("_EmissiveColor")) block.SetColor("_EmissiveColor", ice * (0.6f * amount));
                r.SetPropertyBlock(block);
            }
        }

        /// <summary>Icy dots around the enemy for a while (more for more chill).</summary>
        static void Frost(EnemyAI e, float amount, float seconds, Color col)
        {
            var mat = Lidar.Glow(col); if (mat == null) return;
            var old = e.transform.Find("CompanyRnD.Frost"); if (old != null) Object.Destroy(old.gameObject);
            var go = new GameObject("CompanyRnD.Frost");
            go.transform.SetParent(e.transform, false);
            var pts = new List<Vector3>();
            int n = Mathf.RoundToInt(20 * amount);
            for (int i = 0; i < n; i++) { var v = Random.insideUnitCircle * 0.7f; pts.Add(new Vector3(v.x, Random.Range(0.1f, 1.6f), v.y)); }
            var mesh = Lidar.Dots(pts, 0.035f);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = mat; mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Object.Destroy(go, seconds); Object.Destroy(mesh, seconds + 0.1f);
        }

        /// <summary>Shatter: a frozen enemy takes double damage from any hit (shovel, knife, guns). Doubled where the hit
        /// starts, so every game applies the same number.</summary>
        [HarmonyPatch(typeof(EnemyAI), nameof(EnemyAI.HitEnemyOnLocalClient))]
        internal static class ShatterPatch
        {
            static void Prefix(EnemyAI __instance, ref int force)
            {
                if (!IsFrozen(__instance) || force <= 0) return;
                TestLog.Log("FREEZE", $"shatter enemy={TestLog.E(__instance)} force={force}->{force * 2}");
                force *= 2;
            }
        }
    }
}
