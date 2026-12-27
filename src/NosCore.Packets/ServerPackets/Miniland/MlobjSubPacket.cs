//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;

namespace NosCore.Packets.ServerPackets.Miniland
{
    public class MlobjSubPacket : PacketBase
    {
        [PacketIndex(0)]
        public short MapX { get; set; }

        [PacketIndex(1)]
        public short MapY { get; set; }

        [PacketIndex(2)]
        public byte Width { get; set; }

        [PacketIndex(3)]
        public byte Height { get; set; }

        [PacketIndex(4)]
        public int DurabilityPoint { get; set; }

        // The same miniland-wide value mlinfo and mlpt carry; mlobj overwrites it on the client.
        [PacketIndex(5)]
        public byte Unknown { get; set; } = 100;

        [PacketIndex(6)]
        public bool IsSwitchedOn { get; set; }

        // 1 on a mall object that has been placed, 0 on a warehouse without that flag.
        [PacketIndex(7)]
        public bool IsInUse { get; set; }
    }
}