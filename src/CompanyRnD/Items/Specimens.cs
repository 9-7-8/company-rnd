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
    internal static partial class Specimens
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

        public static AudioClip JesterTune;
        public static void BorrowSounds()
        {
            var jester = StartOfRound.Instance?.levels?.SelectMany(l => (l?.Enemies ?? new List<SpawnableEnemyWithRarity>()).Concat(l?.OutsideEnemies ?? new List<SpawnableEnemyWithRarity>()))
                .Select(s => s?.enemyType?.enemyPrefab?.GetComponent<JesterAI>()).FirstOrDefault(j => j != null);
            if (jester != null) JesterTune = jester.popGoesTheWeaselTheme;
        }
    }
}
