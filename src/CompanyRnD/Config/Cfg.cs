using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;

namespace CompanyRnD
{
    internal enum GearScope { Individual, Global }
    internal enum ResearchOnFiring { Keep, Restart, Delete }

    internal class Cfg
    {
        public ConfigEntry<bool> KeepGear, KeepScrap, KeepUpgrades, KeepCosmetics;
        public ConfigEntry<ResearchOnFiring> FiredResearch;
        public ConfigEntry<bool> AnyoneCanUse;
        public ConfigEntry<float> CostCurveBase;
        public ConfigEntry<bool> Spoilers;
        public ConfigEntry<bool> BuyStockVersion;
        public ConfigEntry<bool> ShowUsesLeft;
        public ConfigEntry<string> HeadlampKey, EffectsKey;
        public ConfigEntry<bool> ShowEffects;
        public ConfigEntry<float> PriceMultiplier;
        public ConfigEntry<string> GlobalPriceMultiplier;
        public ConfigEntry<string> ExtraTags;
#if DEBUG
        public ConfigEntry<bool> DebugCommands;
        public ConfigEntry<bool> TestLog;
#endif

        public Cfg(ConfigFile c)
        {
            KeepGear = c.Bind("Getting fired", "KeepGear", true, "Keep players' active gear effects when the crew is fired.");
            KeepScrap = c.Bind("Getting fired", "KeepScrap", true, "Keep stored scrap and specimens when fired. (Storage arrives in a later version.)");
            KeepUpgrades = c.Bind("Getting fired", "KeepUpgrades", true, "Keep research unlocks and levels when fired.");
            KeepCosmetics = c.Bind("Getting fired", "KeepCosmetics", true, "Keep shelves and displays when fired. (Arrives in a later version.)");
            FiredResearch = c.Bind("Getting fired", "ResearchInProgress", ResearchOnFiring.Keep, "What happens to research in progress when fired: Keep, Restart (starts its timer again) or Delete.");
            HeadlampKey = c.Bind("Interface", "HeadlampKey", "H", "Key that turns your Headlamp on and off (a key name like H, L or F1).");
            ShowEffects = c.Bind("Interface", "ShowEffects", true, "Show the list of this mod's effects on you and how long each has left. If false, it never shows.");
            EffectsKey = c.Bind("Interface", "EffectsKey", "J", "Key that hides or shows the list of effects until you press it again or restart the game (a key name like J, K or F2; None for no key).");
            ShowUsesLeft = c.Bind("Interface", "ShowUsesLeft", true, "Show how many uses a held gear item has left, in the tips at the top right.");
            BuyStockVersion = c.Bind("Upgrades", "BuyStockVersion", false, "Upgrading a piece of vanilla gear upgrades every copy. If true, CRD STORE on the terminal also sells an un-upgraded \"(stock)\" copy of each. Restart to apply.");
            AnyoneCanUse = c.Bind("Multiplayer", "AnyoneCanUse", true, "If false, only the host can start, cancel or rename research. Anyone can still buy gear for themselves.");
            CostCurveBase = c.Bind("Balance", "CostCurveBase", 2f, "Improvement step n needs CostCurveBase^(n-1) copies of the scrap (2 = 1, 2, 4, 8...). Any upgrade path can have its own curve instead: see the CostCurve settings in each [Gear] and [Vanilla] section.");
            PriceMultiplier = c.Bind("Balance", "PriceMultiplier", 1f, "Multiplies every gear price in CRD STORE (not the (stock) copies). The host's setting applies to everyone.");
            GlobalPriceMultiplier = c.Bind("Balance", "GlobalPriceMultiplier", "n", "Also multiplies the price of passive upgrades whose Scope is Global. n = the number of players in the lobby, counted each time the ship lands or goes into orbit (the price stays the same in between). It can be n, a number (1 = no extra cost, 2 = double), or a number times n (0.5n = half the number of players). If it can't be read, n is used. The host's setting applies to everyone.");
            Spoilers = c.Bind("Interface", "Spoilers", false, "If true, the bench lists every project and its inputs from the start. If false, you only see projects for items you've held at the bench.");
#if DEBUG
            TestLog = c.Bind("Debug", "TestLog", false, "Write a [RNDTEST] line to the log for everything gear, weapons and research do, so a test run can be checked afterwards. Debug builds only.");
            DebugCommands = c.Bind("Debug", "Commands", false, "Testing shortcuts typed into chat (open it with /), host only. Type 'crd help' in chat for the list. Debug builds only.");
#endif
            ExtraTags = c.Bind("Modded scrap", "ExtraTags", "", "Give research tags to any scrap, e.g.  Golden Spoon=metal; Leaf Blower=air,noisy");
        }
    }
}
