using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;

namespace CompanyRnD
{
    internal enum ResearchOnFiring { Keep, Restart, Delete }

    internal class Cfg
    {
        public ConfigEntry<bool> KeepGear, KeepScrap, KeepUpgrades;
        public ConfigEntry<ResearchOnFiring> FiredResearch;
        public ConfigEntry<bool> AnyoneCanUse;
        public ConfigEntry<float> CostCurveBase;
        public ConfigEntry<bool> Spoilers;
        public ConfigEntry<bool> BuyStockVersion;
        public ConfigEntry<bool> ShowUsesLeft;
        public ConfigEntry<string> HeadlampKey, EffectsKey;
        public ConfigEntry<bool> ShowEffects, ShowEffectDetails, RobotNames;
        public ConfigEntry<bool> PickupTip, PickupTipProjects, PickupTipOnlyAtCompany;
        public ConfigEntry<float> PriceMultiplier;
        public ConfigEntry<int> StartingRobots;
        public ConfigEntry<float> SetDownDelay;
        public ConfigEntry<ScrapListed> ScrapListed;
        public ConfigEntry<float> ScrapPriceTimes;
        public ConfigEntry<string> ExtraTags;
        public ConfigEntry<bool> RefuseBought, ShipUpgradesResearched, GoldStoreUpgradesResearched;
        public ConfigEntry<string> MoneyScrap;
#if DEBUG
        public ConfigEntry<bool> DebugCommands;
        public ConfigEntry<bool> TestLog;
#endif

        public Cfg(ConfigFile c)
        {
            KeepGear = c.Bind("Getting fired", "KeepGear", true, "Keep players' timed gear effects (from kits used in versions before researched upgrades became permanent) when the crew is fired. Researched upgrades, including the permanent passive ones, follow KeepUpgrades.");
            KeepScrap = c.Bind("Getting fired", "KeepScrap", true, "Keep scrap and specimens stored at the Company when fired.");
            KeepUpgrades = c.Bind("Getting fired", "KeepUpgrades", true, "Keep research unlocks and levels when fired. This includes the passive upgrades (Plating, Featherfall and the rest), which are permanent for the whole crew once researched.");
            FiredResearch = c.Bind("Getting fired", "ResearchInProgress", ResearchOnFiring.Keep, "What happens to research in progress when fired: Keep, Restart (starts its timer again) or Delete. Research that finished but wasn't confirmed at its robot yet counts as in progress: with Keep it still waits there to be confirmed.");
            HeadlampKey = c.Bind("Interface", "HeadlampKey", "H", "Key that turns your Headlamp on and off (a key name like H, L or F1).");
            ShowEffects = c.Bind("Interface", "ShowEffects", true, "Show the list of this mod's effects on you and how long each has left. If false, it never shows.");
            ShowEffectDetails = c.Bind("Interface", "ShowEffectDetails", true, "Under each effect on the list, a short line saying what it does for you (at your level) and what happens when it ends. If false, the list shows only names and time left.");
            EffectsKey = c.Bind("Interface", "EffectsKey", "J", "Key that hides or shows the list of effects until you press it again or load or join a game (a key name like J, K or F2; None for no key).");
            RobotNames = c.Bind("Interface", "RobotNames", true, "When you look at a research robot at the Company (crosshair on it, within about 4 m), its name shows above its head, with what it's working on under it. It fades when you look away. Only on your own screen. If false, it never shows.");
            PickupTip = c.Bind("Interface", "PickupTip", true, "When you pick up scrap that can be researched, a tip says so (\"Research this!\"). If false, it never shows.");
            PickupTipProjects = c.Bind("Interface", "PickupTipProjects", true, "The pick-up tip names the projects the scrap can be used for (two, then how many more). If false, it only says it can be researched.");
            PickupTipOnlyAtCompany = c.Bind("Interface", "PickupTipOnlyAtCompany", true, "The pick-up tip shows only at the Company (Gordion). If false, it shows on every moon too.");
            ShowUsesLeft = c.Bind("Interface", "ShowUsesLeft", true, "Show how many uses a held gear item has left, in the tips at the top right.");
            BuyStockVersion = c.Bind("Upgrades", "BuyStockVersion", false, "Upgrading a piece of vanilla gear upgrades every copy. If true, CRD STORE on the terminal also sells an un-upgraded \"(stock)\" copy of each. Restart to apply.");
            AnyoneCanUse = c.Bind("Multiplayer", "AnyoneCanUse", true, "If false, only the host can start, cancel or rename research. Anyone can still buy gear for themselves.");
            CostCurveBase = c.Bind("Balance", "CostCurveBase", 2f, "Improvement step n needs CostCurveBase^(n-1) copies of the scrap (2 = 1, 2, 4, 8...). Any upgrade path can have its own curve instead: see the CostCurve settings in each [Gear] and [Vanilla] section.");
            PriceMultiplier = c.Bind("Balance", "PriceMultiplier", 1f, "Multiplies every gear price in CRD STORE (not the (stock) copies). The host's setting applies to everyone.");
            StartingRobots = c.Bind("Balance", "StartingRobots", 1, new ConfigDescription("How many research robots a new game starts with. Only a new save uses it: a save that already exists keeps its robots. The host's setting applies to everyone.", new AcceptableValueRange<int>(1, 50)));
            SetDownDelay = c.Bind("Traps", "SetDownDelay", 10f, new ConfigDescription("Seconds a packed-up turret or landmine you set back down stays switched off, so everyone can clear out. The host's setting applies.", new AcceptableValueRange<float>(0f, 120f)));
            ScrapListed = c.Bind("Scrap store", "Listed", CompanyRnD.ScrapListed.PickedUp, "Which scrap CRD SCRAP on the terminal sells: PickedUp (scrap anyone in this save has held), Sold (sold to the Company), Researched (researched by a robot), SoldOrResearched, All, or Off. The host's setting applies.");
            ScrapPriceTimes = c.Bind("Scrap store", "PriceTimes", 10f, new ConfigDescription("CRD SCRAP's price is this many times the scrap's highest normal value, so buying it to sell is never a profit. The host's setting applies.", new AcceptableValueRange<float>(1f, 100f)));
            Spoilers = c.Bind("Interface", "Spoilers", false, "If true, the bench and the terminal's CRD pages (ITEMS, MOONS, PROJECTS, CODEX, COLLECTION) list every project and its inputs from the start. If false, you only see scrap your crew has held at a bench and the projects it feeds; the rest shows as ??? or a count. Your own setting, not the host's.");
#if DEBUG
            TestLog = c.Bind("Debug", "TestLog", false, "Write a [RNDTEST] line to the log for everything gear, weapons and research do, so a test run can be checked afterwards. Debug builds only.");
            DebugCommands = c.Bind("Debug", "Commands", false, "Testing shortcuts typed into chat (open it with /), host only. Type 'crd help' in chat for the list. Debug builds only.");
#endif
            // 0.20.0, the owner's rule: money buys gear, scrap buys progression
            RefuseBought = c.Bind("Money and research", "RefuseBoughtItems", true, "Items bought from any store (the terminal's STORE, CRD STORE, other mods' store items, all delivered by the dropship) and gear a robot made can't be researched, even when the same kind of item found on a moon can. Each bought item is marked by itself and keeps its mark through saves, Company storage and ShipInventoryUpdated's chute. Scrap from CRD SCRAP stays researchable. The host's setting applies.");
            MoneyScrap = c.Bind("Money and research", "MoneyScrap", Bought.DefaultMoneyScrap, "Money, not scrap: these items can never be researched, wherever they came from (found, bought or paid out). Item names separated by commas; * stands for anything; case doesn't matter. The host's setting applies.");
            ShipUpgradesResearched = c.Bind("Money and research", "ShipUpgradesAreResearch", true, "The ship's upgrades (Teleporter, Inverse Teleporter, Signal translator, Loud horn) are Company R&D research projects instead of store purchases: the store doesn't list or sell them, and researching one installs it on the ship. One the ship already has counts as researched. Restart to apply. The host's setting applies.");
            GoldStoreUpgradesResearched = c.Bind("Money and research", "GoldStoreUpgradesAreResearch", true, "With LCGoldScrapMod: the Gold Store's upgrades (Directory-LOG, Cat o' Gold, Safe Box) are research projects instead of Gold Store purchases, the same way. Its tools, cosmetics and furniture stay in the Gold Store. Restart to apply. The host's setting applies.");
            ExtraTags = c.Bind("Modded scrap", "ExtraTags", "", "Give research tags to any scrap, e.g.  Golden Spoon=metal; Leaf Blower=air,noisy");
        }
    }
}
