using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BepInEx.Bootstrap;
using GameNetcodeStuff;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>Her answer: "a way for players to research it that each type of trap doesn't
    /// trigger on them, only on monsters". One research per trap type. Once researched,
    /// EVERY trap of that kind is safe, not only the ones the crew set down; spike roof traps and the modded traps in the
    /// Extermination Company Modpack get the same research.
    /// - Safe Turrets never aim at a player and shoot monsters instead.
    /// - Safe Landmines don't go off under players, monsters set them off, and their blast spares players.
    /// - Safe Spike Traps never crush a player; a laser-triggered one slams for monsters instead of players.
    /// - Other mods' traps (added only when that mod is installed; [Other mods] SafeModdedTraps turns them all off):
    ///   Surfaced's Big Bertha and Old Seamine (monsters set them off, the blast spares players), Bozoros's banana peels
    ///   (players don't slip; monsters slip and are stunned) and gullible writing (does nothing to players), and SCP-106's
    ///   corrosion traps (players pass through; other monsters are hurt).
    /// The Masked are treated exactly like players, and safe traps spare them too: while Extermination Crew
    /// says so (its Api.SafeTrapsSpareMasked, 0.4.44 or later, soft by reflection; off without it), every Masked (MaskedPlayerEnemy and
    /// anything made from it) is spared as a player is: no safe trap aims at it, goes off under it, slams for it, crushes it, trips it
    /// or hurts it, including Fair AI's turrets and mines and the modded mines' blasts.</summary>
    internal static class SafeTraps
    {
        public const string MineId = "safemine", TurretId = "safeturret", SpikeId = "safespike",
            BerthaId = "safebertha", SeamineId = "safeseamine", PeelId = "safebanana", WritingId = "safegullible", CorrosionId = "safecorrosion";
        const float Range = 30f, ShotEvery = 0.5f, LoseAfter = 1f, Refresh = 2f;
        const string SurfacedGuid = "Surfaced", BozorosGuid = "LethalMatt.Bozoros", Scp106Guid = "project_scp.scp_106";

        /// <summary>The modded projects that exist in this game (their mod is installed).</summary>
        internal static readonly List<string> ModdedIds = new List<string>();

        static readonly Dictionary<int, EnemyAI> targets = new Dictionary<int, EnemyAI>();
        static readonly Dictionary<int, float> lastSeen = new Dictionary<int, float>(), nextShot = new Dictionary<int, float>();
        static readonly HashSet<long> done = new HashSet<long>();   // (trap, enemy) pairs already handled
        static readonly HashSet<int> tamed = new HashSet<int>();     // Bozoros traps already made harmless here
        static Turret[] turrets = new Turret[0];
        static Landmine[] mines = new Landmine[0];
        static Component[] berthas = new Component[0], seamines = new Component[0], corrosions = new Component[0];
        static GameObject[] peels = new GameObject[0], writings = new GameObject[0];
        internal static EnemyAI LastSlip;   // the last monster that slipped on a banana peel here
        static readonly Dictionary<int, float> peelUsed = new Dictionary<int, float>();
        static float nextLook, nextRefresh;

        public static bool On(string gearId) => Rules.On(gearId) && Store.S.Gear.TryGetValue(gearId, out var p) && p != null && p.Unlocked;

        /// <summary>This trap's kind has been researched to leave players alone.</summary>
        public static bool Safe(Component trap, string gearId) => trap != null && On(gearId);

        static void Clear()
        {
            targets.Clear(); lastSeen.Clear(); nextShot.Clear(); done.Clear(); tamed.Clear(); peelUsed.Clear(); spared.Clear();
            turrets = new Turret[0]; mines = new Landmine[0];
            berthas = seamines = corrosions = new Component[0]; peels = writings = new GameObject[0];
        }

        /// <summary>Every frame on every client (Runner.Update).</summary>
        public static void Tick()
        {
            var sor = StartOfRound.Instance;
            if (sor == null || sor.inShipPhase || RoundManager.Instance == null) { if (turrets.Length > 0 || mines.Length > 0 || done.Count > 0) Clear(); return; }
            if (Time.time >= nextRefresh) Find();
            if (On(TurretId)) Turrets();
            if (Net.IsHost)
            {
                if (On(MineId)) foreach (var m in mines) MonsterTripsMine(m);
                if (berthas.Length > 0 && On(BerthaId)) foreach (var b in berthas) MonsterTripsModded(b, Modded.BerthaExplode, -1);
                if (seamines.Length > 0 && On(SeamineId)) foreach (var s in seamines) MonsterTripsModded(s, Modded.SeamineExplode, null);
                if (corrosions.Length > 0 && On(CorrosionId)) foreach (var c in corrosions) Corrode(c);
            }
            if (peels.Length > 0 && On(PeelId)) foreach (var p in peels) Peel(p);
            if (writings.Length > 0 && On(WritingId)) foreach (var w in writings) Tame(w);
        }

        /// <summary>Look for traps again on the next frame (a trap was just spawned).</summary>
        internal static void FindNow() => nextRefresh = 0f;

        /// <summary>Every 2 seconds: the traps there are now.</summary>
        static void Find()
        {
            nextRefresh = Time.time + Refresh;
            turrets = UnityEngine.Object.FindObjectsOfType<Turret>();
            mines = UnityEngine.Object.FindObjectsOfType<Landmine>();
            if (Modded.Bertha != null) berthas = UnityEngine.Object.FindObjectsOfType(Modded.Bertha).Cast<Component>().ToArray();
            if (Modded.Seamine != null) seamines = UnityEngine.Object.FindObjectsOfType(Modded.Seamine).Cast<Component>().ToArray();
            if (Modded.Corrosion != null) corrosions = UnityEngine.Object.FindObjectsOfType(Modded.Corrosion).Cast<Component>().ToArray();
            if (Modded.Attachable != null)
            {
                var all = NetworkManager.Singleton?.SpawnManager?.SpawnedObjectsList;
                if (all != null)
                {
                    peels = all.Where(n => n != null && n.name.StartsWith("BozorosBananaPeel")).Select(n => n.gameObject).ToArray();
                    writings = all.Where(n => n != null && n.name.StartsWith("GullibleWriting")).Select(n => n.gameObject).ToArray();
                }
            }
        }

        static IEnumerable<EnemyAI> Living() =>
            (RoundManager.Instance?.SpawnedEnemies ?? new List<EnemyAI>()).Where(e => e != null && !e.isEnemyDead && e.enemyType != null && !IsTrap(e) && !Spared(e));

        static Func<bool> ecSpare;
        static bool ecSpareLooked;

        /// <summary>A Masked that the safe traps spare like a player (Extermination Crew's Api.SafeTrapsSpareMasked).</summary>
        internal static bool Spared(EnemyAI e)
        {
            if (!(e is MaskedPlayerEnemy)) return false;
            if (!ecSpareLooked)
            {
                ecSpareLooked = true;
                var g = TypeFinder.Find("ExterminationCrew.Api")?.GetProperty("SafeTrapsSpareMasked", BindingFlags.Public | BindingFlags.Static)?.GetGetMethod();
                if (g != null) ecSpare = (Func<bool>)Delegate.CreateDelegate(typeof(Func<bool>), g);
            }
            try { return ecSpare != null && ecSpare(); }
            catch { return false; }
        }

        static bool SparedCollider(Collider c)
        {
            if (c == null) return false;
            var e = c.GetComponent<EnemyAICollisionDetect>()?.mainScript ?? c.GetComponentInParent<EnemyAICollisionDetect>()?.mainScript;
            return e != null && Spared(e);
        }

        static Func<EnemyType, bool> ecIsTrap;
        static bool ecLooked;

        /// <summary>A mob that can't move at all (the Vile Vending Machine, a Tour Bus) is a trap, not a monster (the owner's rule,
        /// for all her mods), by Extermination Crew's Api.IsTrap when it's installed (0.4.20 or later; soft, by reflection). A safe turret
        /// never fires at one (a shot Tour Bus explodes) and a trap never sets off a safe trap.</summary>
        static bool IsTrap(EnemyAI e)
        {
            if (!ecLooked)
            {
                ecLooked = true;
                var m = TypeFinder.Find("ExterminationCrew.Api")?.GetMethod("IsTrap", new[] { typeof(EnemyType) });
                if (m != null) ecIsTrap = (Func<EnemyType, bool>)Delegate.CreateDelegate(typeof(Func<EnemyType, bool>), m);
            }
            try { return ecIsTrap != null && ecIsTrap(e.enemyType); }
            catch { return false; }
        }

        /// <summary>A monster touching one of the trap's triggers (anywhere in its network object), or within a small
        /// radius of the trap.</summary>
        static EnemyAI MonsterOn(Component trap, Func<EnemyAI, bool> ok = null, float radius = 1.3f)
        {
            var root = trap.GetComponentInParent<NetworkObject>()?.transform ?? trap.transform;
            var triggers = root.GetComponentsInChildren<Collider>().Where(c => c.enabled && c.isTrigger).ToList();
            foreach (var e in Living())
            {
                if (ok != null && !ok(e)) continue;
                var at = e.transform.position;
                if (Vector3.Distance(at, trap.transform.position) < radius || triggers.Any(c => Touches(c, at) || Touches(c, at + Vector3.up * 0.6f)))
                    return e;
            }
            return null;
        }

        static bool Touches(Collider c, Vector3 at)
        {
            var b = c.bounds; b.Expand(0.6f);
            if (!b.Contains(at)) return false;
            if (c is MeshCollider mc && !mc.convex) return true;
            return Vector3.Distance(c.ClosestPoint(at), at) < 0.6f;
        }

        static bool Once(Component trap, EnemyAI e) => done.Add(((long)trap.GetInstanceID() << 32) ^ (uint)e.GetInstanceID());

        // ---------------- turrets ----------------
        static void Turrets()
        {
            bool look = Time.time >= nextLook;
            if (look) nextLook = Time.time + 0.25f;
            foreach (var t in turrets)
            {
                if (t == null) continue;
                int id = t.GetInstanceID();
                if (look) Look(id, t);
                targets.TryGetValue(id, out var e);
                if (!t.turretActive) continue;
                if (e != null && t.turretMode == TurretMode.Firing)
                {
                    // every client turns its own copy of the gun; the game's Update rotates the rod toward the compass
                    t.rotationSpeed = 95f;
                    t.turnTowardsObjectCompass.LookAt(Centre(e) - Vector3.up * 0.15f);
                }
                if (!Net.IsHost) continue;
                if (t.turretMode == TurretMode.Detection && e != null)
                {
                    t.SwitchTurretMode(2); t.SetToModeClientRpc(2);
                    TestLog.Log("TRAP", $"safeturret fires at=\"{e.enemyType?.enemyName}\"");
                }
                else if (t.turretMode == TurretMode.Firing)
                {
                    if (e == null) { if (Time.time - (lastSeen.TryGetValue(id, out var s) ? s : 0f) > LoseAfter) { t.SwitchTurretMode(0); t.SetToModeClientRpc(0); } }
                    else if (Time.time >= (nextShot.TryGetValue(id, out var n) ? n : 0f))
                    {
                        nextShot[id] = Time.time + ShotEvery;
                        e.HitEnemyOnLocalClient(1, (Centre(e) - t.aimPoint.position).normalized, null, true, -1);
                    }
                }
            }
        }

        /// <summary>The nearest living monster the turret can see within its swing.</summary>
        static void Look(int id, Turret t)
        {
            EnemyAI best = null; float bestDist = Range;
            var mask = StartOfRound.Instance.collidersAndRoomMask;
            foreach (var e in Living())
            {
                if (!e.enemyType.canDie) continue;
                var c = Centre(e);
                float d = Vector3.Distance(c, t.aimPoint.position);
                if (d >= bestDist || Vector3.Angle(c - t.centerPoint.position, t.forwardFacingPos.forward) > t.rotationRange) continue;
                if (Physics.Linecast(t.aimPoint.position, c, mask, QueryTriggerInteraction.Ignore)) continue;
                best = e; bestDist = d;
            }
            targets[id] = best;
            if (best != null) lastSeen[id] = Time.time;
        }

        static Vector3 Centre(EnemyAI e) => e.eye != null ? e.eye.position : e.transform.position + Vector3.up;

        // ---------------- landmines ----------------
        /// <summary>Host: a monster on a Safe Landmine sets it off (set-down ones already have Weapons.EnemyTripsMine).</summary>
        static void MonsterTripsMine(Landmine m)
        {
            if (m == null || m.hasExploded || !m.mineActivated || m.GetComponentInParent<Weapons.EnemyTripsMine>() != null) return;
            var e = MonsterOn(m, null, 1.3f);
            if (e == null || !Once(m, e)) return;
            m.ExplodeMineServerRpc();
            TestLog.Log("TRAP", $"safemine set off by=\"{e.enemyType.enemyName}\"");
        }

        /// <summary>A Safe Landmine's blast: the game's explosion, but players are skipped (each client hurts only the
        /// monsters it owns, as the game does).</summary>
        static void Blast(Landmine m)
        {
            m.mineAudio.pitch = UnityEngine.Random.Range(0.93f, 1.07f);
            m.mineAudio.PlayOneShot(m.mineDetonate, 1f);
            var at = m.transform.position + Vector3.up;
            var me = GameNetworkManager.Instance?.localPlayerController;
            if (me != null)
            {
                float d = Vector3.Distance(me.transform.position, at);
                if (d < 14f) HUDManager.Instance.ShakeCamera(ScreenShakeType.Big);
                else if (d < 25f) HUDManager.Instance.ShakeCamera(ScreenShakeType.Small);
            }
            var hurt = new HashSet<EnemyAI>();
            foreach (var c in Physics.OverlapSphere(at, 6f, 2621448, QueryTriggerInteraction.Collide))
            {
                float d = Vector3.Distance(at, c.transform.position);
                if (Physics.Linecast(at, c.transform.position + Vector3.up * 0.3f, out var hit, 1073742080, QueryTriggerInteraction.Ignore)
                    && (hit.collider.gameObject.layer == 30 || d > 4f)) continue;
                if (c.gameObject.layer == 21)
                {
                    var other = c.gameObject.GetComponentInChildren<Landmine>();
                    if (other != null && other != m && !other.hasExploded && d < 6f) other.StartCoroutine(other.TriggerOtherMineDelayed(other));
                }
                else if (c.gameObject.layer == 19)
                {
                    var e = c.gameObject.GetComponentInChildren<EnemyAICollisionDetect>()?.mainScript;
                    if (e != null && e.IsOwner && d < 4.5f && !Spared(e) && hurt.Add(e)) { e.HitEnemyOnLocalClient(6); e.HitFromExplosion(d); }
                }
            }
            TestLog.Log("TRAP", "safemine blast");
        }

        // ---------------- other mods' traps ----------------
        static void MonsterTripsModded(Component trap, MethodInfo explode, int? arg)
        {
            if (trap == null || explode == null || Modded.Exploded(trap)) return;
            var e = MonsterOn(trap);
            if (e == null || !Once(trap, e)) return;
            explode.Invoke(trap, arg.HasValue ? new object[] { arg.Value } : new object[0]);
            TestLog.Log("TRAP", $"{trap.GetType().Name} set off by=\"{e.enemyType.enemyName}\"");
        }

        /// <summary>Host: a monster (not SCP-106 itself) walking into a corrosion trap is hurt once.</summary>
        static void Corrode(Component trap)
        {
            if (trap == null) return;
            var e = MonsterOn(trap, x => x.enemyType.canDie && x.GetType().Name != "SCP106EnemyAI");
            if (e == null || !Once(trap, e)) return;
            e.HitEnemyOnLocalClient(1);
            TestLog.Log("TRAP", $"corrosion hurts=\"{e.enemyType.enemyName}\"");
        }

        /// <summary>A banana peel: harmless to players here; a monster on it slips (stunned for 2 s on the client that owns
        /// it), and the host then takes the peel away, as it does after a player slips.</summary>
        static void Peel(GameObject peel)
        {
            if (peel == null) return;
            Tame(peel);
            int id = peel.GetInstanceID();
            if (peelUsed.TryGetValue(id, out var at))
            {
                if (Net.IsHost && Time.time - at > 1f) { var no = peel.GetComponent<NetworkObject>(); if (no != null && no.IsSpawned) no.Despawn(true); peelUsed.Remove(id); }
                return;
            }
            var e = MonsterOn(peel.transform);
            if (e == null) return;
            if (e.IsOwner && e.enemyType.canBeStunned)
            {
                e.SetEnemyStunned(true, 2f);
                if (e.stunNormalizedTimer <= 0f) return; // the game refused (just spawned, or just stunned): try again next frame
            }
            peelUsed[id] = Time.time;
            var audio = peel.GetComponentsInChildren<AudioSource>().FirstOrDefault(a => a.clip != null);
            if (audio != null) audio.PlayOneShot(audio.clip);
            LastSlip = e;
            TestLog.Log("TRAP", $"banana peel slips=\"{e.enemyType.enemyName}\"");
        }

        /// <summary>Every client: a Bozoros trap's player effects (itolib's PlayerAttachable parts and its sensors and
        /// effects) stop, so it can't launch, grab or hurt a player.</summary>
        internal static void Tame(GameObject trap)
        {
            if (trap == null || !tamed.Add(trap.GetInstanceID())) return;
            int n = 0;
            foreach (var b in trap.GetComponentsInChildren<MonoBehaviour>(true))
            {
                var ns = b.GetType().Namespace ?? "";
                if (!ns.StartsWith("itolib.Behaviours")) continue;
                if (Modded.Attachable.IsInstanceOfType(b)) Modded.EnableAttaching?.Invoke(b, new object[] { false });
                if (!ns.EndsWith("Props")) b.enabled = false; // Props (LinecastPlacer) only places it
                n++;
            }
            TestLog.Log("TRAP", $"made harmless={trap.name} parts={n}");
        }

        /// <summary>Other mods' traps, found by type name in their own assembly (soft dependencies: nothing here runs
        /// unless the mod is installed).</summary>
        internal static class Modded
        {
            internal static Type Bertha, Seamine, Corrosion, Attachable;
            internal static MethodInfo BerthaExplode, SeamineExplode, EnableAttaching;
            static FieldInfo berthaDone, seamineDone;
            static bool patched;

            static Type Find(string guid, string asm, string name)
            {
                if (!Chainloader.PluginInfos.ContainsKey(guid)) return null;
                var t = TypeFinder.Find(name);
                return t != null && t.Assembly.GetName().Name == asm ? t : null;
            }

            internal static bool Exploded(Component trap) =>
                trap.GetType() == Bertha ? (bool)berthaDone.GetValue(trap) : trap.GetType() == Seamine && (bool)seamineDone.GetValue(trap);

            /// <summary>Once the game's item list is complete (OtherMods.AddModded): a project per modded trap whose mod is
            /// installed, and the patches that make them safe.</summary>
            internal static void Add(Harmony h)
            {
                Bertha = Find(SurfacedGuid, "Surfaced", "Bertha");
                Seamine = Find(SurfacedGuid, "Surfaced", "Seamine");
                Corrosion = Find(Scp106Guid, "SCP106", "SCP106.Scripts.SCP106Trap");
                Attachable = Chainloader.PluginInfos.ContainsKey(BozorosGuid) ? TypeFinder.Find("itolib.Behaviours.Networking.PlayerAttachable") : null;
                BerthaExplode = Bertha == null ? null : AccessTools.Method(Bertha, "ExplodeMineServerRpc", new[] { typeof(int) });
                SeamineExplode = Seamine == null ? null : AccessTools.Method(Seamine, "ExplodeMineServerRpc", new Type[0]);
                berthaDone = Bertha == null ? null : AccessTools.Field(Bertha, "hasExploded");
                seamineDone = Seamine == null ? null : AccessTools.Field(Seamine, "hasExploded");
                EnableAttaching = Attachable == null ? null : AccessTools.Method(Attachable, "EnableAttaching", new[] { typeof(bool) });
                if (BerthaExplode == null || berthaDone == null) Bertha = null;
                if (SeamineExplode == null || seamineDone == null) Seamine = null;
                if (EnableAttaching == null) Attachable = null;

                Project(Bertha != null, BerthaId, "Safe Big Berthas", "Surfaced's Big Bertha only goes off under monsters, and its blast spares players.", "explosive", 80, "big berthas ignore players");
                Project(Seamine != null, SeamineId, "Safe Seamines", "Surfaced's Old Seamine only goes off under monsters, and its blast spares players.", "explosive", 60, "seamines ignore players");
                Project(Attachable != null, PeelId, "Safe Banana Peels", "Bozoros's banana peels don't trip players; monsters slip on them instead.", "soft", 40, "monsters slip, players don't");
                Project(Attachable != null, WritingId, "Safe Gullible Writing", "Bozoros's gullible writing on the walls does nothing to players.", "chemical", 40, "the writing is just writing");
                Project(Corrosion != null, CorrosionId, "Safe Corrosion", "SCP-106's corrosion traps let players through and eat at other monsters instead.", "chemical", 80, "corrosion spares players");

                if (patched) return;
                patched = true;
                FairAi(h);
                try
                {
                    var noPlayer = new HarmonyMethod(typeof(Modded), nameof(NoPlayerPrefix));
                    var spare = new HarmonyMethod(typeof(Modded), nameof(SparePrefix));
                    var unspare = new HarmonyMethod(typeof(Modded), nameof(SparePostfix));
                    foreach (var t in new[] { Bertha, Seamine, Corrosion }.Where(t => t != null))
                        h.Patch(AccessTools.Method(t, "OnTriggerEnter"), prefix: noPlayer);
                    foreach (var t in new[] { Bertha, Seamine }.Where(t => t != null))
                        h.Patch(AccessTools.Method(t, "CreateExplosion"), prefix: spare, postfix: unspare);
                    if (Bertha != null || Seamine != null)
                        h.Patch(AccessTools.Method(typeof(PlayerControllerB), nameof(PlayerControllerB.DamagePlayer)), prefix: new HarmonyMethod(typeof(Modded), nameof(NoDamagePrefix)));
                }
                catch (Exception e) { Plugin.Log.LogWarning("Safe modded traps: couldn't patch another mod's trap, so it stays as that mod made it: " + e.GetBaseException().Message); }
            }

            static void Project(bool there, string id, string name, string effect, string tag, int price, string level)
            {
                if (!there || Catalog.Get(id) != null) return;
                OtherMods.Foreign.Add(id);
                ModdedIds.Add(id);
                Catalog.Gear.Add(new GearDef { Id = id, Name = name, Effect = effect, Tags = new[] { tag }, BasePrice = price, MaxEffect = 1, DescribeLevel = l => level });
                Plugin.Log.LogInfo($"{name}: added to the research (that trap's mod is installed)");
            }

            static string IdOf(object trap) =>
                trap.GetType() == Bertha ? BerthaId : trap.GetType() == Seamine ? SeamineId : trap.GetType() == Corrosion ? CorrosionId : null;

            /// <summary>These traps only react to players (and their bodies and items): when safe, they don't react at all
            /// (monsters set them off through Tick).</summary>
            static bool NoPlayerPrefix(Component __instance) => !Safe(__instance, IdOf(__instance));

            static int sparing;
            static Vector3 forces;

            /// <summary>A safe modded mine's blast: the local player takes no damage and no push (monsters are hit as that
            /// mod does it).</summary>
            static void SparePrefix(Component __instance, out bool __state)
            {
                __state = Safe(__instance, IdOf(__instance));
                if (!__state) return;
                sparing++;
                forces = GameNetworkManager.Instance?.localPlayerController?.externalForces ?? Vector3.zero;
            }

            static void SparePostfix(bool __state)
            {
                if (!__state) return;
                sparing--;
                var me = GameNetworkManager.Instance?.localPlayerController;
                if (me != null) me.externalForces = forces;
                TestLog.Log("TRAP", "safe modded blast");
            }

            static bool NoDamagePrefix() => sparing <= 0;

            internal static bool Sparing => sparing > 0;
        }

        // ---------------- patches ----------------
        [HarmonyPatch(typeof(Turret), nameof(Turret.CheckForPlayersInLineOfSight))]
        static class NoPlayerTarget
        {
            static bool Prefix(Turret __instance, ref PlayerControllerB __result)
            {
                if (!Safe(__instance, TurretId)) return true;
                __result = null;
                return false;
            }
        }

        /// <summary>A Safe Turret never hurts a player, in any mode (detecting, charging, firing, berserk) and whoever
        /// switched it on. Fair AI replaces Turret.Update with its own (its prefix always skips the game's) and checks for
        /// players its own way, so the game's CheckForPlayersInLineOfSight above never runs there: a turret firing at a
        /// monster shot the player standing in its line of fire. Two guards, on every player's game (each game damages only
        /// its own player, from inside Turret.Update):
        /// 1. While a Safe Turret's Update runs (our prefix runs first, before Fair AI's), the local player can't be damaged
        ///    or killed, and the turret drops any player it was tracking.
        /// 2. Fair AI's player check (TurretAIPatch.CheckForPlayersInLOS) sees no player at a Safe Turret, so it doesn't aim,
        ///    charge or fire at players (FairAi below).</summary>
        static int guarding;
        static readonly HashSet<int> spared = new HashSet<int>();

        // Guard 1: a turret aims and fires from inside its Update, so that is the stretch during which the player is protected.
        [HarmonyPatch(typeof(Turret), "Update")]
        [HarmonyPriority(Priority.First)]
        [HarmonyBefore("GoldenKitten.FairAI")]
        static class GuardTurretUpdate
        {
            static void Prefix(Turret __instance, out bool __state)
            {
                __state = Safe(__instance, TurretId);
                if (!__state) return;
                guarding++;
                if (__instance.targetPlayerWithRotation != null) __instance.targetPlayerWithRotation = null;
            }

            static Exception Finalizer(Exception __exception, bool __state)
            {
                if (__state && guarding > 0) guarding--;
                return __exception;
            }
        }

        /// <summary>The local player isn't hurt while a Safe Turret's Update runs.</summary>
        [HarmonyPatch]
        static class NoTurretDamage
        {
            static IEnumerable<MethodBase> TargetMethods()
            {
                yield return AccessTools.Method(typeof(PlayerControllerB), nameof(PlayerControllerB.DamagePlayer));
                yield return AccessTools.Method(typeof(PlayerControllerB), nameof(PlayerControllerB.KillPlayer));
            }

            [HarmonyPriority(Priority.First)]
            static bool Prefix(PlayerControllerB __instance)
            {
                if (guarding <= 0) return true;
                if (spared.Add(__instance.GetInstanceID()))
                    Plugin.Log.LogInfo("Safe Turrets: a turret's shot at a player was stopped (it only shoots monsters).");
                TestLog.Log("TRAP", "safeturret spared a player");
                return false;
            }
        }

        /// <summary>While a Safe Turret runs (Fair AI's turrets shoot every monster in the line of fire) or a safe modded mine
        /// blows, a spared Masked takes no hit.</summary>
        [HarmonyPatch(typeof(EnemyAI), nameof(EnemyAI.HitEnemyOnLocalClient))]
        static class NoMaskedHit
        {
            [HarmonyPriority(Priority.First)]
            static bool Prefix(EnemyAI __instance) => !((guarding > 0 || Modded.Sparing) && Spared(__instance));
        }

        /// <summary>Fair AI (soft, by reflection; called once at start-up): its own player check sees no player at a Safe
        /// Turret.</summary>
        internal static void FairAi(Harmony h)
        {
            try
            {
                if (!Chainloader.PluginInfos.TryGetValue("GoldenKitten.FairAI", out var info) || info.Instance == null) return;
                var patch = info.Instance.GetType().Assembly.GetType("TurretAIPatch");
                var los = patch == null ? null : AccessTools.Method(patch, "CheckForPlayersInLOS", new[] { typeof(Turret), typeof(float), typeof(bool) });
                if (los == null) { Plugin.Log.LogWarning("Safe Turrets: Fair AI's turret player check wasn't found; Safe Turrets still can't hurt players, but may aim at them."); return; }
                h.Patch(los, prefix: new HarmonyMethod(typeof(SafeTraps), nameof(FairAiNoPlayer)) { priority = Priority.First });
                FairAiMasked(h, info.Instance.GetType().Assembly, patch);
                Plugin.Log.LogInfo("Safe Turrets: Fair AI's turrets see no players once Safe Turrets is researched.");
            }
            catch (Exception e) { Plugin.Log.LogWarning("Safe Turrets: couldn't patch Fair AI's turret player check (Safe Turrets still can't hurt players): " + e.GetBaseException().Message); }
        }

        /// <summary>Fair AI's turrets don't aim at a spared Masked from a Safe Turret, and its mines (and Surfaced's) don't go off
        /// for one when that kind is safe.</summary>
        static void FairAiMasked(Harmony h, Assembly fair, Type turretPatch)
        {
            try
            {
                var enemies = AccessTools.Method(turretPatch, "CheckForEnemiesInLineOfSight");
                if (enemies != null) h.Patch(enemies, postfix: new HarmonyMethod(typeof(SafeTraps), nameof(FairAiNoMaskedTarget)));
                var trig = new HarmonyMethod(typeof(SafeTraps), nameof(FairAiNoMaskedTrigger)) { priority = Priority.First };
                foreach (var (type, method) in new[] { ("FairAI.Patches.MineAIPatch", "PatchOnTriggerEnter"), ("FairAI.Patches.MineAIPatch", "PatchOnTriggerExit"),
                    ("FairAI.Patches.SurfacedMinePatch", "PatchOnTriggerEnter"), ("FairAI.Patches.SurfacedMinePatch", "PatchBerthaOnTriggerEnter") })
                {
                    var m = AccessTools.Method(fair.GetType(type) ?? fair.GetTypes().FirstOrDefault(t => t.Name == type.Substring(type.LastIndexOf('.') + 1)), method);
                    if (m != null) h.Patch(m, prefix: trig);
                }
            }
            catch (Exception e) { Plugin.Log.LogWarning("Safe traps: couldn't make Fair AI's traps spare the Masked: " + e.GetBaseException().Message); }
        }

        static void FairAiNoMaskedTarget(object[] __args, ref EnemyAICollisionDetect __result)
        {
            if (__result != null && __args.Length > 0 && __args[0] is Turret t && Safe(t, TurretId) && Spared(__result.mainScript)) __result = null;
        }

        static bool FairAiNoMaskedTrigger(object[] __args)
        {
            if (__args.Length < 2 || !(__args[0] is Component trap) || !(__args[1] is Collider c) || !SparedCollider(c)) return true;
            string id = trap is Landmine ? MineId : trap.GetType() == Modded.Bertha ? BerthaId : trap.GetType() == Modded.Seamine ? SeamineId : null;
            return id == null || !Safe(trap, id);
        }

        static bool FairAiNoPlayer(Turret __0, ref PlayerControllerB __result)
        {
            if (!Safe(__0, TurretId)) return true;
            __result = null;
            return false;
        }

        /// <summary>Players, their bodies and what they drop don't set off a Safe Landmine; monsters do (Tick, and
        /// Weapons.EnemyTripsMine on set-down ones).</summary>
        [HarmonyPatch]
        static class NoPlayerTrigger
        {
            static IEnumerable<MethodBase> TargetMethods()
            {
                yield return AccessTools.Method(typeof(Landmine), "OnTriggerEnter");
                yield return AccessTools.Method(typeof(Landmine), "OnTriggerExit");
            }
            static bool Prefix(Landmine __instance)
            {
                if (!Safe(__instance, MineId)) return true;
                __instance.localPlayerOnMine = false; // someone standing on it when it became safe can step off
                return false;
            }
        }

        /// <summary>A Safe Landmine goes off with our own blast (Blast), which skips players, in place of the game's.</summary>
        [HarmonyPatch(typeof(Landmine), nameof(Landmine.Detonate))]
        static class SparePlayers
        {
            static bool Prefix(Landmine __instance)
            {
                if (!Safe(__instance, MineId)) return true;
                Blast(__instance);
                return false;
            }
        }

        /// <summary>A Safe Spike Trap's spikes pass through players (monsters and bodies as in the game).</summary>
        [HarmonyPatch(typeof(SpikeRoofTrap), nameof(SpikeRoofTrap.OnTriggerStay))]
        static class NoCrush
        {
            static bool Prefix(SpikeRoofTrap __instance, Collider other) =>
                !(other != null && (other.GetComponent<PlayerControllerB>() != null || SparedCollider(other)) && Safe(__instance, SpikeId));
        }

        /// <summary>A laser-triggered Safe Spike Trap ignores players breaking its laser; the host slams it when a monster
        /// does. Traps that slam on a timer keep their timer.</summary>
        [HarmonyPatch(typeof(SpikeRoofTrap), nameof(SpikeRoofTrap.Update))]
        static class LaserForMonsters
        {
            static bool Prefix(SpikeRoofTrap __instance)
            {
                var t = __instance;
                if (t.slamOnIntervals || !Safe(t, SpikeId)) return true;
                if (!t.trapActive || t.slammingDown || !Net.IsHost || Time.realtimeSinceStartup - t.timeSinceMovingUp < 1.2f) return false;
                if (Physics.Raycast(t.laserEye.position, t.laserEye.forward, out var hit, 4.4f, 524288, QueryTriggerInteraction.Collide))
                {
                    var e = hit.collider.GetComponentInParent<EnemyAICollisionDetect>()?.mainScript ?? hit.collider.GetComponentInParent<EnemyAI>();
                    if (e != null && !e.isEnemyDead && !Spared(e))
                    {
                        t.slammingDown = true;
                        t.SpikeTrapSlam();
                        t.SpikeTrapSlamServerRpc((int)GameNetworkManager.Instance.localPlayerController.playerClientId);
                        TestLog.Log("TRAP", $"safespike slams for=\"{e.enemyType?.enemyName}\"");
                    }
                }
                return false;
            }
        }
    }
}
