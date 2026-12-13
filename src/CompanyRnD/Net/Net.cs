using System;
using Newtonsoft.Json;
using Unity.Collections;
using Unity.Netcode;

namespace CompanyRnD
{
    /// <summary>Host-authoritative messaging with named messages (no network prefabs needed).</summary>
    internal static class Net
    {
        const string MState = "CompanyRnD.State", MReq = "CompanyRnD.Req", MReply = "CompanyRnD.Reply", MRules = "CompanyRnD.Rules";

        static NetworkManager NM => NetworkManager.Singleton;
        public static bool IsHost => NM != null && NM.IsServer;
        public static bool InSession => NM != null && NM.IsListening;

        // 0.19.3: a player who joins asks the host for its research until it arrives (it used to ask once, and only if the
        // game's messaging was ready at that moment), so a late joiner's upgrades and effects list can't stay empty
        static bool started, registered, haveState;
        static int asks;
        static float nextAsk;

        /// <summary>Has this game got the research it plays by? The host's own save, or the host's copy on a client.</summary>
        public static bool HaveState => haveState;

        public static void Init()
        {
            started = true; registered = false; haveState = IsHost; asks = 0; nextAsk = 0f;
            Register();
        }

        /// <summary>Every frame (Runner.Update): a client that hasn't got the host's research yet asks again every 4 s.</summary>
        public static void Tick()
        {
            if (!started || NM == null || !InSession || StartOfRound.Instance == null) return;
            if (!registered) { Register(); return; }
            if (IsHost || haveState || asks >= 8 || UnityEngine.Time.realtimeSinceStartup < nextAsk) return;
            Plugin.Log.LogInfo($"No research from the host yet: asking again ({asks + 1})");
            Ask();
        }

        static void Ask()
        {
            asks++; nextAsk = UnityEngine.Time.realtimeSinceStartup + 4f;
            Send(new Request { Type = "hello" });
        }

        static void Register()
        {
            var cm = NM?.CustomMessagingManager;
            if (cm == null) return;
            registered = true;
            foreach (var n in new[] { MState, MReq, MReply, MRules }) cm.UnregisterNamedMessageHandler(n);
            // the host owns the state: never overwrite it with a (possibly older) copy of its own broadcast
            cm.RegisterNamedMessageHandler(MState, (id, r) =>
            {
                if (IsHost) return;
                r.ReadValueSafe(out string s); Store.FromJson(s);
                if (!haveState) { haveState = true; Plugin.Log.LogInfo($"Research in force (the host's, just arrived): {Effects.InForce()}"); }
                EffectsHud.Refresh();
            });
            cm.RegisterNamedMessageHandler(MRules, (id, r) => { if (IsHost) return; r.ReadValueSafe(out string s); Rules.FromJson(s); });
            cm.RegisterNamedMessageHandler(MReply, (id, r) => { r.ReadValueSafe(out string s); Runner.OnReply(JsonConvert.DeserializeObject<Reply>(s)); });
            cm.RegisterNamedMessageHandler(MReq, (id, r) =>
            {
                if (!IsHost) return;
                r.ReadValueSafe(out string s);
                Research.Handle(JsonConvert.DeserializeObject<Request>(s), id);
            });
            if (!IsHost) Ask();
        }

        static void Write(string name, string payload, Action<string, FastBufferWriter> send)
        {
            using (var w = new FastBufferWriter(FastBufferWriter.GetWriteSize(payload) + 16, Allocator.Temp, 1 << 22))
            {
                w.WriteValueSafe(payload);
                send(name, w);
            }
        }

        /// <summary>Client → host. On the host, handled directly.</summary>
        public static void Send(Request req)
        {
            if (IsHost) { Research.Handle(req, NM.LocalClientId); return; }
            Write(MReq, JsonConvert.SerializeObject(req), (n, w) =>
                NM.CustomMessagingManager.SendNamedMessage(n, NetworkManager.ServerClientId, w, NetworkDelivery.ReliableFragmentedSequenced));
        }

        /// <summary>Host → everyone: the whole state (it's small).</summary>
        public static void BroadcastState()
        {
            if (!IsHost) return;
            Write(MState, Store.ToJson(), (n, w) =>
                NM.CustomMessagingManager.SendNamedMessageToAll(n, w, NetworkDelivery.ReliableFragmentedSequenced));
        }

        /// <summary>Host → everyone: the per-item settings in force.</summary>
        public static void BroadcastRules()
        {
            if (!IsHost || NM.CustomMessagingManager == null) return;
            Write(MRules, Rules.ToJson(), (n, w) =>
                NM.CustomMessagingManager.SendNamedMessageToAll(n, w, NetworkDelivery.ReliableFragmentedSequenced));
        }

        public static void SendStateTo(ulong client)
        {
            if (!IsHost || client == NM.LocalClientId) return;
            Write(MRules, Rules.ToJson(), (n, w) => // first: what the state means depends on the rules
                NM.CustomMessagingManager.SendNamedMessage(n, client, w, NetworkDelivery.ReliableFragmentedSequenced));
            Write(MState, Store.ToJson(), (n, w) =>
                NM.CustomMessagingManager.SendNamedMessage(n, client, w, NetworkDelivery.ReliableFragmentedSequenced));
        }

        public static void ReplyTo(ulong client, Reply rep)
        {
            if (client == NM.LocalClientId) { Runner.OnReply(rep); return; }
            Write(MReply, JsonConvert.SerializeObject(rep), (n, w) =>
                NM.CustomMessagingManager.SendNamedMessage(n, client, w, NetworkDelivery.ReliableFragmentedSequenced));
        }

        /// <summary>Host → everyone (including itself): any reply.</summary>
        public static void NoticeAllRaw(Reply rep)
        {
            Runner.OnReply(rep);
            foreach (var c in NM.ConnectedClientsIds)
                if (c != NM.LocalClientId) ReplyTo(c, rep);
        }

        public static void NoticeAll(string text, int robot = -1, string anim = null)
        {
            var rep = new Reply { Type = "notice", Text = text, Robot = robot, Anim = anim };
            Runner.OnReply(rep);
            foreach (var c in NM.ConnectedClientsIds)
                if (c != NM.LocalClientId) ReplyTo(c, rep);
        }
    }
}
