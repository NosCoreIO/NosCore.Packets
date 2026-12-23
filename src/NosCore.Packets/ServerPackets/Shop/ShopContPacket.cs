//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.Shop
{
    // Sent in place of shop_end after a failed "Max. Upgrade" attempt: the client sends the same up_gr again.
    [PacketHeader("shop_cont", Scope.InGame)]
    public class ShopContPacket : PacketBase
    {
        [PacketIndex(0)]
        public ShopContType Type { get; set; }
    }
}
