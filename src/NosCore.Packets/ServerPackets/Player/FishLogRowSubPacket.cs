//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;

namespace NosCore.Packets.ServerPackets.Player
{
    public class FishLogRowSubPacket : PacketBase
    {
        // The fish item's first DATA value.
        [PacketIndex(0)]
        public short Index { get; set; }

        // A and B are the two values the log keeps per fish; their meaning is not pinned down yet.
        [PacketIndex(1)]
        public int A { get; set; }

        [PacketIndex(2)]
        public int B { get; set; }
    }
}
