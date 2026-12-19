using System.Linq;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace CompanyRnD
{
    [BepInPlugin(Guid, Name, Version)]
    [BepInDependency("ainavt.lc.lethalconfig", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency("evaisa.lethallib")]
    [BepInDependency(StoreSectionsLink.Guid, BepInDependency.DependencyFlags.SoftDependency)]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "nine78.companyrnd";
        public const string Name = "Company R&D";
        public const string Version = "0.19.12";

        internal static ManualLogSource Log;
        internal static Cfg Config2;

        private void Awake()
        {
            Log = Logger;
            MoveOldConfig();
            Config2 = new Cfg(Config);
            Rules.Bind(Config);
            // only these two are read once at start: every other setting is read each time it's used, so it applies live
            var needRestart = new[] { "Upgrades/BuyStockVersion", "Modded scrap/ExtraTags" };
            var live = Config.Keys.Select(k => k.Section + "/" + k.Key).Where(k => !needRestart.Contains(k)).ToArray();
            LethalConfigSupport.TryRegister(Config, "Research and upgrade every item at the R&D bench. Only BuyStockVersion and ExtraTags need a restart.", Logger, live);
            Catalog.LoadExternalTagFiles(Paths.PluginPath);
            Stations.LoadBundle(System.IO.Path.GetDirectoryName(Info.Location));
            BrokenRobotItem.Register(Stations.Bundle);
            UsableItems.Register();
            Specimens.Register();
            TrapItems.Register();   // last: saves store items by their place in the list
            new Harmony(Guid).PatchAll(typeof(Plugin).Assembly);

            // A persistent object that runs the bench, research checks and the menu
            var go = new GameObject("CompanyRnD.Runner");
            DontDestroyOnLoad(go);
            go.hideFlags = HideFlags.HideAndDontSave;
            var runner = go.AddComponent<Runner>();
#if DEBUG
            SelfTest.Start(runner);   // only with --rnd-selftest (Debug builds only)
            MpTest.Start(runner);     // only with --rnd-mp (two-player check, Debug builds only)
            MpDecorTest.Start(runner); // only with --rnd-mp-decor (Company furniture seen by a client, Debug builds only)
            MpItemsTest.Start(runner); // only with --rnd-mp-items (a client carries our items into the ship, 5gj, Debug builds only)
#endif
            Log.LogInfo($"{Name} {Version} loaded");
#if DEBUG
            CompanyRnD.TestLog.Startup();
#endif
        }

        /// <summary>Up to 0.3.x the plugin ID (and so the settings file's name) was different: carry the old
        /// settings over once, so nobody's settings reset.</summary>
        void MoveOldConfig()
        {
            try
            {
                // the 0.3.x file: the other one whose name ends the same way
                const string End = ".companyrnd.cfg";
                var oldPath = System.Array.Find(System.IO.Directory.GetFiles(Paths.ConfigPath, "*" + End), f =>
                    f.EndsWith(End, System.StringComparison.OrdinalIgnoreCase)
                    && !string.Equals(System.IO.Path.GetFileName(f), Guid + ".cfg", System.StringComparison.OrdinalIgnoreCase));
                if (oldPath == null) return;
                if (!System.IO.File.Exists(Config.ConfigFilePath) || new System.IO.FileInfo(Config.ConfigFilePath).Length == 0)
                {
                    System.IO.File.Copy(oldPath, Config.ConfigFilePath, true);
                    Config.Reload();
                    Logger.LogInfo("Carried settings over from the old settings file");
                }
                System.IO.File.Move(oldPath, oldPath + ".old");
            }
            catch (System.Exception e) { Logger.LogWarning($"Couldn't carry over the old settings: {e.Message}"); }
        }
    }
}
