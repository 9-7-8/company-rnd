using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GameNetcodeStuff;
using LethalLib.Modules;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    // Battery guns: firing, hits on the host, stun/shrink, beams and their sounds. See Weapons.cs.
    internal static partial class Weapons
    {
        // ---------------- battery guns ----------------
        public static AudioClip ShotClip, ZapClip, EmptyClip;
        static readonly int EnemyMask = 1 << 19; // the game's "Enemies" layer

        /// <summary>Battery used per shot: 25% less per cooldown level (TECH-TREE: the battery is the magazine).</summary>
        public static float Cost(GearDef g, int lvl) => Mathf.Max(0.0001f, g.Battery * Mathf.Pow(0.75f, Rules.Steps(g.Id, "cooldown", lvl)));
        public static int Shots(GearDef g, int lvl) => Mathf.FloorToInt(1f / Cost(g, lvl) + 0.001f);
        /// <summary>Is there enough charge for a shot? The tiny margin is for rounding: 25 shots of 4% should all fit in a full charge.</summary>
        public static bool CanFire(float charge, float cost) => charge >= cost * 0.998f;

        public static void Fire(GearItem it, PlayerControllerB p, GearDef g, GearProgress prog)
        {
            var bat = it.insertedBattery;
            float cost = Cost(g, prog.CooldownLevel);
            float charge = bat == null ? 0f : it.Exact.Now(bat.charge);
            if (bat == null || bat.empty || !CanFire(charge, cost))
            {
                if (EmptyClip != null) p.itemAudio?.PlayOneShot(EmptyClip);
                Tips.About(g.Name, "Battery empty. Charge it on the ship.");
                return;
            }
            TestLog.Log("GUN", $"gear={it.GearId} battery_before={bat.charge:0.000} cost={cost:0.000}");
            charge = Mathf.Max(0f, charge - cost);
            bool empty = charge <= 0.001f;
            if (empty) charge = 0f;
            bat.charge = charge; bat.empty = empty;
            // The game sends the charge as a whole percentage, and that replaces the battery on every player's game, including
            // this one. Never 0 unless it's really empty: the game wouldn't let you use it, even with a shot left.
            int percent = empty ? 0 : Mathf.Max(1, Mathf.RoundToInt(charge * 100f));
            it.Exact.Sent(charge, percent);
            it.SyncBatteryServerRpc(percent);
            bat = it.insertedBattery; // on the host, that has just replaced it
            bat.charge = charge; bat.empty = empty;
            var clip = it.GearId == "smg" ? ShotClip : ZapClip;
            if (clip != null) p.itemAudio?.PlayOneShot(clip, it.GearId == "smg" ? 0.45f : 0.8f);

            int raw = Mathf.Max(1, prog.EffectLevel);
            float lvl = Rules.Effect(it.GearId, raw);
            float range = it.GearId == "smg" ? 30f : 25f;
            var e = Aim(p, range);
            TestLog.Log("GUN", $"gear={it.GearId} target={TestLog.E(e)} battery_after={bat.charge:0.000}");
            if (it.GearId == "smg")
            {
                // muzzle flash, seen by everyone
                var cam = p.gameplayCamera.transform;
                var muzzle = it.transform.position + cam.forward * 0.65f;
                Net.Send(new Request { Type = "beam", GearId = "smg", Pos = new[] { muzzle.x, muzzle.y, muzzle.z, muzzle.x, muzzle.y, muzzle.z } });
            }
            else
            {
                // the beam: to the enemy hit, or to whatever wall is in the way
                var cam = p.gameplayCamera.transform;
                var from = it.transform.position + cam.forward * 0.25f;
                var to = e != null ? e.transform.position + Vector3.up * 0.8f
                    : Physics.Raycast(cam.position, cam.forward, out var wh, range, StartOfRound.Instance.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore) ? wh.point : cam.position + cam.forward * range;
                Net.Send(new Request { Type = "beam", GearId = it.GearId, Pos = new[] { from.x, from.y, from.z, to.x, to.y, to.z } });
            }
            if (e == null) return;
            switch (it.GearId)
            {
                case "smg": e.HitEnemyOnLocalClient(1, p.gameplayCamera.transform.forward, p, true, -1); break;
                case "arc": e.HitEnemyOnLocalClient(Rules.Whole(1 + lvl), p.gameplayCamera.transform.forward, p, true, -1); break;
            }
            Net.Send(new Request { Type = "use", GearId = it.GearId, Value = raw, Pos = new[] { e.transform.position.x, e.transform.position.y, e.transform.position.z, 0f }, Name = e.NetworkObjectId.ToString() });
        }

        /// <summary>The enemy under the crosshair, if no wall is in the way. Internal for the self-test (0.19.4).</summary>
        internal static EnemyAI Aim(PlayerControllerB p, float range)
        {
            var cam = p.gameplayCamera.transform;
            int walls = StartOfRound.Instance.collidersAndRoomMaskAndDefault;
            float wallAt = Physics.Raycast(cam.position, cam.forward, out var w, range, walls, QueryTriggerInteraction.Ignore) ? w.distance : range;
            foreach (var h in Physics.SphereCastAll(cam.position, 0.3f, cam.forward, wallAt, EnemyMask, QueryTriggerInteraction.Collide).OrderBy(h => h.distance))
            {
                var det = h.collider.GetComponent<EnemyAICollisionDetect>();
                if (det?.mainScript != null && !det.mainScript.isEnemyDead) return det.mainScript;
            }
            return null;
        }

        /// <summary>Host: what a battery gun does to the enemy it hit.</summary>
        public static void OnHostHit(Request r)
        {
            if (!ulong.TryParse(r.Name, out var id) || !NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(id, out var no)) return;
            var e = no.GetComponent<EnemyAI>();
            if (e == null || e.isEnemyDead) return;
            float lvl = Rules.Effect(r.GearId, Mathf.Max(1, r.Value));
            TestLog.Log("GUN", $"host_hit gear={r.GearId} enemy={TestLog.E(e)} lvl={lvl}");
            switch (r.GearId)
            {
                case "smg": StunAll(e, 0.5f); break;                 // flinch: most enemies back off
                case "arc": StunAll(e, 1.5f + 0.5f * lvl); break;
                case "freeze": FreezeRay.OnHostHit(e, lvl); break; // chill, then shatter
                case "shrink":
                    Net.NoticeAllRaw(new Reply { Type = "shrink", NetId = id, Slot = Mathf.RoundToInt(15 + 10 * lvl) });
                    break;
            }
        }

        /// <summary>Host: stun an enemy in every player's game (its AI may run on any of them).</summary>
        public static void StunAll(EnemyAI e, float seconds)
        {
            if (e == null) return;
            Net.NoticeAllRaw(new Reply { Type = "stun", NetId = e.NetworkObjectId, Pos = new[] { seconds, 0f, 0f, 0f } });
        }

        /// <summary>This player's game: stun it, even right after another stun (the game ignores stuns for a moment otherwise).</summary>
        public static void StunHere(EnemyAI e, float seconds)
        {
            if (e == null || e.isEnemyDead) return;
            e.postStunInvincibilityTimer = -1f; // the game only accepts a stun while this is below 0 (0 blocked every stun, 2026-11-27)
            e.SetEnemyStunned(true, seconds, null);
        }
        public static void StunHere(ulong id, float seconds)
        {
            if (NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(id, out var no)) StunHere(no.GetComponent<EnemyAI>(), seconds);
        }

        /// <summary>Every player's game: shrink an enemy to half size for a while. Shrinking it again only adds time.</summary>
        public static void Shrink(ulong id, int seconds)
        {
            if (!NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(id, out var no)) return;
            var e = no.GetComponent<EnemyAI>();
            if (e == null) return;
            bool running = Shrunk.ContainsKey(id);
            Shrunk[id] = Time.time + seconds;
            if (!running) StartOfRound.Instance.StartCoroutine(ShrinkFor(e, id));
        }
        public static readonly Dictionary<ulong, float> Shrunk = new Dictionary<ulong, float>();
        public static bool IsShrunk(EnemyAI e) => e != null && Shrunk.TryGetValue(e.NetworkObjectId, out var until) && Time.time < until;

        static IEnumerator ShrinkFor(EnemyAI e, ulong id)
        {
            var t = e.transform; var full = t.localScale;
            TestLog.Log("SHRINK", $"start enemy={TestLog.E(e)} scale={full.x:0.00}");
            for (float k = 0; k < 1f; k += Time.deltaTime * 3f) { if (t == null) { Shrunk.Remove(id); yield break; } t.localScale = full * Mathf.Lerp(1f, 0.5f, k); yield return null; }
            while (e != null && !e.isEnemyDead && Shrunk.TryGetValue(id, out var until) && Time.time < until)
            {
                // the enemy sets its own speed every frame; whichever game runs its AI slows it again right after
                if (e.agent != null && e.IsOwner) e.agent.speed = Mathf.Min(e.agent.speed, 2.5f);
                yield return null;
            }
            if (t != null) t.localScale = full;
            Shrunk.Remove(id);
            TestLog.Log("SHRINK", $"end enemy={TestLog.E(e)}");
        }

        /// <summary>Every player's game: a jagged beam of light for a ray gun's shot (like the zap gun's, in the gun's colour).</summary>
        public static void Beam(string gearId, float[] p)
        {
            if (gearId == "smg") { MuzzleFlash(new Vector3(p[0], p[1], p[2])); return; }
            if (gearId == "stim") { GearUse.StimBurst(new Vector3(p[0], p[1], p[2])); return; }
            var col = gearId == "freeze" ? new Color(0.35f, 0.75f, 1f) : gearId == "shrink" ? new Color(1f, 0.3f, 0.9f) : new Color(0.4f, 1f, 0.45f);
            var mat = Lidar.Glow(col);
            if (mat == null) return;
            var from = new Vector3(p[0], p[1], p[2]); var to = new Vector3(p[3], p[4], p[5]);
            var go = new GameObject("CompanyRnD.Beam");
            var lr = go.AddComponent<LineRenderer>();
            lr.sharedMaterial = mat; lr.widthMultiplier = 0.05f; lr.useWorldSpace = true;
            lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            StartOfRound.Instance.StartCoroutine(Crackle(lr, from, to, 0.25f));
        }

        /// <summary>A quick yellow flash: a burst of glowing dots and a light, gone in a blink.</summary>
        static void MuzzleFlash(Vector3 at)
        {
            var col = new Color(1f, 0.8f, 0.3f);
            var mat = Lidar.Glow(col);
            var go = new GameObject("CompanyRnD.MuzzleFlash"); go.transform.position = at;
            if (mat != null)
            {
                var pts = new List<Vector3>(); for (int i = 0; i < 14; i++) pts.Add(Random.insideUnitSphere * 0.07f);
                go.AddComponent<MeshFilter>().sharedMesh = Lidar.Dots(pts, 0.03f);
                var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = mat; mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            // a copy of the game's own helmet light, so it lights up the room the way the game's lights do
            var helmet = StartOfRound.Instance?.localPlayerController?.allHelmetLights?.FirstOrDefault();
            if (helmet != null)
            {
                var l = Object.Instantiate(helmet.gameObject, go.transform, false).GetComponent<Light>();
                l.transform.localPosition = Vector3.zero; l.type = LightType.Point; l.color = col; l.range = 6f; l.enabled = true;
                l.gameObject.SetActive(true);
            }
            Object.Destroy(go, 0.06f);
        }

        static IEnumerator Crackle(LineRenderer lr, Vector3 from, Vector3 to, float seconds)
        {
            int n = Mathf.Clamp(Mathf.CeilToInt(Vector3.Distance(from, to) / 0.6f), 4, 40);
            lr.positionCount = n;
            float end = Time.time + seconds;
            while (lr != null && Time.time < end)
            {
                for (int i = 0; i < n; i++)
                {
                    float t = i / (n - 1f);
                    var jitter = i == 0 || i == n - 1 ? Vector3.zero : Random.insideUnitSphere * 0.12f;
                    lr.SetPosition(i, Vector3.Lerp(from, to, t) + jitter);
                }
                yield return new WaitForSeconds(0.04f);
            }
            if (lr != null) Object.Destroy(lr.gameObject);
        }

        /// <summary>Sounds borrowed from the vanilla shotgun and zap gun once the game's items exist.</summary>
        public static void BorrowSounds()
        {
            var mine = TrapItems.Prefab<Landmine>()?.GetComponentInChildren<Landmine>(true);
            if (mine != null) GearUse.JamClip = mine.mineDeactivate;
            var all = StartOfRound.Instance?.allItemsList?.itemsList;
            if (all == null) return;
            var sg = all.FirstOrDefault(i => i?.spawnPrefab?.GetComponent<ShotgunItem>() != null)?.spawnPrefab.GetComponent<ShotgunItem>();
            if (sg != null && sg.gunShootSFX != null && sg.gunShootSFX.Length > 0) ShotClip = sg.gunShootSFX[0];
            var zap = all.FirstOrDefault(i => i?.spawnPrefab?.GetComponent<PatcherTool>() != null)?.spawnPrefab.GetComponent<PatcherTool>();
            if (zap != null)
            {
                if (zap.beginShockClips != null && zap.beginShockClips.Length > 0) ZapClip = zap.beginShockClips[0];
                EmptyClip = zap.outOfBatteriesClip;
            }
        }
    }
}
