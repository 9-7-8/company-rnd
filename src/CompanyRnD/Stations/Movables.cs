using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>Other mods' things at the Company that players move with B, like the benches (0.19.11, for Cosmetics As Scrap's
    /// re-roll machine; the owner, 2026-12-18: "it should be allowed to be moved with B when crd is installed"). Each game
    /// registers its own copy of the object (<see cref="Api.AddMovable"/>); where it was moved to is kept in the R&amp;D save
    /// (<see cref="SaveState.Movables"/>) by the host and sent to everyone with the rest of the state, and every game puts its
    /// copy there.</summary>
    internal static class Movables
    {
        internal class Entry { public string Id, Name; public GameObject Root; }
        static readonly Dictionary<string, Entry> live = new Dictionary<string, Entry>();

        /// <summary>The id being moved by the local player, or null.</summary>
        public static string Moving;
        static float yaw;
        static int startFrame;
        static Vector3 startPos; static Quaternion startRot; // where it stood when moving began, for Tab
        static string pendingId; static float pendingUntil;  // just placed here: don't snap it back before the host's state arrives
        public static bool JustStarted => Time.frameCount == startFrame;

        public static bool Add(string id, GameObject root, string name)
        {
            if (string.IsNullOrEmpty(id) || root == null) return false;
            bool had = live.TryGetValue(id, out var old) && old.Root != null && old.Root != root;
            live[id] = new Entry { Id = id, Name = string.IsNullOrEmpty(name) ? id : name, Root = root };
            Plugin.Log.LogInfo($"Movable {id} ({live[id].Name}) added by another mod{(had ? ", in place of an older copy" : "")}; " +
                               (Saved(id, out var p, out var y) ? $"moved before, to {p} facing {y:0}" : "never moved, so it stays where its mod put it"));
            Apply(live[id]);
            return true;
        }

        public static void Remove(string id)
        {
            if (id == null) return;
            if (Moving == id) Moving = null;
            live.Remove(id);
        }

        public static bool Saved(string id, out Vector3 pos, out float y)
        {
            pos = Vector3.zero; y = 0f;
            if (id == null || Store.S.Movables == null || !Store.S.Movables.TryGetValue(id, out var a) || a == null || a.Length != 4) return false;
            pos = new Vector3(a[0], a[1], a[2]); y = a[3];
            return true;
        }

        /// <summary>Every game, each frame at the Company: each copy stands where the host's save says (unless it's being moved here).</summary>
        public static void Tick()
        {
            foreach (var id in live.Where(kv => kv.Value.Root == null).Select(kv => kv.Key).ToList()) { live.Remove(id); if (Moving == id) Moving = null; }
            foreach (var e in live.Values) if (e.Id != Moving && !(e.Id == pendingId && Time.time < pendingUntil)) Apply(e);
        }

        static void Apply(Entry e)
        {
            if (e.Root == null || !Saved(e.Id, out var pos, out var y)) return;
            var t = e.Root.transform;
            if ((t.position - pos).sqrMagnitude < 1e-6f && Mathf.Abs(Mathf.DeltaAngle(t.eulerAngles.y, y)) < 0.01f) return;
            t.SetPositionAndRotation(pos, Quaternion.Euler(0f, y, 0f));
        }

        /// <summary>The registered thing the player looks at within 3 m, or null.</summary>
        public static Entry LookedAt(GameNetcodeStuff.PlayerControllerB p)
        {
            if (p?.gameplayCamera == null || live.Count == 0) return null;
            var cam = p.gameplayCamera.transform;
            var ray = new Ray(cam.position, cam.forward);
            Entry best = null; float bestD = 3f;
            foreach (var e in live.Values)
            {
                if (e.Root == null || !e.Root.activeInHierarchy) continue;
                foreach (var c in e.Root.GetComponentsInChildren<Collider>())
                    if (c.enabled && c.Raycast(ray, out var hit, bestD)) { bestD = hit.distance; best = e; }
            }
            return best;
        }

        public static void Begin(Entry e)
        {
            if (e?.Root == null) return;
            Moving = e.Id;
            startFrame = Time.frameCount;
            yaw = e.Root.transform.eulerAngles.y;
            startPos = e.Root.transform.position; startRot = e.Root.transform.rotation;
            Plugin.Log.LogInfo($"Moving {e.Id} ({e.Name})");
        }

        /// <summary>Leaving the Company: stop moving (the copy goes with the Company's scene anyway).</summary>
        public static void Cancel() => Moving = null;

        /// <summary>Each frame while moving, like <see cref="Mover.Update"/>: it follows where you look; R rotates, B or a click
        /// places, Tab cancels. Placing asks the host to save the spot and send it to everyone.</summary>
        public static void Update(GameNetcodeStuff.PlayerControllerB p, bool place, bool cancel, bool rotate)
        {
            if (Moving == null || !live.TryGetValue(Moving, out var e) || e.Root == null) { Moving = null; return; }
            if (cancel)
            {
                // back where it was: the saved spot, or where its mod put it (kept in startPos until placed)
                Moving = null;
                if (!Saved(e.Id, out _, out _)) e.Root.transform.SetPositionAndRotation(startPos, startRot);
                Apply(e);
                return;
            }
            if (rotate) yaw = (yaw + 45f) % 360f;
            var cam = p.gameplayCamera.transform;
            var target = cam.position + Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized * 2.2f + Vector3.up;
            var cols = e.Root.GetComponentsInChildren<Collider>();
            var was = cols.Select(c => c.enabled).ToArray();
            foreach (var c in cols) c.enabled = false; // don't hit itself
            if (Physics.Raycast(target, Vector3.down, out var hit, 4f, ~0, QueryTriggerInteraction.Ignore)) target = hit.point;
            for (int i = 0; i < cols.Length; i++) cols[i].enabled = was[i];
            e.Root.transform.SetPositionAndRotation(target, Quaternion.Euler(0f, yaw, 0f));
            if (place)
            {
                Net.Send(new Request { Type = "moveother", Name = e.Id, Pos = new[] { target.x, target.y, target.z, yaw } });
                Plugin.Log.LogInfo($"Placed {e.Id} at {target} facing {yaw:0}; asked the host to keep it there");
                Moving = null; pendingId = e.Id; pendingUntil = Time.time + 3f;
            }
        }

        /// <summary>Host: a player placed one. Kept in the save; the caller saves and sends the state to everyone.</summary>
        public static bool OnHost(Request r)
        {
            if (string.IsNullOrEmpty(r.Name) || r.Name.Length > 100 || r.Pos == null || r.Pos.Length != 4 || r.Pos.Any(f => float.IsNaN(f) || float.IsInfinity(f))) return false;
            if (Store.S.Movables == null) Store.S.Movables = new Dictionary<string, float[]>();
            Store.S.Movables[r.Name] = (float[])r.Pos.Clone();
            Plugin.Log.LogInfo($"Movable {r.Name} moved to ({r.Pos[0]:0.00}, {r.Pos[1]:0.00}, {r.Pos[2]:0.00}) facing {r.Pos[3]:0}; saved and sent to everyone");
            return true;
        }
    }
}
