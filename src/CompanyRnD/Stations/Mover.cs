using System.IO;
using System.Linq;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>Moving a station: it follows where you look; R rotates, E or click places, Tab cancels.</summary>
    internal static class Mover
    {
        public static int Robot = -1;
        static float yaw;
        const float SnapRadius = 0.9f; // how close to a free slot beside another station before it snaps
        static int startFrame;
        /// <summary>True on the frame moving started, so the key that started it doesn't also place it.</summary>
        public static bool JustStarted => Time.frameCount == startFrame;
        public static bool IsMoving(int robot) => Robot == robot;

        public static void Begin(int robot)
        {
            if (robot < 0 || robot >= Stations.All.Count) return;
            Robot = robot;
            startFrame = Time.frameCount;
            yaw = Stations.All[robot].Root.transform.eulerAngles.y;
        }

        public static void Cancel() => Robot = -1;

        /// <summary>Called each frame while moving. Returns true when finished (placed or cancelled).</summary>
        public static bool Update(GameNetcodeStuff.PlayerControllerB p, bool place, bool cancel, bool rotate)
        {
            if (Robot < 0 || Robot >= Stations.All.Count) { Robot = -1; return true; }
            var st = Stations.All[Robot];
            if (cancel) { Robot = -1; Stations.Sync(); return true; }
            if (rotate) yaw = (yaw + 45f) % 360f;
            var cam = p.gameplayCamera.transform;
            var target = cam.position + Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized * 2.2f + Vector3.up;
            var cols = st.Root.GetComponentsInChildren<Collider>();
            foreach (var c in cols) c.enabled = false; // don't hit our own station
            if (Physics.Raycast(target, Vector3.down, out var hit, 4f, ~0, QueryTriggerInteraction.Ignore)) target = hit.point;
            foreach (var c in cols) c.enabled = true;
            float placeYaw = yaw;
            // snap into line beside another station: evenly spaced, same facing (the user, 2026-11-27)
            float bestD = SnapRadius;
            for (int i = 0; i < Stations.All.Count; i++)
            {
                if (i == Robot || Stations.All[i].Root == null || !Stations.All[i].Root.activeSelf) continue;
                var other = Stations.All[i].Root.transform;
                foreach (var side in new[] { -1f, 1f })
                {
                    var slot = other.position + other.right * Stations.Spacing * side;
                    if (Stations.All.Where((s, j) => j != Robot && j != i && s.Root != null && s.Root.activeSelf)
                        .Any(s => Vector3.Distance(s.Root.transform.position, slot) < Stations.Spacing * 0.5f)) continue; // taken
                    float d = Vector3.Distance(new Vector3(target.x, slot.y, target.z), slot);
                    if (d < bestD) { bestD = d; target = slot; placeYaw = other.eulerAngles.y; }
                }
            }
            st.Root.transform.SetPositionAndRotation(target, Quaternion.Euler(0, placeYaw, 0));
            if (place)
            {
                Net.Send(new Request { Type = "move", Robot = Robot, Pos = new[] { target.x, target.y, target.z, placeYaw } });
                Robot = -1;
                return true;
            }
            return false;
        }
    }
}
