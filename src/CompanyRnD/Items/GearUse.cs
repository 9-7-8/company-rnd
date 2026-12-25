using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GameNetcodeStuff;
using UnityEngine;

namespace CompanyRnD
{
    internal static class GearUse
    {
        public static AudioClip HornClip, StimClip;

        /// <summary>Every player's game: a quick burst of green sparks around someone who used a Stim Shot.</summary>
        public static void StimBurst(Vector3 at)
        {
            var mat = Lidar.Glow(new Color(0.45f, 1f, 0.4f)); if (mat == null) return;
            var go = new GameObject("CompanyRnD.Stim"); go.transform.position = at;
            var pts = new List<Vector3>(); for (int i = 0; i < 40; i++) pts.Add(Random.onUnitSphere * Random.Range(0.3f, 0.7f));
            var mesh = Lidar.Dots(pts, 0.035f);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = mat; mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            StartOfRound.Instance.StartCoroutine(Expand(go, mesh));
        }

        static IEnumerator Expand(GameObject go, Mesh mesh)
        {
            for (float t = 0f; t < 0.6f && go != null; t += Time.deltaTime) { go.transform.localScale = Vector3.one * (1f + t * 2.5f); yield return null; }
            if (go != null) Object.Destroy(go);
            Object.Destroy(mesh);
        }

        /// <summary>Uses per charge or per refill come from the duration track: 1, 3, 5, ... For gear that recharges,
        /// unlimited once it's permanent (it never needs the charger). Gear that takes store ammo stops at 21 a refill, so
        /// ammo keeps its point (money buys gear); a save past that gets 21.</summary>
        public static int UsesFor(string gearId, int durationLevel)
        {
            float steps = Rules.Steps(gearId, TrackId.Duration, durationLevel);
            if (Ammo.TakesAmmo(gearId)) return Rules.Whole(1f + 2f * Mathf.Min(steps, MaxAmmoSteps));
            return steps >= Research.Permanent ? int.MaxValue : Rules.Whole(1f + 2f * steps);
        }
        /// <summary>The last duration step for gear that takes ammo: 21 uses a refill.</summary>
        public const int MaxAmmoSteps = Research.Permanent - 1;

        public static void Use(GearItem it)
        {
            var p = it.playerHeldBy;
            var g = Catalog.Get(it.GearId);
            if (!Rules.On(it.GearId))
            {
                Tips.About(g?.Name, "The host has turned this item off.");
                TestLog.Log("USE", $"gear={it.GearId} blocked=turned_off");
                return;
            }
            var prog = Store.S.Progress(it.GearId);
            int raw = Mathf.Max(1, prog.EffectLevel);      // the researched level (what's sent to the host)
            float lvl = Rules.Effect(it.GearId, raw);      // what it gives here
            if (it.UsesLeft < 0) it.UsesLeft = UsesFor(it.GearId, prog.DurationLevel);
#if DEBUG
            TestLog.Log("USE", $"gear={it.GearId} lvl={lvl} uses_before={it.UsesLeft} unlimited={Store.S.DebugUnlimited} at={TestLog.P(p.transform.position)} inside={p.isInsideFactory} cooling={(Time.time < it.NextUse)}");
#endif
            if (g != null && g.Battery > 0)
            {
                // battery guns: no uses, just a short wait between shots
                if (Time.time < it.NextUse) return;
                it.NextUse = Time.time + g.Cooldown;
                Weapons.Fire(it, p, g, prog);
                return;
            }
            if (Time.time < it.NextUse)
            {
                Tips.About(g?.Name, $"Recharging: {it.NextUse - Time.time:0.#} s.");
                TestLog.Log("USE", $"gear={it.GearId} blocked=cooldown seconds_left={it.NextUse - Time.time:0.0}");
                return;
            }
            // empty gear stays in the hand; it reloads from carried ammo, or waits for the ship's charger
            if (it.UsesLeft == 0)
            {
                if (Ammo.TakesAmmo(it.GearId)) Ammo.TryReload(p, it, it.GearId);
                else Tips.About(g?.Name, Ammo.EmptyText(it.GearId));
                it.NextUse = Time.time + 1f; // a reload waits for the host's answer
                TestLog.Log("USE", $"gear={it.GearId} empty ammo={Ammo.TakesAmmo(it.GearId)}");
                return;
            }
            it.StartCooldown(Research.CooldownFor(g, prog.CooldownLevel));

            // the Specimen Jar only gets used up when there's something to catch
            EnemyAI jarTarget = null;
            if (it.GearId == "jar" && !Specimens.CanJar(p, lvl, out jarTarget, out var why))
            {
                Tips.About(g?.Name, why);
                TestLog.Log("JAR", $"no_catch reason=\"{why}\"");
                it.NextUse = Time.time + 1f; // a reload waits for the host's answer
                return;
            }

            // the Relay Beacon's first use only marks the spot, and costs nothing
            if (it.GearId == "relay" && !it.HasMark)
            {
                it.HasMark = true; it.Mark = p.transform.position; it.MarkInside = p.isInsideFactory;
                Tips.About(g?.Name, "Spot marked. Use it again to come back here.");
                TestLog.Log("RELAY", $"marked at={TestLog.P(it.Mark)} inside={it.MarkInside}");
                return;
            }

            // spend a use first, before anything moves the player or drops their items (an empty item stays)
            var at = p.transform.position; var fwd = p.transform.forward;
#if DEBUG
            if (!Store.S.DebugUnlimited)
#endif
                if (it.UsesLeft != int.MaxValue) it.UsesLeft--;
            bool gone = it.UsesLeft <= 0;
            Net.Send(new Request { Type = "spend", Name = it.NetworkObjectId.ToString() }); // the host keeps the real count
            switch (it.GearId)
            {
                case "recall": Recall(p, lvl); break;
                case "relay": Relay(p, lvl, it.Mark, it.MarkInside); break;
                case "lidar": Lidar.Pulse(p.gameplayCamera.transform.position, lvl); break;
                case "jammer": EffectsHud.Start("jammer", JamSeconds(lvl), lvl); Net.Send(new Request { Type = "use", GearId = "jammer", Value = raw, Pos = V(at) }); break;
                case "scare":
                    if (HornClip != null && p.itemAudio != null) p.itemAudio.PlayOneShot(HornClip);
                    Net.Send(new Request { Type = "use", GearId = "scare", Value = raw, Pos = V(at) });
                    break;
                case "stim":
                    p.StartCoroutine(Stim(p, lvl));
                    // feedback: a hiss, a jolt, a wobble, and green sparks everyone sees
                    if (StimClip != null && p.itemAudio != null) p.itemAudio.PlayOneShot(StimClip);
                    HUDManager.Instance?.ShakeCamera(ScreenShakeType.Small);
                    p.drunkness = Mathf.Max(p.drunkness, 0.35f);
                    Net.Send(new Request { Type = "beam", GearId = "stim", Pos = new[] { at.x, at.y + 1.2f, at.z, at.x, at.y, at.z } });
                    break;
                case "flare": Net.Send(new Request { Type = "use", GearId = "flare", Value = raw, Pos = V(at + fwd * 0.6f) }); break;
                case "mine": Net.Send(new Request { Type = "use", GearId = "mine", Value = raw, Pos = V(at + fwd * 1.2f) }); break;
                case "jar": Net.Send(new Request { Type = "use", GearId = "jar", Value = raw, Pos = V(at), Name = jarTarget.NetworkObjectId.ToString() }); break;
                case "sporebomb":
                case "slimetrap":
                case "stasis":
                case "decoy":
                    Net.Send(new Request { Type = "use", GearId = it.GearId, Value = raw, Pos = V(at + fwd * (it.GearId == "sporebomb" ? 0f : 1.2f)) }); break;
                case "cloak":
                    Net.Send(new Request { Type = "use", GearId = "cloak", Value = raw, Pos = V(at), Slot = (int)p.playerClientId });
                    Tips.About(g?.Name, $"Enemies can't see you for {Specimens.CloakSeconds(lvl):0} s.");
                    break;
                case "hook": Specimens.Hook(p, lvl); break;
            }
            TestLog.Log("USE", $"gear={it.GearId} done uses_after={it.UsesLeft} gone={gone} cooldown={Research.CooldownFor(g, prog.CooldownLevel):0.0}");
            if (gone) Tips.About(g?.Name, Ammo.EmptyText(it.GearId));
            it.RefreshTips(); // the count at the top right
        }

        /// <summary>Back to the spot the Relay Beacon marked. Level 1 drops what you carry; level 2+ keeps it.</summary>
        static void Relay(PlayerControllerB p, float lvl, Vector3 to, bool inside)
        {
            if (lvl < 2) p.DropAllHeldItemsAndSyncNonexact();
            p.isInsideFactory = inside;
            StartOfRound.Instance.SwitchIsInsideFactoryRpc((int)p.playerClientId, inside);
            bool inShip = StartOfRound.Instance.shipInnerRoomBounds != null && StartOfRound.Instance.shipInnerRoomBounds.bounds.Contains(to);
            p.isInElevator = inShip; p.isInHangarShipRoom = inShip;
            p.averageVelocity = 0f; p.velocityLastFrame = Vector3.zero;
            var was = p.transform.position;
            p.TeleportPlayer(to, false, 0f, false, true);
            TestLog.Log("RELAY", $"teleported from={TestLog.P(was)} to={TestLog.P(to)} inside={inside} kept_items={lvl >= 2}");
        }

        static float JamSeconds(float lvl) => 6f + 3f * lvl;
        static float[] V(Vector3 v) => new[] { v.x, v.y, v.z, 0f };

        /// <summary>Back to the ship, the way the ship teleporter does it. Level 1 drops what you carry; level 2+ keeps it.</summary>
        static void Recall(PlayerControllerB p, float lvl)
        {
            var sor = StartOfRound.Instance;
            if (lvl < 2) p.DropAllHeldItemsAndSyncNonexact();
            if (p.isInsideFactory) sor.SwitchIsInsideFactoryRpc((int)p.playerClientId, false);
            var to = sor.playerSpawnPositions != null && sor.playerSpawnPositions.Length > 0 ? sor.playerSpawnPositions[0].position : sor.middleOfShipNode.position;
            p.isInElevator = true; p.isInHangarShipRoom = true; p.isInsideFactory = false;
            p.averageVelocity = 0f; p.velocityLastFrame = Vector3.zero;
            var was = p.transform.position;
            p.TeleportPlayer(to, false, 0f, false, true);
            TestLog.Log("RECALL", $"teleported from={TestLog.P(was)} to={TestLog.P(to)} kept_items={lvl >= 2}");
        }

        static IEnumerator Stim(PlayerControllerB p, float lvl)
        {
            p.sprintMeter = 1f;
            float boost = 1f + 0.15f * lvl, t = 6f + 2f * lvl;
            TestLog.Log("STIM", $"speed_before={p.movementSpeed:0.00} boost={boost:0.00} seconds={t:0}");
            p.movementSpeed *= boost;
            EffectsHud.Start("stim", t, lvl);
            float until = Time.time + t;
            while (Time.time < until && p != null && !p.isPlayerDead) { p.sprintMeter = Mathf.Max(p.sprintMeter, 0.6f); yield return null; }
            if (p != null) p.movementSpeed /= boost;
        }

        // ---------------- host side ----------------
        public static void OnHost(Request r)
        {
            var at = new Vector3(r.Pos[0], r.Pos[1], r.Pos[2]);
            float lvl = Rules.Effect(r.GearId, Mathf.Max(1, r.Value));
            switch (r.GearId)
            {
                case "smg": case "arc": case "shrink": case "freeze": Weapons.OnHostHit(r); break;
                case "mine": Weapons.PlaceMine(at); break;
                case "jar": case "cloak": case "sporebomb": case "slimetrap": case "stasis": case "decoy": Specimens.OnHost(r); break;
                case "jammer":
                    {
                        float range = 12f + 4f * lvl, time = JamSeconds(lvl);
                        var turrets = Object.FindObjectsOfType<Turret>().Where(t => t.turretActive && Vector3.Distance(t.transform.position, at) < range).ToList();
                        var mines = Object.FindObjectsOfType<Landmine>().Where(m => m.mineActivated && Vector3.Distance(m.transform.position, at) < range).ToList();
                        TestLog.Log("JAMMER", $"range={range:0} seconds={time:0} turrets={turrets.Count} mines={mines.Count}");
                        foreach (var t in turrets) t.ToggleTurretServerRpc(false);
                        foreach (var m in mines) m.ToggleMineServerRpc(false);
                        Net.NoticeAllRaw(new Reply { Type = "jam", Pos = new[] { at.x, at.y, at.z, range, time } });
                        StartOfRound.Instance.StartCoroutine(Rearm(turrets, mines, time));
                        break;
                    }
                case "scare":
                    {
                        float range = 10f + 3f * lvl, time = 1.5f + 0.75f * lvl;
                        foreach (var e in Object.FindObjectsOfType<EnemyAI>())
                            if (!e.isEnemyDead && Vector3.Distance(e.transform.position, at) < range) Weapons.StunAll(e, time);
                        RoundManager.Instance.PlayAudibleNoise(at, 30f, 1f, 0, false, 0);
                        TestLog.Log("SCARE", $"range={range:0} stun={time:0.0} enemies_in_range={Object.FindObjectsOfType<EnemyAI>().Count(e => !e.isEnemyDead && Vector3.Distance(e.transform.position, at) < range)}");
                        break;
                    }
                case "flare":
                    Net.NoticeAllRaw(new Reply { Type = "flare", Pos = new[] { at.x, at.y, at.z, 60f + 30f * lvl } });
                    break;
            }
        }

        static IEnumerator Rearm(List<Turret> turrets, List<Landmine> mines, float after)
        {
            yield return new WaitForSeconds(after);
            foreach (var t in turrets) if (t != null) t.ToggleTurretServerRpc(true);
            foreach (var m in mines) if (m != null) m.ToggleMineServerRpc(true);
        }

        /// <summary>Every player's game: the Trap Jammer's feedback. A falling electronic whine, a yellow ring that sweeps
        /// out to its range, and a yellow ring around every turret and mine it shut off, for as long as they're off.</summary>
        public static void Jam(float[] p)
        {
            var at = new Vector3(p[0], p[1], p[2]); float range = p[3], time = p[4];
            var col = new Color(1f, 0.85f, 0.2f);
            var src = new GameObject("CompanyRnD.JamSound"); src.transform.position = at;
            var a = src.AddComponent<AudioSource>(); a.spatialBlend = 1f; a.maxDistance = 25f; a.rolloffMode = AudioRolloffMode.Linear;
            a.clip = JamClip ?? Weapons.ZapClip; a.pitch = 0.7f; if (a.clip != null) a.Play();
            Object.Destroy(src, 3f);
            StartOfRound.Instance.StartCoroutine(Sweep(at, range, col));
            foreach (var t in Object.FindObjectsOfType<Turret>()) if (Vector3.Distance(t.transform.position, at) < range) Marker(t.transform.position, col, time);
            foreach (var m in Object.FindObjectsOfType<Landmine>()) if (Vector3.Distance(m.transform.position, at) < range) Marker(m.transform.position, col, time);
        }
        public static AudioClip JamClip;

        static IEnumerator Sweep(Vector3 at, float range, Color col)
        {
            var mat = Lidar.Glow(col); if (mat == null) yield break;
            var go = new GameObject("CompanyRnD.JamRing"); go.transform.position = at + Vector3.up * 0.3f;
            var pts = new List<Vector3>(); for (int i = 0; i < 64; i++) { float k = i * Mathf.PI * 2f / 64f; pts.Add(new Vector3(Mathf.Cos(k), 0f, Mathf.Sin(k))); }
            go.AddComponent<MeshFilter>().sharedMesh = Lidar.Dots(pts, 0.04f);
            var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = mat; mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            for (float t = 0f; t < 0.6f && go != null; t += Time.deltaTime)
            {
                float r = Mathf.Lerp(0.5f, range, t / 0.6f);
                go.transform.localScale = new Vector3(r, 1f, r);
                yield return null;
            }
            if (go != null) { Object.Destroy(go.GetComponent<MeshFilter>().sharedMesh); Object.Destroy(go); }
        }

        static void Marker(Vector3 at, Color col, float seconds)
        {
            var mat = Lidar.Glow(col); if (mat == null) return;
            var go = new GameObject("CompanyRnD.Jammed"); go.transform.position = at + Vector3.up * 0.1f;
            var pts = new List<Vector3>(); for (int i = 0; i < 16; i++) { float k = i * Mathf.PI * 2f / 16f; pts.Add(new Vector3(Mathf.Cos(k) * 0.6f, 0f, Mathf.Sin(k) * 0.6f)); }
            var mesh = Lidar.Dots(pts, 0.04f);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = mat; mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Object.Destroy(go, seconds); Object.Destroy(mesh, seconds + 0.1f);
        }

        /// <summary>Every player's game: a bright red flare burning where it was dropped.</summary>
        public static void Flare(float[] pos)
        {
            var go = new GameObject("CompanyRnD.Flare");
            go.transform.position = new Vector3(pos[0], pos[1] + 0.2f, pos[2]);
            var light = go.AddComponent<Light>();
            light.type = LightType.Point; light.color = new Color(1f, 0.25f, 0.15f); light.range = 18f; light.intensity = 40f;
            var src = StartOfRound.Instance?.localPlayerController?.allHelmetLights?.FirstOrDefault();
            if (src != null)
            {
                // copy the game's own light setup so it actually shows up in its lighting
                Object.Destroy(go);
                go = Object.Instantiate(src.gameObject);
                go.name = "CompanyRnD.Flare";
                go.transform.position = new Vector3(pos[0], pos[1] + 0.2f, pos[2]);
                light = go.GetComponent<Light>();
                light.type = LightType.Point; light.color = new Color(1f, 0.25f, 0.15f); light.range = 18f; light.enabled = true;
                go.SetActive(true);
            }
            Object.Destroy(go, pos[3]);
        }
    }
}
