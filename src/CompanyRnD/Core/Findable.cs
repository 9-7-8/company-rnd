using UnityEngine;

namespace CompanyRnD
{
    /// <summary>LethalLib marks the prefabs it makes HideAndDontSave, and every copy of them inherits that. Unity's
    /// FindObjectsOfType skips such objects, and the game uses it to save the ship's items, clear items at the end of a
    /// round, total up scrap and more, so it missed all our items (found by the self-test, 2026-11-28). This goes on every
    /// item prefab and takes the mark off each copy. The prefab itself keeps it: it sits under an inactive parent, so its
    /// Awake never runs.</summary>
    internal class Findable : MonoBehaviour
    {
        void Awake() { gameObject.hideFlags = HideFlags.None; }
    }
}
