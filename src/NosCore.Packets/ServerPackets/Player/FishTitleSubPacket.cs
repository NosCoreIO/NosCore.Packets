//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;

namespace NosCore.Packets.ServerPackets.Player
{
    public class FishTitleSubPacket : PacketBase
    {
        // Always -1 in the traces.
        [PacketIndex(0)]
        public short Unknown { get; set; } = -1;

        // The same two title vnums titinfo carries.
        [PacketIndex(1)]
        public short ShownTitleVNum { get; set; }

        [PacketIndex(2)]
        public short EffectiveTitleVNum { get; set; }
    }
}
