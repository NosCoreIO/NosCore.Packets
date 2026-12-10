//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;
using NosCore.Shared.Enumerations;

namespace NosCore.Packets.ServerPackets.Exchanges
{
    // Sent with exc_list when a trade window opens: the trade window shows the player's bank from it.
    [PacketHeader("gbex", Scope.InGame | Scope.InTrade)]
    public class GbexPacket : PacketBase
    {
        [PacketIndex(0)]
        public string ExtraSpace { get; set; } = string.Empty;

        // In thousands of gold.
        [PacketIndex(1)]
        public long BankGold { get; set; }

        [PacketIndex(2)]
        public long Gold { get; set; }

        [PacketIndex(3)]
        public BankRankType BankRank { get; set; }

        [PacketIndex(4)]
        public long WithdrawalFee { get; set; }
    }
}
