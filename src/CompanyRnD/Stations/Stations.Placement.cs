using System.IO;
using System.Linq;
using UnityEngine;

namespace CompanyRnD
{
    // Where a station stands when it has never been placed. See Stations.cs.
    internal static partial class Stations
    {
        /// <summary>Where a station that has never been placed should stand, or null if that can't be worked out yet.
        /// First choice: the floor next to the selling desk, on the side players walk in from.
        /// Second: the ground in front of the ship door, once the ship has landed (the ship moves while landing).</summary>
        static (Vector3 pos, float yaw)? DefaultSpot(int index)
        {
            // later stations join the row of one that's already placed: same facing, dead straight
            var robots = Store.S.Robots;
            int anchor = Enumerable.Range(0, robots.Count).Where(j => j != index && robots[j].Placed).DefaultIfEmpty(-1).First();
            if (anchor >= 0) return NextInRow(new Vector3(robots[anchor].X, robots[anchor].Y, robots[anchor].Z), robots[anchor].Yaw, index);
            // the Company is the same map in every save: reuse the spot worked out before, so even a new save's
            // first robot is there during the landing instead of after touchdown
            var known = KnownSpot.Get();
            if (known != null) return known;
            // no remembered spot yet (a new install or mod profile): the vanilla Company's spot is built in, so
            // even the very first landing has the robot there from the start instead of after touchdown
            var builtIn = BuiltInSpot();
            if (builtIn != null)
            {
                KnownSpot.Set(builtIn.Value);
                return (Row(builtIn.Value.pos, builtIn.Value.yaw, index, builtIn.Value.pos.y), builtIn.Value.yaw);
            }
            var near = NearDesk(index);
            if (near != null) { KnownSpot.Set(near.Value); return near; }
            var sor = StartOfRound.Instance;
            if (sor == null || !sor.shipHasLanded) return null;
            var door = DoorSpot(index);
            if (door != null) KnownSpot.Set(door.Value);
            return door;
        }

        /// <summary>The first station's default spot at the Company, remembered across saves in the config folder.</summary>
        static class KnownSpot
        {
            static string FilePath => Path.Combine(BepInEx.Paths.ConfigPath, $"CompanyRnD.spot.v{Store.CurrentPlaceVersion}.json");
            static float[] cached;
            public static (Vector3 pos, float yaw)? Get()
            {
                try
                {
                    if (cached == null && File.Exists(FilePath))
                        cached = Newtonsoft.Json.JsonConvert.DeserializeObject<float[]>(File.ReadAllText(FilePath));
                }
                catch { cached = null; }
                return cached != null && cached.Length == 4 ? (new Vector3(cached[0], cached[1], cached[2]), cached[3]) : ((Vector3, float)?)null;
            }
            public static void Set((Vector3 pos, float yaw) s)
            {
                cached = new[] { s.pos.x, s.pos.y, s.pos.z, s.yaw };
                try { File.WriteAllText(FilePath, Newtonsoft.Json.JsonConvert.SerializeObject(cached)); } catch { /* the file is only a shortcut: without it the spot is worked out again next time */ }
            }
#if DEBUG
            /// <summary>Self-test: act like a new install that has never been to the Company.</summary>
            public static void Forget()
            {
                cached = null;
                try { if (File.Exists(FilePath)) File.Delete(FilePath); } catch { /* test only: a file that can't be deleted shows up in the test's own checks */ }
            }
#endif
        }
#if DEBUG
        internal static void ForgetKnownSpot() => KnownSpot.Forget();
#endif

        /// <summary>Where the first robot stands at the vanilla Company: the spot DoorSpot works out once the ship has landed
        /// (the same in every v81 game and profile: logged in her pack, HomeBase-dev, RnD-SelfTest and the LAN test runs).
        /// Only used when the selling desk is where vanilla has it and there's ground under the spot, so a modded Company
        /// map falls back to working it out as before.</summary>
        internal static readonly Vector3 VanillaDesk = new Vector3(23.98f, 7.61f, -9.89f);
        internal static readonly (Vector3 pos, float yaw) VanillaSpot = (new Vector3(-27.838f, -2.676f, -15.316f), 89.986f);
        internal static (Vector3 pos, float yaw)? BuiltInSpot()
        {
            var desk = Object.FindObjectOfType<DepositItemsDesk>();
            if (desk == null || Vector3.Distance(desk.transform.position, VanillaDesk) > 1f) return null;
            var g = Ground(VanillaSpot.pos, VanillaSpot.pos.y + 1.5f, 3f);
            if (g == null || Mathf.Abs(g.Value.point.y - VanillaSpot.pos.y) > 0.5f) return null;
            Plugin.Log.LogInfo($"Using the vanilla Company's built-in robot spot {g.Value.point} (desk at {desk.transform.position})");
            return (g.Value.point, VanillaSpot.yaw);
        }

        /// <summary>Solid, upward-facing ground under a point: not the ship, not helper volumes. Highest first,
        /// unless 'below' is given, in which case only hits under that height count.</summary>
        static RaycastHit? Ground(Vector3 at, float fromY, float depth, float below = float.MaxValue)
        {
            var sor = StartOfRound.Instance;
            var skipLayers = new[] { "LineOfSight", "Triggers", "ScanNode", "MapRadar", "InteractableObject", "PhysicsObject", "Player", "Enemies", "Ignore Raycast" }
                .Select(LayerMask.NameToLayer).Where(l => l >= 0).ToArray();
            var hits = Physics.RaycastAll(new Vector3(at.x, fromY, at.z), Vector3.down, depth, ~0, QueryTriggerInteraction.Ignore)
                .Where(h => h.normal.y > 0.7f && h.point.y < below && !skipLayers.Contains(h.collider.gameObject.layer)
                            && (sor?.elevatorTransform == null || !h.transform.IsChildOf(sor.elevatorTransform))
                            && !All.Any(s => s.Root != null && h.transform.IsChildOf(s.Root.transform)))
                .OrderBy(h => h.distance).ToArray();
            return hits.Length > 0 ? hits[0] : (RaycastHit?)null;
        }

        static (Vector3 pos, float yaw)? NearDesk(int index)
        {
            var sor = StartOfRound.Instance;
            var desk = Object.FindObjectOfType<DepositItemsDesk>();
            if (desk == null || sor == null) return null;
            var dp = desk.transform.position;
            // the floor the desk stands on: the first solid surface below the counter top
            var floorHit = Ground(dp, dp.y + 0.2f, 6f, dp.y - 0.3f);
            if (floorHit == null) { Plugin.Log.LogWarning($"Couldn't find the floor under the selling desk (desk at {dp})."); return null; }
            float floorY = floorHit.Value.point.y;
            var from = sor.shipLandingPosition != null ? sor.shipLandingPosition.position : (sor.elevatorTransform != null ? sor.elevatorTransform.position : dp);

            (Vector3 p, float score)? best = null;
            foreach (float r in new[] { 2.5f, 3.2f, 4f, 5f })
                for (int i = 0; i < 16; i++)
                {
                    var dir = Quaternion.Euler(0, i * 22.5f, 0) * Vector3.forward;
                    var g = Ground(dp + dir * r, floorY + 1.5f, 3f);
                    if (g == null || Mathf.Abs(g.Value.point.y - floorY) > 0.4f) continue;
                    var pt = g.Value.point;
                    if (Physics.CheckBox(pt + Vector3.up * 1.1f, new Vector3(0.45f, 0.9f, 0.9f), Quaternion.LookRotation(dir), ~0, QueryTriggerInteraction.Ignore)) continue;
                    float score = Vector3.Distance(pt, from); // the side players come from
                    if (best == null || score < best.Value.score) best = (pt, score);
                }
            if (best == null) { Plugin.Log.LogWarning($"No clear floor next to the selling desk (floor y={floorY:0.00})."); return null; }
            var spot = best.Value.p;
            var toward = Vector3.ProjectOnPlane(from - spot, Vector3.up);
            float yaw = toward.sqrMagnitude > 0.01f ? Quaternion.LookRotation(toward).eulerAngles.y : 0f;
            var pos = Row(spot, yaw, index, floorY);
            Plugin.Log.LogInfo($"Station {index} placed by the selling desk at {pos} (desk at {dp}, floor {floorHit.Value.collider.name} y={floorY:0.00})");
            return (pos, yaw);
        }

        /// <summary>On the ground in front of the ship door (below the catwalk if need be), facing the door.</summary>
        static (Vector3 pos, float yaw)? DoorSpot(int index)
        {
            var sor = StartOfRound.Instance;
            if (sor?.shipDoorNode == null || sor.middleOfShipNode == null) return null;
            var door = sor.shipDoorNode.position;
            var outward = Vector3.ProjectOnPlane(door - sor.middleOfShipNode.position, Vector3.up).normalized;
            float faceDoor = Quaternion.LookRotation(-outward).eulerAngles.y;
            foreach (float d in new[] { 5f, 6.5f, 4f, 8f })
            {
                var g = Ground(door + outward * d, door.y + 1.5f, 6f);
                if (g == null) continue;
                var spot = g.Value.point;
                string against = "nothing";
                // the back wall: carry on away from the ship until a wall, stand with our back to it
                var wall = Physics.RaycastAll(spot + Vector3.up * 1.2f, outward, 40f, ~0, QueryTriggerInteraction.Ignore)
                    .Where(h => Mathf.Abs(h.normal.y) < 0.4f && !h.collider.isTrigger
                                && (sor.elevatorTransform == null || !h.transform.IsChildOf(sor.elevatorTransform))
                                && LayerMask.LayerToName(h.collider.gameObject.layer) != "LineOfSight")
                    .OrderBy(h => h.distance).FirstOrDefault();
                if (wall.collider != null && wall.distance > 1f)
                {
                    var wallOut = Vector3.ProjectOnPlane(wall.normal, Vector3.up).normalized;
                    var flush = Ground(wall.point + wallOut * 0.55f, spot.y + 1.5f, 3f);
                    if (flush != null && Mathf.Abs(flush.Value.point.y - spot.y) < 1f)
                    {
                        // back flat against the wall: face straight out from it, so a row runs along the wall
                        spot = flush.Value.point; against = wall.collider.name;
                        faceDoor = Quaternion.LookRotation(wallOut).eulerAngles.y;
                    }
                }
                var pos = Row(spot, faceDoor, index, spot.y);
                Plugin.Log.LogInfo($"Station {index} placed in front of the ship at {pos} (back against: {against})");
                return (pos, faceDoor);
            }
            Plugin.Log.LogWarning("No ground in front of the ship door either.");
            return null;
        }

        /// <summary>The first free spot in the row beside the anchor robot, at its exact facing and height: to its left first,
        /// then its right. A spot must have floor under it and room to stand. Before, the fourth robot and later ones
        /// were put in the next slot whatever was there, so a repaired robot could stand inside a wall or off the edge, out
        /// of sight. If no slot within reach is clear, it falls back to the first free one to the left, as before.</summary>
        static (Vector3 pos, float yaw) NextInRow(Vector3 basePos, float yaw, int index)
        {
            var rot = Quaternion.Euler(0, yaw, 0);
            var left = rot * Vector3.left;
            var robots = Store.S.Robots;
            bool Taken(Vector3 slot) =>
                robots.Where((r, j) => j != index && r.Placed)
                      .Any(r => Vector3.Distance(new Vector3(r.X, slot.y, r.Z), slot) < Spacing * 0.5f)
                || All.Where((s, j) => j != index && s.Root != null && s.Root.activeSelf)
                      .Any(s => Vector3.Distance(new Vector3(s.Root.transform.position.x, slot.y, s.Root.transform.position.z), slot) < Spacing * 0.5f);
            (Vector3 pos, float yaw)? firstFree = null;
            string lastWhy = "every slot taken";
            for (int k = 1; k <= 40; k++)
                foreach (int side in new[] { 1, -1 })
                {
                    var slot = basePos + left * Spacing * k * side;
                    if (Taken(slot)) continue;
                    if (side == 1 && firstFree == null) firstFree = (slot, yaw);
                    var g = Ground(slot, basePos.y + 1.5f, 3f);
                    if (g == null || Mathf.Abs(g.Value.point.y - basePos.y) >= 0.5f) { lastWhy = $"no floor at {slot}"; continue; }
                    slot.y = g.Value.point.y;
                    var block = Blocker(slot, rot);
                    if (block != null) { lastWhy = $"{block} in the way at {slot}"; continue; }
                    if (k > 1 || side < 0) Plugin.Log.LogInfo($"Station {index}: the row's next slot wasn't clear, so it stands {k} along to the {(side > 0 ? "left" : "right")}");
                    return (slot, yaw);
                }
            var fallback = firstFree ?? (basePos + left * Spacing * index, yaw);
            Plugin.Log.LogWarning($"Station {index}: no clear floor in the row ({lastWhy}); put at {fallback.pos} anyway. Move it with [B] at its bench if it's hard to reach.");
            return fallback;
        }

        /// <summary>What would stand inside a station put here, or null if there's room: a solid collider in the space the robot
        /// and its bench take, not counting the floor, triggers, items, players, the ship or our own stations.</summary>
        internal static string Blocker(Vector3 at, Quaternion rot)
        {
            var sor = StartOfRound.Instance;
            var skipLayers = new[] { "LineOfSight", "Triggers", "ScanNode", "MapRadar", "InteractableObject", "PhysicsObject", "Player", "Enemies", "Ignore Raycast", "Props" }
                .Select(LayerMask.NameToLayer).Where(l => l >= 0).ToArray();
            var centre = at + Vector3.up * 1.0f + rot * Vector3.forward * 0.45f; // between the robot and its bench
            var hit = Physics.OverlapBox(centre, new Vector3(0.4f, 0.75f, 0.45f), rot, ~0, QueryTriggerInteraction.Ignore)
                .FirstOrDefault(c => !skipLayers.Contains(c.gameObject.layer)
                                     && (sor?.elevatorTransform == null || !c.transform.IsChildOf(sor.elevatorTransform))
                                     && !All.Any(s => s.Root != null && c.transform.IsChildOf(s.Root.transform)));
            return hit == null ? null : hit.name;
        }

        /// <summary>New stations line up to the first robot's left.</summary>
        static Vector3 Row(Vector3 first, float yaw, int index, float floorY)
        {
            if (index == 0) return first;
            var p = first + Quaternion.Euler(0, yaw, 0) * Vector3.left * Spacing * index;
            var g = Ground(p, floorY + 1.5f, 3f);
            return g != null ? g.Value.point : p;
        }
    }
}
