using System;
using System.Reflection;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>0.20.9: what an item weighs now, in the game's Item.weight units. Extermination Crew (0.4.38+, soft, by reflection) can give a
    /// monster's dropped scrap a weight other than its Item's, and asks mods that add or take away carried weight to use its
    /// Api.WeightOf, so pick-up and drop always match. Without it (or an older version), the Item's own weight.</summary>
    internal static class EcWeight
    {
        static Func<GrabbableObject, float> of;
        static bool looked;

        internal static float Of(GrabbableObject g)
        {
            if (g == null || g.itemProperties == null) return 1f;
            if (!looked)
            {
                looked = true;
                try
                {
                    var m = TypeFinder.Find("ExterminationCrew.Api")?.GetMethod("WeightOf", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(GrabbableObject) }, null);
                    if (m != null && m.ReturnType == typeof(float)) of = (Func<GrabbableObject, float>)Delegate.CreateDelegate(typeof(Func<GrabbableObject, float>), m);
                }
                catch (Exception) { of = null; }
            }
            if (of != null) try { return of(g); } catch (Exception) { /* fall back to the Item's weight */ }
            return g.itemProperties.weight;
        }

        /// <summary>What it adds to a player's carryWeight (never below nothing).</summary>
        internal static float Extra(GrabbableObject g) => Mathf.Max(0f, Of(g) - 1f);
    }
}
