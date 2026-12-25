using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    // Requests from players (host only) and giving gear effects. See Research.cs.
    internal static partial class Research
    {
        // ---------------- requests ----------------
        public static void Handle(Request r, ulong sender)
        {
            if (r == null) return;
            var S = Store.S;
            bool allowed = Plugin.Config2.AnyoneCanUse.Value || sender == NetworkManager.ServerClientId;
            switch (r.Type)
            {
                case "hello":
                    Net.SendStateTo(sender);
                    Weapons.TellSpent(sender); // empty grenade casings
                    return;

                case "rename":
                    if (!allowed || r.Robot < 0 || r.Robot >= S.Robots.Count) return;
                    var name = Names.Clean(r.Name);
                    S.Robots[r.Robot].Name = name == "" ? Names.Random() : name;
                    break;

                case "start":
                    {
                        if (!allowed || !AtCompany || r.Robot < 0 || r.Robot >= S.Robots.Count) return;
                        var robot = S.Robots[r.Robot];
                        var g = Catalog.Get(r.GearId);
                        if (robot.Busy || g == null || Weapons.IsCopy(r.Item) || !KeyResearch.Feeds(g, r.Item)) return; // not our own weapons: robots make those for free
                                                                                                                        // nothing bought in a store, and no money scrap (the host checks the exact item handed in)
                        if (NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(r.NetId, out var handed))
                        {
                            var why = Bought.Refusal(handed.GetComponent<GrabbableObject>());
                            if (why != null) { Net.ReplyTo(sender, new Reply { Type = "notice", Text = why + "." }); return; }
                        }
                        else if (Bought.IsMoneyName(r.Item)) { Net.ReplyTo(sender, new Reply { Type = "notice", Text = $"{r.Item} is money: it can't be researched." }); return; }
                        if (!CanResearch(g, r.Track)) return;
                        robot.Current = new Project
                        {
                            GearId = g.Id,
                            Track = r.Track,
                            InputItem = r.Item,
                            InputValue = r.Value,
                            Palette = r.Palette,
                            FinishQuota = FinishQuotaFor(1),
                            CancelAllowed = true,
                        };
                        if (!S.SeenItems.Contains(r.Item)) S.SeenItems.Add(r.Item);
                        ScrapShop.Researched(r.Item);
                        Spread.Lock(r.Item);
                        Net.ReplyTo(sender, new Reply { Type = "consume", Slot = r.Slot, Item = r.Item, NetId = r.NetId });
                        Net.NoticeAll($"{robot.Name} started researching {g.Name} ({TrackName(r.Track)}).");
                        TestLog.Log("RESEARCH", $"start robot={r.Robot} gear={g.Id} track={r.Track} item=\"{r.Item}\" finish_quota={robot.Current.FinishQuota}");
                        break;
                    }

                case "confirm":
                    {
                        // walked up to the robot and confirmed its finished research: the result, the notice and the celebration
                        if (!AtCompany) { Plugin.Log.LogInfo($"Confirm at robot {r.Robot}: not at the Company; nothing done"); return; }
                        if (!Confirm(r.Robot)) return; // Confirm logs why
                        TestLog.Log("RESEARCH", $"confirmed robot={r.Robot}");
                        break;
                    }

                case "retarget":
                    {
                        // R on a placed item: switch which project it goes to, until you leave the Company that day
                        if (!allowed || r.Robot < 0 || r.Robot >= S.Robots.Count) return;
                        var robot = S.Robots[r.Robot];
                        var pr = robot.Current;
                        var g = Catalog.Get(r.GearId);
                        if (pr == null || !pr.CancelAllowed || g == null || !KeyResearch.Feeds(g, pr.InputItem)) return;
                        if (!CanResearch(g, r.Track)) return;
                        pr.GearId = g.Id; pr.Track = r.Track;
                        TestLog.Log("RESEARCH", $"retarget robot={r.Robot} gear={g.Id} track={r.Track}");
                        Net.NoticeAll($"{robot.Name} will research {g.Name} ({TrackName(r.Track)}).", r.Robot);
                        break;
                    }

                case "move":
                    {
                        if (!allowed || !AtCompany || r.Robot < 0 || r.Robot >= S.Robots.Count || r.Pos == null || r.Pos.Length != 4) return;
                        var robot = S.Robots[r.Robot];
                        robot.Placed = true; robot.X = r.Pos[0]; robot.Y = r.Pos[1]; robot.Z = r.Pos[2]; robot.Yaw = r.Pos[3];
                        break;
                    }

                case "moveother":
                    // another mod's thing (Api.AddMovable) placed with B
                    if (!allowed || !AtCompany || !Movables.OnHost(r)) return;
                    break;

                case "cancel":
                    {
                        if (!allowed || r.Robot < 0 || r.Robot >= S.Robots.Count) return;
                        var robot = S.Robots[r.Robot];
                        if (robot.Current == null || !robot.Current.CancelAllowed) return;
                        var back = SpawnScrapAtBench(r.Robot, robot.Current.InputItem, robot.Current.InputValue);
                        if (back != null) Net.ReplyTo(sender, new Reply { Type = "grab", Item = robot.Current.InputItem, NetId = back.NetworkObjectId });
                        Net.NoticeAll($"{robot.Name} stopped researching and returned the {robot.Current.InputItem}.");
                        robot.Current = null;
                        break;
                    }

                case "make":
                    {
                        // a robot makes unlocked gear for free; it takes until the deadline day and repeats
                        if (!allowed || !AtCompany || r.Robot < 0 || r.Robot >= S.Robots.Count) return;
                        var robot = S.Robots[r.Robot];
                        var g = Catalog.Get(r.GearId);
                        // passive upgrades are permanent once researched: nothing to make
                        if (robot.Busy || g == null || g.Id == "robot" || Catalog.IsPassive(g) || !Rules.On(g.Id) || !S.Progress(g.Id).Unlocked) return;
                        robot.Making = new Production { GearId = g.Id, FinishQuota = FinishQuotaFor(1) };
                        Net.NoticeAll($"{robot.Name} is making {g.Name}: {Yield(g.Id)} ready on the deadline day.");
                        break;
                    }

                case "stopmake":
                    {
                        if (!allowed || r.Robot < 0 || r.Robot >= S.Robots.Count || S.Robots[r.Robot].Making == null) return;
                        S.Robots[r.Robot].Making = null;
                        break;
                    }

                case "use":
                    if (r.Pos == null || r.Pos.Length < 3 || !Rules.On(r.GearId)) return;
                    GearUse.OnHost(r);
                    return; // nothing saved changes

                case "packup":
                    TrapItems.OnHost(r, sender);
                    return; // nothing saved changes

                case "setdown":
                    TrapItems.OnSetDown(r, sender);
                    return; // nothing saved changes

                case "beam":
                    // a ray gun's shot: everyone sees the beam
                    if (r.Pos != null && r.Pos.Length >= 6) Net.NoticeAllRaw(new Reply { Type = "beam", Item = r.GearId, Pos = r.Pos, Slot = r.Slot });
                    return;

                case "lamp":
                    Net.NoticeAllRaw(new Reply { Type = "lamp", NetId = (ulong)r.Slot, Slot = r.Value });
                    return;

                case "consumed":
                    {
                        // a player's game took an item it handed in out of its slot: everyone else does the same with that exact
                        // item, then it's deleted (after a moment, so the "unslot" message gets there before the delete does)
                        if (!NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(r.NetId, out var cobj) || !cobj.IsSpawned) return;
                        var cg = cobj.GetComponent<GrabbableObject>();
                        if (cg == null || (cg.playerHeldBy != null && cg.playerHeldBy.actualClientId != sender)) return; // only your own things
                        Net.NoticeAllRaw(new Reply { Type = "unslot", NetId = r.NetId });
                        StartOfRound.Instance.StartCoroutine(DespawnSoon(cobj));
                        return;
                    }

                case "recharge":
                case "reload":
                    Ammo.OnHost(r); // the ship's charger, or store ammo
                    return;

                case "despawn":
                    {
                        // an item used up for research that the game couldn't delete from the player's slot itself
                        if (ulong.TryParse(r.Name, out var did) && NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(did, out var dobj) && dobj.IsSpawned)
                        { dobj.Despawn(true); TestLog.Log("RESEARCH", $"despawned id={did}"); }
                        return;
                    }

                case "spend":
                    {
                        // the host keeps each gear item's real number of uses (it's what gets saved) and tells everyone
                        if (!ulong.TryParse(r.Name, out var nid) || !NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(nid, out var nobj)) return;
                        var gi = nobj.GetComponent<GearItem>();
                        if (gi == null) return;
                        if (gi.UsesLeft < 0) gi.UsesLeft = GearUse.UsesFor(gi.GearId, S.Progress(gi.GearId).DurationLevel);
#if DEBUG
                        if (!S.DebugUnlimited)
#endif
                            // the host's own use already counted on this very item (it's the same object here): not twice
                            if (gi.UsesLeft != int.MaxValue && sender != NetworkManager.Singleton.LocalClientId) gi.UsesLeft = Mathf.Max(0, gi.UsesLeft - 1);
                        Net.NoticeAllRaw(new Reply { Type = "uses", NetId = nid, Slot = gi.UsesLeft });
                        return;
                    }

                case "take":
                    {
                        // free: one this robot made, picked up off its bench
                        var g = Catalog.Get(r.GearId);
                        if (g == null || !Rules.On(g.Id) || !AtCompany || string.IsNullOrEmpty(r.Player) || r.Robot < 0 || r.Robot >= S.Robots.Count) return;
                        var p = S.Progress(g.Id);
                        var ready = S.Robots[r.Robot].Ready;
                        if (!p.Unlocked || !ready.TryGetValue(g.Id, out var have) || have <= 0) return;
                        if (Catalog.IsPassive(g))
                        {
                            // made before passives became permanent (old saves): nothing to give, so clear it off the bench
                            ready.Remove(g.Id);
                            Net.ReplyTo(sender, new Reply { Type = "notice", Text = $"{g.Name} is permanent for the whole crew now. Nothing to take." });
                            break;
                        }
                        if (have == 1) ready.Remove(g.Id); else ready[g.Id] = have - 1;
                        Give(r.Player, g, p);
                        Net.ReplyTo(sender, new Reply { Type = "notice", Text = $"You took {g.Name} ({DurationName(g, p.DurationLevel)})." });
                        break;
                    }

                case "buyscrap":
                    {
                        // CRD SCRAP: any scrap, delivered at the Company
                        if (!ScrapShop.Buy(r, sender)) return;
                        break;
                    }

                case "buy":
                    {
                        // CRD STORE on the ship's terminal, from anywhere; it comes by dropship
                        if (!Shop.Buy(r, sender)) return;
                        break;
                    }

                case "chutebought":
                    // a bought item went into ShipInventoryUpdated's chute; it's bought again when it comes out
                    Bought.Chute.OnHost(r);
                    break;

                case "usekit":
                    if (!Kits.OnHost(r, sender)) return;
                    break;

                default: return;
            }
            Store.Save();
            Net.BroadcastState();
        }

        /// <summary>Gives a player a piece of gear at its current level and duration (replacing any they had).</summary>
        static void Give(string player, GearDef g, GearProgress p)
        {
            if (UsableItems.IsItemGear(g.Id) || g.SpawnItem != null)
            {
                // usable gear and weapons are real items: they appear at the player's feet
                var pl = StartOfRound.Instance?.allPlayerScripts?.FirstOrDefault(x => x != null && x.isPlayerControlled && Effects.PlayerKey(x) == player);
                var at = pl != null ? pl.transform.position : (StartOfRound.Instance?.elevatorTransform.position ?? Vector3.zero);
                if (g.SpawnItem != null)
                    Bought.Mark(UsableItems.SpawnByName(g.SpawnItem, at), "made by a robot"); // free gear isn't research scrap either
                else UsableItems.SpawnFor(g.Id, at);
                return;
            }
            GiveEffect(player, g, p);
        }

        /// <summary>Deletes a used-up item for everyone, a moment after they were told to take it out of their slots.</summary>
        static System.Collections.IEnumerator DespawnSoon(NetworkObject no)
        {
            yield return new WaitForSeconds(0.5f);
            if (no != null && no.IsSpawned) { no.Despawn(true); TestLog.Log("RESEARCH", $"despawned id={no.NetworkObjectId}"); }
        }

        /// <summary>Turns passive gear on for a player (replacing any they had).</summary>
        internal static void GiveEffect(string player, GearDef g, GearProgress p)
        {
            var list = Store.S.EffectsOf(player);
            list.RemoveAll(e => e.GearId == g.Id);
            list.Add(NewEffect(g, p, FinishQuotaFor(1)));
        }

        /// <summary>Would turning this on now be stronger or last longer than what the player has (their own effects, and the
        /// crew's permanent researched level)? Every game can answer.</summary>
        internal static bool WouldImprove(string player, GearDef g)
        {
            var fresh = NewEffect(g, Store.S.Progress(g.Id), Store.S.NextDeadline);
            if (Effects.ResearchedLevel(g.Id) >= fresh.Level) return false; // researched passives are already on for good
            return !Effects.Affecting(player, g.Id).Any(e => e.Level >= fresh.Level && Lasting(e) >= Lasting(fresh));
        }

        /// <summary>For comparing how long effects last: moons, then quotas, then permanent.</summary>
        internal static int Lasting(ActiveEffect e) => e.Permanent ? int.MaxValue : e.UntilQuota >= 0 ? 1000 + e.UntilQuota : e.MoonsLeft;

        static ActiveEffect NewEffect(GearDef g, GearProgress p, int nextDeadline)
        {
            var eff = new ActiveEffect { GearId = g.Id, Level = p.EffectLevel };
            int quotas = Quotas(g.Id, p.DurationLevel);
            if (quotas >= Permanent) eff.Permanent = true;
            else if (quotas <= 0) eff.MoonsLeft = 1;
            else eff.UntilQuota = nextDeadline + quotas - 1;
            return eff;
        }
    }
}
