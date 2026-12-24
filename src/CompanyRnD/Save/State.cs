using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;

namespace CompanyRnD
{
    internal class Project
    {
        public string GearId;
        public string Track;        // "unlock", "effect" or "duration"
        public string InputItem;    // to give it back on cancel
        public string Palette;      // repairs: the broken robot's colour, kept by the new robot
        public int InputValue;
        public int FinishQuota;     // finishes on the deadline day of this quota index
        public bool CancelAllowed;  // true until the ship leaves the Company that day
        public bool Done;           // finished, waiting for a player to walk up to the robot and confirm it (see Research.ConfirmAtRobot)
    }

    /// <summary>A robot making gear for free (instead of researching). Takes until the deadline day; repeats.</summary>
    internal class Production
    {
        public string GearId;
        public int FinishQuota;
        public bool Repeat = true;
    }

    internal class Robot
    {
        public string Name;
        public string Palette = "factory";
        public Project Current;
        public Production Making;   // free gear being made (a robot does one job at a time)
        public Dictionary<string, int> Ready = new Dictionary<string, int>(); // gear it made, sitting on its bench to take
        public bool Busy => Current != null || Making != null;
        // where its station stands at the Company (set when first placed or moved)
        public bool Placed;
        public float X, Y, Z, Yaw;
    }

    internal class GearProgress
    {
        public bool Unlocked;
        public int EffectLevel = 1;
        public int DurationLevel = 0;   // 0 one moon, 1 one quota, 2..10 that many quotas, 11 permanent
        public int EffectCopies, DurationCopies;
        public int YieldLevel, YieldCopies;         // usable gear: +1 per buy or production run per level
        public int CooldownLevel, CooldownCopies;   // usable gear: shorter wait between uses (minimum 1 s)
    }

    internal class ActiveEffect
    {
        public string GearId;
        public int Level;
        public int MoonsLeft;      // > 0: counts moons
        public int UntilQuota = -1; // >= 0: lasts until that quota's deadline day
        public bool Permanent;
    }

    internal class SaveState
    {
        public int Version = 1;
        public int PlaceVersion = 0; // bumped when the default placement changes, so old spots are redone
#if DEBUG
        public bool DebugUnlimited;  // crd test: gear items never run out of uses (crd limited turns it off). Debug builds only
#endif
        public List<Robot> Robots = new List<Robot>();
        public Dictionary<string, GearProgress> Gear = new Dictionary<string, GearProgress>();
        public Dictionary<string, List<ActiveEffect>> Players = new Dictionary<string, List<ActiveEffect>>();
        public List<string> SeenItems = new List<string>(); // for "no spoilers"
        public List<DecorSpot> CompanyDecor = new List<DecorSpot>(); // ship furniture placed outside at the Company
        public Dictionary<string, float[]> Movables = new Dictionary<string, float[]>(); // 0.19.11: other mods' things moved with B (Api.AddMovable): x, y, z, yaw
        public List<StoredItem> StoredItems = new List<StoredItem>(); // items left at the Company, put back next visit
        public List<string> Orders = new List<string>();
        public List<string> ScrapOrders = new List<string>();     // CRD SCRAP orders: they come at the Company (5hf)
        public List<string> PickedUpScrap = new List<string>();   // scrap names anyone has held (CRD SCRAP's list)
        public List<string> SoldScrap = new List<string>();       // scrap names sold to the Company
        public List<string> ResearchedScrap = new List<string>(); // scrap names a robot has researched
        public Dictionary<string, List<string>> LockedFeeds = new Dictionary<string, List<string>>(); // even spread (5hh): scrap's projects, fixed the first time it's researched    // CRD STORE orders not delivered yet, as of the game's last save in orbit
        public int OnTheWay;         // how many ordered items are on the way right now (for everyone's terminal)
        public int FiredFrom = -1;   // fired, and the end dates haven't been moved yet: how many quotas had been met (-1: not fired)
        public int NextDeadline;     // the quota the next deadline day ends, worked out by the host (players who join late don't get the game's count)
        public Dictionary<string, int> Stock = new Dictionary<string, int>(); // (old saves) moved onto robot 0's bench on load
        // 0.20.0: bought items can't be researched (Bought.cs)
        public List<ulong> Bought = new List<ulong>();          // this session's bought items, by network id (the host's list, sent to everyone)
        public List<int> BoughtSaved = new List<int>();         // at the game's last save: the places of the bought ones in the ship's item list
        public List<string> BoughtSavedNames = new List<string>(); // and their names (a check when they're put back)
        public int BoughtSavedCount;                            // and how many items that list had
        public List<string> ChuteBought = new List<string>();   // bought items in ShipInventoryUpdated's chute: "name|value"
        public int Shelves;                                     // 0.20.8: Storage Shelves bought (CompanyShelves.cs); each one's spot is in Movables
        public List<ulong> ShelfIds = new List<ulong>();        // 0.20.8: this visit's shelves, by network id (the host's list, sent to everyone)
        public List<int> SpentSaved = new List<int>();          // 0.20.7: at the game's last save, the places of empty grenade casings (same list as BoughtSaved)

        public GearProgress Progress(string id)
        {
            if (!Gear.TryGetValue(id, out var p)) Gear[id] = p = new GearProgress();
            return p;
        }

        public List<ActiveEffect> EffectsOf(string player)
        {
            if (!Players.TryGetValue(player, out var l)) Players[player] = l = new List<ActiveEffect>();
            return l;
        }
    }
}
