//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;

namespace NosCore.Packets.ServerPackets.Event
{
    public class Rbr2SubPacketRecord : PacketBase
    {
        // The highest floor times 1000, plus the seconds left out of 600.
        [PacketIndex(0)]
        public int Score { get; set; }

        [PacketIndex(1, IsOptional = true)]
        public string? Nickname { get; set; }
    }
}
