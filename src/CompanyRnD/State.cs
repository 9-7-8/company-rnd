using System;
using System.Collections.Generic;
using System.IO;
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
        public bool DebugUnlimited;  // crd test: gear items never run out of uses (crd limited turns it off)
#else
        public bool DebugUnlimited => false;  // release builds: the crd commands that set it aren't there
#endif
        public List<Robot> Robots = new List<Robot>();
        public Dictionary<string, GearProgress> Gear = new Dictionary<string, GearProgress>();
        public Dictionary<string, List<ActiveEffect>> Players = new Dictionary<string, List<ActiveEffect>>();
        public List<string> SeenItems = new List<string>(); // for "no spoilers"
        public List<DecorSpot> CompanyDecor = new List<DecorSpot>(); // ship furniture placed outside at the Company
        public List<StoredItem> StoredItems = new List<StoredItem>(); // items left at the Company, put back next visit
        public List<string> Orders = new List<string>();    // CRD STORE orders not delivered yet, as of the game's last save in orbit
        public int OnTheWay;         // how many ordered items are on the way right now (for everyone's terminal)
        public int PricePlayers;     // how many players there were when the ship last landed or went into orbit (Global prices; 0 = not counted yet)
        public int FiredFrom = -1;   // fired, and the end dates haven't been moved yet: how many quotas had been met (-1: not fired)
        public int NextDeadline;     // the quota the next deadline day ends, worked out by the host (players who join late don't get the game's count)
        public Dictionary<string, int> Stock = new Dictionary<string, int>(); // (old saves) moved onto robot 0's bench on load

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

    internal static class Store
    {
        /// <summary>Current state. The host owns it; clients hold a copy sent by the host.</summary>
        public static SaveState S = NewState();

        public const int CurrentPlaceVersion = 3; // 3: rows run along the wall

        /// <summary>Deletes R&D files whose game save no longer exists (after "delete file" in the menu).</summary>
        public static void CleanUpOrphans()
        {
            try
            {
                var dir = Path.Combine(Application.persistentDataPath, "CompanyRnD");
                if (!Directory.Exists(dir)) return;
                foreach (var f in Directory.GetFiles(dir, "*.json"))
                    if (!File.Exists(Path.Combine(Application.persistentDataPath, Path.GetFileNameWithoutExtension(f))))
                    { File.Delete(f); Plugin.Log.LogInfo($"Removed R&D data for deleted save {Path.GetFileName(f)}"); }
            }
            catch (Exception e) { Plugin.Log.LogWarning($"Couldn't tidy R&D files: {e.Message}"); }
        }

        public static SaveState NewState()
        {
            var s = new SaveState { PlaceVersion = CurrentPlaceVersion };
            s.Robots.Add(new Robot { Name = Names.Random() });
            return s;
        }

        static string FilePath()
        {
            var slot = GameNetworkManager.Instance?.currentSaveFileName ?? "LCSaveFile1";
            return Path.Combine(Application.persistentDataPath, "CompanyRnD", slot + ".json");
        }

        public static void Load()
        {
            try
            {
                var p = FilePath();
                // a new game (or a deleted save) in this slot starts fresh, with a new robot name
                var game = Path.Combine(Application.persistentDataPath, GameNetworkManager.Instance?.currentSaveFileName ?? "LCSaveFile1");
                if (File.Exists(p) && !File.Exists(game)) { File.Delete(p); Plugin.Log.LogInfo("New game in this slot: R&D data reset."); }
                S = File.Exists(p) ? JsonConvert.DeserializeObject<SaveState>(File.ReadAllText(p)) : NewState();
                // made gear used to be a shared pile; it now sits on a robot's bench
                if (S.Stock.Count > 0 && S.Robots.Count > 0)
                {
                    foreach (var kv in S.Stock) { S.Robots[0].Ready.TryGetValue(kv.Key, out var n); S.Robots[0].Ready[kv.Key] = n + kv.Value; }
                    S.Stock.Clear();
                }
                if (S.PlaceVersion < CurrentPlaceVersion)
                {
                    foreach (var r in S.Robots) r.Placed = false;
                    S.PlaceVersion = CurrentPlaceVersion;
                }
                if (S.Robots.Count == 0) S.Robots.Add(new Robot { Name = Names.Random() });
                Plugin.Log.LogInfo($"Loaded R&D save from {p}");
            }
            catch (Exception e)
            {
                Plugin.Log.LogError($"Couldn't load R&D save, starting fresh: {e}");
                S = NewState();
            }
        }

        public static void Save()
        {
            try
            {
                var p = FilePath();
                Directory.CreateDirectory(Path.GetDirectoryName(p));
                File.WriteAllText(p, JsonConvert.SerializeObject(S, Formatting.Indented));
            }
            catch (Exception e) { Plugin.Log.LogError($"Couldn't save R&D data: {e}"); }
        }

        public static string ToJson() => JsonConvert.SerializeObject(S);
        public static void FromJson(string json) => S = JsonConvert.DeserializeObject<SaveState>(json) ?? S;
    }

    internal static class Names
    {
        static readonly System.Random rng = new System.Random();
        const string Vowels = "AEIOU";

        /// <summary>Three letters (at least one vowel and one consonant; Y is a consonant), a dash, three digits.</summary>
        public static string Random()
        {
            while (true)
            {
                var letters = new string(Enumerable.Range(0, 3).Select(_ => (char)('A' + rng.Next(26))).ToArray());
                bool vowel = letters.Any(c => Vowels.IndexOf(c) >= 0), consonant = letters.Any(c => Vowels.IndexOf(c) < 0);
                if (vowel && consonant) return $"{letters}-{rng.Next(1000):000}";
            }
        }

        /// <summary>Letters, numbers, spaces and punctuation; up to 36 characters.</summary>
        public static string Clean(string s)
        {
            var c = new string((s ?? "").Where(ch => ch < 128 && (char.IsLetterOrDigit(ch) || char.IsPunctuation(ch) || ch == ' ')).ToArray()).Trim();
            return c.Length > 36 ? c.Substring(0, 36) : c;
        }
    }
}
