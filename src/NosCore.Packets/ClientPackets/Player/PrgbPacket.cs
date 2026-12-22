//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ClientPackets.Player
{
    // Keeps one of the two option sets a fairy enchantment shows.
    [PacketHeader("prgb", Scope.InGame)]
    public class PrgbPacket : PacketBase
    {
        [PacketIndex(0)]
        public PocketType Pocket { get; set; }

        [PacketIndex(1)]
        public short Slot { get; set; }

        [PacketIndex(2)]
        public EnchantmentChoice Choice { get; set; }
    }
}
