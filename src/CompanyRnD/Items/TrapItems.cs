using System.Collections.Generic;
using System.Linq;
using GameNetcodeStuff;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>Turrets and landmines can be packed up and brought back (the user, 2026-11-27): switch one off (Trap
    /// Jammer or the ship's terminal), look at it up close and hold the interact key. The trap goes away and a heavy scrap
    /// item appears in its place. They research into the Turret SMG and the Portable Mine.
    /// The host decides, with the same checks the prompt uses. The mod's own Portable Mines can't be packed up: they're
    /// free to make, so they'd be free scrap.</summary>
    internal static class TrapItems
    {
        public const string TurretName = "Disarmed turret", MineName = "Disarmed landmine";
        public static readonly string[] Names = { TurretName, MineName };
        const float Reach = 3f, HostReach = 5f, HoldSeconds = 1.5f;

        /// <summary>Registered after all the mod's other items, so those keep their places in the item list that saves use.</summary>
        public static void Register()
        {
            foreach (var name in Names)
            {
                bool turret = name == TurretName;
                var made = UsableItems.Make(null, name, "V-type engine", null, Color.white, scrap: true, rarity: 0,
                    min: turret ? 40 : 20, max: turret ? 80 : 45, weight: turret ? 1.5f : 1.2f);
                made.Item.isConductiveMetal = true;
                made.Heavy = true;
                made.OwnLook = () => Model(turret);
            }
        }

        /// <summary>The game's own trap prefab. v81 spawns traps from indoorMapHazards; older versions (and some moons) use
        /// spawnableMapObjects.</summary>
        public static GameObject Prefab<T>() where T : Component
        {
            var levels = (StartOfRound.Instance?.levels ?? new SelectableLevel[0]).Where(l => l != null).ToList();
            return levels.SelectMany(l => l.indoorMapHazards ?? new IndoorMapHazard[0]).Select(h => h?.hazardType != null ? h.hazardType.prefabToSpawn : null)
                .Concat(levels.SelectMany(l => l.spawnableMapObjects ?? new SpawnableMapObject[0]).Select(m => m?.prefabToSpawn))
                .FirstOrDefault(p => p != null && p.GetComponentInChildren<T>(true) != null);
        }

        /// <summary>The trap's own model (copied from the running game), centred and sized to carry.</summary>
        static GameObject Model(bool turret)
        {
            var prefab = turret ? Prefab<Turret>() : Prefab<Landmine>();
            if (prefab == null) { Plugin.Log.LogWarning($"No {(turret ? "turret" : "landmine")} found to copy"); return null; }
            var copy = Stations.VisualCopy(prefab);
            UsableItems.RemoveSeeThrough(copy);
            var b = UsableItems.MeshBounds(copy);
            if (b == null) { Object.Destroy(copy); return null; }
            var size = b.Value.size;
            float longest = Mathf.Max(size.x, Mathf.Max(size.y, size.z));
            var holder = new GameObject("TrapModel");
            copy.transform.SetParent(holder.transform, false);
            copy.transform.localPosition = -b.Value.center;
            holder.transform.localScale = Vector3.one * (longest > 0.001f ? (turret ? 0.9f : 0.5f) / longest : 1f);
            return holder;
        }

        // ---------------- what can be packed up ----------------
        /// <summary>Which item this trap packs up into, or null if it can't be packed up. "why" says what's stopping it
        /// right now (null = ready).</summary>
        public static string ItemFor(NetworkObject no, out string why)
        {
            why = null;
            if (no == null || !no.IsSpawned) return null;
            var turrets = no.GetComponentsInChildren<Turret>(true);
            var mines = no.GetComponentsInChildren<Landmine>(true);
            if (turrets.Length + mines.Length != 1) return null; // something bigger: removing it would take more than one trap
            string item = turrets.Length == 1 ? TurretName : MineName;
            if (!Rules.ItemOn(item) || (mines.Length == 1 && mines[0].hasExploded)) return null;
            if (no.GetComponentInChildren<Weapons.EnemyTripsMine>(true) != null) why = "Portable Mines can't be packed up";
            else if (turrets.Length == 1 ? turrets[0].turretActive : mines[0].mineActivated) why = "Switch it off first";
            return item;
        }

        // ---------------- each player: the prompt and holding the key ----------------
        public static string Prompt { get; private set; }
        static readonly List<NetworkBehaviour> traps = new List<NetworkBehaviour>();
        static float nextLook, held, waitUntil;
        static NetworkObject heldOn;

        static Vector3 Middle(NetworkBehaviour trap) => trap is Turret t && t.centerPoint != null ? t.centerPoint.position : trap.transform.position;

        static void FindTraps()
        {
            traps.Clear();
            traps.AddRange(Object.FindObjectsOfType<Turret>());
            traps.AddRange(Object.FindObjectsOfType<Landmine>());
            nextLook = Time.time + 1f;
        }

        /// <summary>The trap this player is looking at, close up and with nothing in the way.</summary>
        public static NetworkObject Target(PlayerControllerB p, bool refresh = false)
        {
            if (refresh || Time.time >= nextLook) FindTraps();
            var cam = p.gameplayCamera.transform;
            NetworkObject best = null; float bestDot = 0.85f;
            foreach (var trap in traps)
            {
                if (trap == null || trap.NetworkObject == null) continue;
                var at = Middle(trap);
                var to = at - cam.position;
                float dist = to.magnitude;
                if (dist > Reach) continue;
                float dot = Vector3.Dot(cam.forward, to.normalized);
                if (dot <= bestDot) continue;
                if (Physics.Linecast(cam.position, at, out var hit, StartOfRound.Instance.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore)
                    && hit.distance < dist - 0.5f && hit.transform.GetComponentInParent<NetworkObject>() != trap.NetworkObject) continue;
                best = trap.NetworkObject; bestDot = dot;
            }
            return best;
        }

        /// <summary>Every frame, on moons (not at the Company).</summary>
        public static void Tick(PlayerControllerB p)
        {
            Prompt = null;
            var sor = StartOfRound.Instance;
            if (p == null || sor == null || sor.inShipPhase || p.isPlayerDead || p.isTypingChat || p.inTerminalMenu || p.gameplayCamera == null
                || p.hoveringOverTrigger != null || Time.time < waitUntil) { held = 0f; heldOn = null; return; }
            var no = Target(p);
            var item = ItemFor(no, out var why);
            if (item == null) { held = 0f; heldOn = null; return; }
            string what = item == TurretName ? "turret" : "landmine";
            if (why != null) { Prompt = why; held = 0f; heldOn = null; return; }
            if (no != heldOn) { held = 0f; heldOn = no; }
            held = InteractHeld() ? held + Time.deltaTime : 0f;
            Prompt = held > 0f ? $"Packing up... {Mathf.Min(100, Mathf.RoundToInt(100f * held / HoldSeconds))}%"
                : $"Pack up {what} : {Keys.Label("Interact", "E")} (hold)";
            if (held < HoldSeconds) return;
            held = 0f; heldOn = null; waitUntil = Time.time + 1.5f;
            Net.Send(new Request { Type = "packup", Name = no.NetworkObjectId.ToString() });
        }

        static bool InteractHeld()
        {
            try { return IngamePlayerSettings.Instance?.playerInput?.actions?.FindAction("Interact")?.IsPressed() ?? false; }
            catch { return false; }
        }

        // ---------------- host ----------------
        public static void OnHost(Request r, ulong sender)
        {
            var sor = StartOfRound.Instance;
            if (!Net.IsHost || sor == null || sor.inShipPhase || !ulong.TryParse(r.Name, out var id)
                || !NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(id, out var no)) return; // gone: someone else was first
            var item = ItemFor(no, out var why);
            if (item == null) return;
            var trap = (NetworkBehaviour)no.GetComponentInChildren<Turret>(true) ?? no.GetComponentInChildren<Landmine>(true);
            var at = Middle(trap);
            var who = sor.allPlayerScripts.FirstOrDefault(pl => pl != null && pl.isPlayerControlled && !pl.isPlayerDead && pl.actualClientId == sender);
            if (who == null || Vector3.Distance(who.transform.position, at) > HostReach) return;
            TestLog.Log("TRAP", $"packup item=\"{item}\" refused=\"{why}\" at={TestLog.P(at)}");
            if (why != null) { Net.ReplyTo(sender, new Reply { Type = "notice", Text = why + "." }); return; }
            var ground = trap.transform.position;
            no.Despawn(true);
            UsableItems.SpawnScrapByName(item, ground);
        }
    }
}
