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
        public ulong NetId;      // start: the exact scrap handed in; consumed: the item the player's game just took out of its slot
    }

    internal class Reply
    {
        public string Type;      // consume, notice
        public int Slot;
        public string Item, Text;
        public int Robot = -1;   // notice about a robot finishing: it celebrates
        public string Anim;
        public ulong NetId;      // grab: the returned scrap to pick up; consume/unslot: the exact item used up
        public float[] Pos;      // flare: where (x, y, z) and how long it burns
    }
}
