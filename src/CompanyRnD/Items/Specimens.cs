using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GameNetcodeStuff;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>Specimens (TECH-TREE "Specimens"): the Specimen Jar catches small creatures (dead, stunned or shrunk;
    /// at effect level 3 anything small, even awake) and takes tissue samples from living big ones. Specimens and
    /// samples are research inputs for the specimen gear, which is placed or used here too.</summary>
    internal static class Specimens
    {
        internal class Kind { public string Key, Name; public string[] Enemy; public bool Big; public Color Tint = Color.white; public string Item => Big ? $"{Name} tissue sample" : $"{Name} specimen"; }
        public static readonly Kind[] Kinds =
        {
            new Kind { Key = "hoarder", Name = "Hoarding bug", Enemy = new[] { "hoarding bug", "hoarderbug" }, Tint = new Color(1f, 0.8f, 0.3f) },
            new Kind { Key = "spore", Name = "Spore lizard", Enemy = new[] { "puffer", "spore lizard" }, Tint = new Color(0.55f, 1f, 0.45f) },
            new Kind { Key = "blob", Name = "Hygrodere", Enemy = new[] { "blob", "hygrodere" }, Tint = new Color(0.35f, 1f, 0.85f) },
            new Kind { Key = "flea", Name = "Snare flea", Enemy = new[] { "centipede", "snare flea" }, Tint = new Color(0.95f, 0.75f, 0.55f) },
            new Kind { Key = "bracken", Name = "Bracken", Enemy = new[] { "flowerman", "bracken" }, Tint = new Color(0.85f, 0.3f, 0.3f) },
            new Kind { Key = "coil", Name = "Coil-head", Enemy = new[] { "spring", "coil-head", "coilhead" }, Tint = new Color(0.7f, 0.75f, 1f) },
            new Kind { Key = "jester", Name = "Jester", Enemy = new[] { "jester" }, Tint = new Color(1f, 0.45f, 0.9f) },
            new Kind { Key = "worm", Name = "Earth Leviathan", Big = true, Enemy = new[] { "earth leviathan", "sandworm" }, Tint = new Color(1f, 0.6f, 0.35f) },
            new Kind { Key = "giant", Name = "Forest Keeper", Big = true, Enemy = new[] { "forestgiant", "forest giant", "forest keeper" }, Tint = new Color(0.55f, 0.85f, 0.45f) },
            new Kind { Key = "oldbird", Name = "Old Bird", Big = true, Enemy = new[] { "radmech", "old bird" }, Tint = new Color(0.55f, 0.6f, 0.8f) },
            new Kind { Key = "dog", Name = "Eyeless dog", Big = true, Enemy = new[] { "mouthdog", "eyeless dog" }, Tint = new Color(1f, 0.4f, 0.4f) },
        };
        public static string ItemOf(string key) => Kinds.First(k => k.Key == key).Item;
        public static string[] TissueItems => Kinds.Where(k => k.Big).Select(k => k.Item).ToArray();

        public static Kind KindOf(EnemyAI e)
        {
            var n = (e?.enemyType?.enemyName ?? "").Trim().ToLowerInvariant();
            return n == "" ? null : Kinds.FirstOrDefault(k => k.Enemy.Contains(n));
        }

        /// <summary>The specimen and sample items: our jar model (or a vial for samples).</summary>
        public static void Register()
        {
            foreach (var k in Kinds)
            {
                var made = UsableItems.Make(null, k.Item, k.Big ? "Flask" : "Jar of pickles", k.Big ? "SampleVial" : "SpecimenJar",
                    k.Tint, scrap: true, rarity: 0, min: k.Big ? 60 : 40, max: k.Big ? 120 : 90, weight: k.Big ? 1.03f : 1.1f,
                    turn: k.Big ? new Vector3(-47f, 94f, 82f) : Vector3.zero);
                if (k.Big) made.Hold = "Easter egg"; // upright in the fingers
            }
        }

        // ---------------- the jar ----------------
        public static float Reach(float lvl) => 2.2f + 0.4f * lvl;

        /// <summary>Local: is there something to catch right in front? Explains why not, if not.</summary>
        public static bool CanJar(PlayerControllerB p, float lvl, out EnemyAI target, out string why)
        {
            target = null; why = "Nothing close enough to catch.";
            var cam = p.gameplayCamera.transform;
            float best = float.MaxValue;
            foreach (var e in RoundManager.Instance.SpawnedEnemies)
            {
                if (e == null) continue;
                var to = e.transform.position + Vector3.up * 0.4f - cam.position;
                float d = to.magnitude;
                if (d > Reach(lvl) + (KindOf(e)?.Big == true ? 2f : 0f) || Vector3.Angle(cam.forward, to) > 55f || d >= best) continue;
                best = d; target = e;
            }
            if (target == null) return false;
            var k = KindOf(target);
            if (k == null) { why = "The jar doesn't know what that is."; target = null; return false; }
            if (!Rules.ItemOn(k.Item)) { why = "The host has turned this specimen off."; target = null; return false; }
            if (k.Big)
            {
                if (target.isEnemyDead) { why = "Samples have to come from a living one."; target = null; return false; }
                if (sampled.Contains(target.NetworkObjectId)) { why = "You already took a sample from this one."; target = null; return false; }
                return true;
            }
            if (target.isEnemyDead || target.stunNormalizedTimer > 0f || Weapons.IsShrunk(target) || lvl >= 3) return true;
            why = "It's too lively. Stun it, shrink it or kill it first."; target = null; return false;
        }
        static readonly HashSet<ulong> sampled = new HashSet<ulong>();

        /// <summary>Host: catch it (or take a sample) and put the item at the player's feet.</summary>
        public static void HostJar(Request r)
        {
            if (!ulong.TryParse(r.Name, out var id) || !NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(id, out var no)) return;
            var e = no.GetComponent<EnemyAI>(); var k = KindOf(e);
            if (e == null || k == null || !Rules.ItemOn(k.Item)) return;
            var at = new Vector3(r.Pos[0], r.Pos[1], r.Pos[2]);
            TestLog.Log("JAR", $"host_catch enemy={TestLog.E(e)} kind={k.Key} big={k.Big} dead={e.isEnemyDead} stunned={e.stunNormalizedTimer > 0f} shrunk={Weapons.IsShrunk(e)}");
            if (k.Big)
            {
                if (e.isEnemyDead || !sampled.Add(id)) return;
                Net.NoticeAllRaw(new Reply { Type = "sampled", NetId = id });
                UsableItems.SpawnScrapByName(k.Item, at);
                TestLog.Log("JAR", $"sample_spawned item=\"{k.Item}\"");
                Net.NoticeAll($"Got a {k.Item}!");
                return;
            }
            UsableItems.SpawnScrapByName(k.Item, at);
            TestLog.Log("JAR", $"specimen_spawned item=\"{k.Item}\" enemy_removed=true");
            Net.NoticeAll($"Caught a {k.Name}!");
            if (e.NetworkObject.IsSpawned) e.NetworkObject.Despawn(true); // gone into the jar (works whoever runs its AI)
        }
        public static void MarkSampled(ulong id) => sampled.Add(id);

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

        // ---------------- Ceiling Hook: pulls you to where you're looking ----------------
        public static void Hook(PlayerControllerB p, float lvl)
        {
            var cam = p.gameplayCamera.transform;
            if (!Physics.Raycast(cam.position, cam.forward, out var hit, HookReach(lvl), StartOfRound.Instance.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore))
            { HUDManager.Instance?.DisplayTip("Ceiling Hook", "Nothing in reach to hook onto.", false, false, ""); TestLog.Log("HOOK", "no_anchor_in_reach"); return; }
            TestLog.Log("HOOK", $"anchor={TestLog.P(hit.point)} distance={hit.distance:0.0} reach={HookReach(lvl):0}");
            var item = p.currentlyHeldObjectServer;
            p.StartCoroutine(Rope(item != null ? item.transform : p.gameplayCamera.transform, hit.point, 1.4f, UsableItems.ClawOf(item)));
            var from = item != null ? item.transform.position : cam.position;
            Net.Send(new Request { Type = "beam", GearId = "hook", Slot = (int)p.playerClientId,
                Pos = new[] { from.x, from.y, from.z, hit.point.x, hit.point.y, hit.point.z } });
            p.StartCoroutine(PullAfter(p, hit.point + hit.normal * 0.6f, 0.15f));
        }

        static IEnumerator PullAfter(PlayerControllerB p, Vector3 to, float delay)
        {
            yield return new WaitForSeconds(delay); // let the rope reach first
            yield return Pull(p, to);
        }

        /// <summary>The rope: shoots out to the anchor, stays taut from the gun to the anchor, then snaps back.
        /// The shooter's follows their gun; other players see one from where it was fired.</summary>
        public static IEnumerator Rope(Transform gun, Vector3 anchor, float hold, Transform handClaw = null)
        {
            var mat = Lidar.Glow(new Color(0.55f, 0.5f, 0.45f), 0.4f); if (mat == null) yield break;
            var go = new GameObject("CompanyRnD.Rope");
            var lr = go.AddComponent<LineRenderer>();
            lr.sharedMaterial = mat; lr.widthMultiplier = 0.025f; lr.positionCount = 2; lr.useWorldSpace = true;
            lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            // the claw that flies is the gun's own claw (the user, 2026-11-27): it leaves the gun, and comes back to it
            GameObject claw; Mesh cm = null; Renderer[] hidden = null; Vector3 clawOffset = Vector3.zero;
            if (handClaw != null)
            {
                claw = Object.Instantiate(handClaw.gameObject, handClaw.position, handClaw.rotation);
                claw.transform.localScale = handClaw.lossyScale;
                claw.transform.SetParent(go.transform, true);
                if (gun != null) clawOffset = handClaw.position - gun.position;
                hidden = handClaw.GetComponentsInChildren<Renderer>();
                foreach (var r in hidden) r.enabled = false;
            }
            else
            {
                var clawMat = Lidar.Glow(new Color(0.8f, 0.8f, 0.85f), 1.5f);
                claw = new GameObject("Claw"); claw.transform.SetParent(go.transform, false);
                var pts = new List<Vector3>(); for (int i = 0; i < 3; i++) { float a = i * Mathf.PI * 2f / 3f; pts.Add(new Vector3(Mathf.Cos(a) * 0.08f, 0f, Mathf.Sin(a) * 0.08f)); }
                pts.Add(Vector3.zero);
                cm = Lidar.Dots(pts, 0.04f);
                claw.AddComponent<MeshFilter>().sharedMesh = cm;
                claw.AddComponent<MeshRenderer>().sharedMaterial = clawMat;
            }
            Vector3 From() => gun != null ? gun.position + (handClaw != null ? handClaw.position - gun.position : Vector3.zero) : anchor;
            // out
            for (float t = 0f; t < 0.15f; t += Time.deltaTime)
            {
                var tip = Vector3.Lerp(From(), anchor, t / 0.15f);
                lr.SetPosition(0, From()); lr.SetPosition(1, tip); claw.transform.position = tip;
                yield return null;
            }
            // taut while pulling
            for (float t = 0f; t < hold; t += Time.deltaTime)
            {
                lr.SetPosition(0, From()); lr.SetPosition(1, anchor); claw.transform.position = anchor;
                yield return null;
            }
            // back in
            for (float t = 0f; t < 0.15f; t += Time.deltaTime)
            {
                var tip = Vector3.Lerp(anchor, From(), t / 0.15f);
                lr.SetPosition(0, From()); lr.SetPosition(1, tip); claw.transform.position = tip;
                yield return null;
            }
            if (cm != null) Object.Destroy(cm);
            Object.Destroy(go);
            if (hidden != null) foreach (var r in hidden) if (r != null) r.enabled = true; // the claw is back on the gun
        }

        static IEnumerator Pull(PlayerControllerB p, Vector3 to)
        {
            float end = Time.time + 1.2f;
            while (Time.time < end && p != null && !p.isPlayerDead)
            {
                var d = to - p.transform.position;
                if (d.magnitude < 0.4f) break;
                p.thisController.Move(Vector3.ClampMagnitude(d, 18f * Time.deltaTime));
                p.fallValue = 0f; p.fallValueUncapped = 0f;
                yield return null;
            }
            if (p != null) { p.fallValue = 0f; p.fallValueUncapped = 0f; TestLog.Log("HOOK", $"pull_done at={TestLog.P(p.transform.position)} left_to_go={Vector3.Distance(p.transform.position, to):0.0}"); }
        }

        public static AudioClip JesterTune;
        public static void BorrowSounds()
        {
            var jester = StartOfRound.Instance?.levels?.SelectMany(l => (l?.Enemies ?? new List<SpawnableEnemyWithRarity>()).Concat(l?.OutsideEnemies ?? new List<SpawnableEnemyWithRarity>()))
                .Select(s => s?.enemyType?.enemyPrefab?.GetComponent<JesterAI>()).FirstOrDefault(j => j != null);
            if (jester != null) JesterTune = jester.popGoesTheWeaselTheme;
        }
    }
}
