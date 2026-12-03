using System.Collections;
using System.Collections.Generic;
using GameNetcodeStuff;
using UnityEngine;

namespace CompanyRnD
{
    // Ceiling Hook: the rope and the pull. See Specimens.cs.
    internal static partial class Specimens
    {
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
    }
}
