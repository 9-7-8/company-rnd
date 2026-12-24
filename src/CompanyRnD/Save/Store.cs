using System;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

namespace CompanyRnD
{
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

        /// <summary>A fresh save. The host's new game gets StartingRobots robots; a client's placeholder (replaced by the
        /// host's state as soon as it arrives) keeps one.</summary>
        public static SaveState NewState(int robots = 1)
        {
            var s = new SaveState { PlaceVersion = CurrentPlaceVersion };
            for (int i = 0; i < robots; i++) s.Robots.Add(new Robot { Name = Names.Random() });
            return s;
        }

        static string FilePath()
        {
            var slot = GameNetworkManager.Instance?.currentSaveFileName ?? "LCSaveFile1";
            return Path.Combine(Application.persistentDataPath, "CompanyRnD", slot + ".json");
        }

        /// <summary>The R&amp;D save as it is on disk, without loading it (0.20.0: the game puts the ship's items back before
        /// this save loads). Null if there's none or it can't be read.</summary>
        public static SaveState Peek()
        {
            try
            {
                var p = FilePath();
                return File.Exists(p) ? JsonConvert.DeserializeObject<SaveState>(File.ReadAllText(p)) : null;
            }
            catch (Exception e) { Plugin.Log.LogWarning($"Couldn't read the R&D save early: {e.Message}"); return null; }
        }

        public static void Load()
        {
            try
            {
                var p = FilePath();
                // a new game (or a deleted save) in this slot starts fresh, with a new robot name
                var game = Path.Combine(Application.persistentDataPath, GameNetworkManager.Instance?.currentSaveFileName ?? "LCSaveFile1");
                if (File.Exists(p) && !File.Exists(game)) { File.Delete(p); Plugin.Log.LogInfo("New game in this slot: R&D data reset."); }
                S = File.Exists(p) ? JsonConvert.DeserializeObject<SaveState>(File.ReadAllText(p)) : NewState(Plugin.Config2.StartingRobots.Value);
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
                S.Bought = Bought.TakeLoaded(); // network ids from the last session mean nothing now: the ship's items were just matched again
                Plugin.Log.LogInfo($"Loaded R&D save from {p}");
            }
            catch (Exception e)
            {
                Plugin.Log.LogError($"Couldn't load R&D save, starting fresh: {e}");
                S = NewState(Plugin.Config2.StartingRobots.Value);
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
}
