using System;
using Newtonsoft.Json;
using Unity.Collections;
using Unity.Netcode;

namespace CompanyRnD
{
    internal class Request
    {
        public string Type;      // hello, start, cancel, rename, buy, usekit, move...
        public int Robot;
        public string GearId, Track, Item, Name, Player;
        public int Value, Slot;
        public string Palette;   // start (repair): the broken robot's colour
        public float[] Pos;      // move: x, y, z, yaw
    }

    internal class Reply
    {
        public string Type;      // consume, notice
        public int Slot;
        public string Item, Text;
        public int Robot = -1;   // notice about a robot finishing: it celebrates
        public string Anim;
        public ulong NetId;      // grab: the returned scrap to pick up
        public float[] Pos;      // flare: where (x, y, z) and how long it burns
    }

    /// <summary>Host-authoritative messaging with named messages (no network prefabs needed).</summary>
    internal static class Net
    {
        const string MState = "CompanyRnD.State", MReq = "CompanyRnD.Req", MReply = "CompanyRnD.Reply", MRules = "CompanyRnD.Rules";

        static NetworkManager NM => NetworkManager.Singleton;
        public static bool IsHost => NM != null && NM.IsServer;
        public static bool InSession => NM != null && NM.IsListening;

        public static void Init()
        {
            var cm = NM?.CustomMessagingManager;
            if (cm == null) return;
            foreach (var n in new[] { MState, MReq, MReply, MRules }) cm.UnregisterNamedMessageHandler(n);
            // the host owns the state: never overwrite it with a (possibly older) copy of its own broadcast
            cm.RegisterNamedMessageHandler(MState, (id, r) => { if (IsHost) return; r.ReadValueSafe(out string s); Store.FromJson(s); });
            cm.RegisterNamedMessageHandler(MRules, (id, r) => { if (IsHost) return; r.ReadValueSafe(out string s); Rules.FromJson(s); });
            cm.RegisterNamedMessageHandler(MReply, (id, r) => { r.ReadValueSafe(out string s); Runner.OnReply(JsonConvert.DeserializeObject<Reply>(s)); });
            cm.RegisterNamedMessageHandler(MReq, (id, r) =>
            {
                if (!IsHost) return;
                r.ReadValueSafe(out string s);
                Research.Handle(JsonConvert.DeserializeObject<Request>(s), id);
            });
            if (!IsHost) Send(new Request { Type = "hello" });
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
