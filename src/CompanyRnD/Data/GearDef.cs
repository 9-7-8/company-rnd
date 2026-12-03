using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>One piece of researchable gear.</summary>
    internal class GearDef
    {
        public string Id, Name, Effect;
        public string[] Items = new string[0];   // exact item names that feed it
        public string[] Tags = new string[0];    // any item with one of these tags feeds it
        public int BasePrice;
        public int MaxEffect = 0;                // 0 = no cap
        public Func<float, string> DescribeLevel;  // text for an effect level (a fraction if the config changes how much levels give)
        public string Look;                      // usable gear: the vanilla item whose model it borrows (null = passive effect)
        public UnityEngine.Color Tint = UnityEngine.Color.white;
        public float Battery;                    // battery guns: share of a full charge one shot uses (0 = not a battery gun)
        public string SpawnItem;                 // gear that is a ready-made item (vanilla or a copy): its item name
        public string SpawnExtra; public int SpawnExtraCount; // and something that comes with it (shells)
        public string Vanilla;                   // an upgrade path for this vanilla item (by item name): no unlock, upgrades every copy
        public string[] VTracks;                 // which tracks that vanilla item has
        public string Requires;                  // another gear that has to be unlocked before this one can be researched
        public float Cooldown = 10f;             // usable gear: seconds between uses at cooldown level 0
        public string Model;
        public string Hold;                      // held like this vanilla item instead of Look
        public UnityEngine.Vector3 ModelTurn;    // how our own model is turned in the item, in degrees ("crd turn x y z" finds it)
        public string ModelFrom;
        public string ModelPart;                 // a second prop that sits on the model as a separate moving part (the grapple's claw)                 // "Turret": copy the map turret's gun (no legs) as the model; Look still sets how it's held                     // usable gear: our own prop model (Props/<Model>), used instead of the borrowed look when present
    }
}
