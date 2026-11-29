//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.Exchanges
{
    // Sent with exc_list when a trade window opens, as "gbex  0 4397795 6 168000" in the official EU trace
    // of 2026-11-29 (11 lines). The third field is the player's gold, the same value as the gold line just
    // before it. The others never changed and are not named.
    [PacketHeader("gbex", Scope.InGame | Scope.InTrade)]
    public class GbexPacket : PacketBase
    {
        [PacketIndex(0)]
        public string ExtraSpace { get; set; } = string.Empty;

        [PacketIndex(1)]
        public long Unknown1 { get; set; }

        [PacketIndex(2)]
        public long Gold { get; set; }

        [PacketIndex(3)]
        public long Unknown2 { get; set; }

        [PacketIndex(4)]
        public long Unknown3 { get; set; }
    }
}
