using System.Collections.Generic;
using System.Linq;
using GameNetcodeStuff;
using UnityEngine;

namespace CompanyRnD
{
    // Specimen gear: cloak, spore clouds and things placed in the world. See Specimens.cs.
    internal static partial class Specimens
    {
        // ---------------- specimen gear ----------------
        /// <summary>Bracken: players the enemies can't see right now (host), by client id.</summary>
        static readonly Dictionary<ulong, float> cloaked = new Dictionary<ulong, float>();
        /// <summary>Spore lizard: clouds enemies can't see into (host).</summary>
        static readonly List<(Vector3 at, float r, float until)> clouds = new List<(Vector3, float, float)>();

        /// <summary>Seconds left on this player's Shade Cloak, and in the spore cloud they're standing in (0 = none).</summary>
        public static float CloakLeft(PlayerControllerB p) => p != null && cloaked.TryGetValue(p.playerClientId, out var until) ? Mathf.Max(0f, until - Time.time) : 0f;
        public static float CoverLeft(PlayerControllerB p) => p == null ? 0f
            : clouds.Where(c => Vector3.Distance(p.transform.position, c.at) < c.r).Select(c => Mathf.Max(0f, c.until - Time.time)).DefaultIfEmpty(0f).Max();

        public static bool Unseen(PlayerControllerB p)
        {
            if (p == null) return false;
            if (cloaked.TryGetValue(p.playerClientId, out var until) && Time.time < until) return true;
            var pos = p.transform.position;
            foreach (var c in clouds) if (Time.time < c.until && Vector3.Distance(pos, c.at) < c.r) return true;
            return false;
        }

        public static float CloudRadius(float l) => 4f + l;
        public static float CloudSeconds(float l) => 10f + 5f * l;
        public static float SlimeSeconds(float l) => 20f + 10f * l;
        public static float HookReach(float l) => 10f + 4f * l;
        public static float CloakSeconds(float l) => 5f + 2.5f * l;
        public static float StasisSeconds(float l) => 8f + 4f * l;
        public static float DecoySeconds(float l) => 15f + 5f * l;

        /// <summary>Host: a specimen gear item was used.</summary>
        public static void OnHost(Request r)
        {
            var at = new Vector3(r.Pos[0], r.Pos[1], r.Pos[2]);
            int raw = Mathf.Max(1, r.Value); // the researched level is sent; each game works out what it gives
            float lvl = Rules.Effect(r.GearId, raw);
            switch (r.GearId)
            {
                case "jar": HostJar(r); return;
                case "cloak": Net.NoticeAllRaw(new Reply { Type = "cloak", NetId = (ulong)r.Slot, Pos = new[] { CloakSeconds(lvl), 0f, 0f, 0f } }); return;
            }
            float secs = r.GearId == "sporebomb" ? CloudSeconds(lvl) : r.GearId == "slimetrap" ? SlimeSeconds(lvl) : r.GearId == "decoy" ? DecoySeconds(lvl) : 600f;
            Net.NoticeAllRaw(new Reply { Type = "placed", Item = r.GearId, Slot = raw, NetId = ++placedCount, Pos = new[] { at.x, at.y, at.z, secs } });
        }
        static ulong placedCount;

        /// <summary>Every player's game: this player can't be seen for a while (enemy AI may run in any game).</summary>
        public static void Cloak(ulong clientId, float seconds) { cloaked[clientId] = Time.time + seconds; TestLog.Log("CLOAK", $"player={clientId} seconds={seconds:0.0}"); }

        /// <summary>Every player's game: a placed thing was used up (a Stasis Mine went off).</summary>
        public static void Gone(ulong id)
        {
            foreach (var t in Object.FindObjectsOfType<PlacedThing>()) if (t.Id == id) t.Until = 0f;
        }

        /// <summary>Every player's game: show a placed thing; the host also runs what it does.</summary>
        public static void Placed(string gearId, int rawLevel, float[] pos, ulong id)
        {
            float lvl = Rules.Effect(gearId, rawLevel);
            var at = new Vector3(pos[0], pos[1], pos[2]);
            if (Physics.Raycast(at + Vector3.up * 0.5f, Vector3.down, out var hit, 3f, StartOfRound.Instance.collidersAndRoomMaskAndDefault)) at = hit.point;
            float secs = pos[3];
            var go = new GameObject("CompanyRnD." + gearId);
            go.transform.position = at;
            Color col; List<Vector3> pts;
            switch (gearId)
            {
                case "sporebomb": col = new Color(0.55f, 1f, 0.35f); pts = Cloud(at + Vector3.up * 1f, CloudRadius(lvl), 260); break;
                case "slimetrap": col = new Color(0.3f, 1f, 0.5f); pts = Disc(at, 2.5f, 140); break;
                case "stasis": col = new Color(0.5f, 0.9f, 1f); pts = Ring(at, 0.6f, 40); pts.AddRange(Ring(at, 0.35f, 24)); pts.AddRange(Ring(at + Vector3.up * 0.15f, 0.6f, 40)); break;
                default: col = new Color(1f, 0.45f, 0.8f); pts = Ring(at, 0.4f, 30); break; // decoy
            }
            var mat = Lidar.Glow(col);
            if (mat != null)
            {
                var mf = go.AddComponent<MeshFilter>(); mf.sharedMesh = Lidar.Dots(pts.Select(p => p - at).ToList(), gearId == "sporebomb" ? 0.06f : 0.04f);
                var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = mat; mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            if (gearId == "decoy" && JesterTune != null)
            {
                var a = go.AddComponent<AudioSource>(); a.clip = JesterTune; a.loop = true; a.spatialBlend = 1f; a.maxDistance = 30f; a.rolloffMode = AudioRolloffMode.Linear; a.Play();
            }
            TestLog.Log("PLACED", $"gear={gearId} lvl={lvl} at={TestLog.P(at)} seconds={secs:0} id={id}");
            var b = go.AddComponent<PlacedThing>(); b.GearId = gearId; b.Level = lvl; b.Until = Time.time + secs; b.Id = id;
            if (gearId == "sporebomb") { clouds.RemoveAll(c => Time.time > c.until); clouds.Add((at, CloudRadius(lvl), Time.time + secs)); }
        }

        static List<Vector3> Cloud(Vector3 c, float r, int n) { var l = new List<Vector3>(); for (int i = 0; i < n; i++) l.Add(c + Random.insideUnitSphere * r * 0.8f); return l; }
        static List<Vector3> Disc(Vector3 c, float r, int n) { var l = new List<Vector3>(); for (int i = 0; i < n; i++) { var v = Random.insideUnitCircle * r; l.Add(c + new Vector3(v.x, 0.03f, v.y)); } return l; }
        static List<Vector3> Ring(Vector3 c, float r, int n) { var l = new List<Vector3>(); for (int i = 0; i < n; i++) { float a = i * Mathf.PI * 2f / n; l.Add(c + new Vector3(Mathf.Cos(a) * r, 0.05f, Mathf.Sin(a) * r)); } return l; }

        internal class PlacedThing : MonoBehaviour
        {
            public string GearId; public float Level, Until; public ulong Id; float next; bool fired;
            void LateUpdate()
            {
                // gone when its time is up, or when the ship leaves the moon
                if (Time.time > Until || StartOfRound.Instance == null || StartOfRound.Instance.inShipPhase)
                { var mf = GetComponent<MeshFilter>(); if (mf) Destroy(mf.sharedMesh); Destroy(gameObject); return; }
                var enemies = RoundManager.Instance?.SpawnedEnemies;
                if (enemies == null) return;
                if (GearId == "slimetrap")
                {
                    // every frame, in whichever game runs that enemy (enemies reset their own speed each frame)
                    foreach (var e in enemies)
                        if (e != null && e.IsOwner && !e.isEnemyDead && e.agent != null && Vector3.Distance(e.transform.position, transform.position) < 2.5f)
                        {
                            e.agent.speed = Mathf.Min(e.agent.speed, 1.2f);
                            TestLog.Log("SLIME", $"slowing enemy={TestLog.E(e)}", 2f, "slime" + e.NetworkObjectId);
                        }
                    return;
                }
                if (!Net.IsHost || fired || Time.time < next) return;
                next = Time.time + 0.2f;
                switch (GearId)
                {
                    case "stasis":
                        foreach (var e in enemies)
                            if (e != null && !e.isEnemyDead && Vector3.Distance(e.transform.position, transform.position) < 1.3f)
                            {
                                fired = true;
                                TestLog.Log("STASIS", $"triggered enemy={TestLog.E(e)} seconds={StasisSeconds(Level):0}");
                                Weapons.StunAll(e, StasisSeconds(Level));
                                Net.NoticeAllRaw(new Reply { Type = "placedgone", NetId = Id });
                                return;
                            }
                        break;
                    case "decoy":
                        RoundManager.Instance.PlayAudibleNoise(transform.position, 30f, 0.9f, 0, false, 0);
                        TestLog.Log("DECOY", $"noise at={TestLog.P(transform.position)} tune={(JesterTune != null)}", 5f);
                        next = Time.time + 1f;
                        break;
                }
            }
        }
    }
}
