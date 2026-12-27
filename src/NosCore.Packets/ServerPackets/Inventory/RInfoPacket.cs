//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.Inventory
{
    // Answers req_info 12, the item put in the perfume window. The client works out the price itself.
    [PacketHeader("r_info", Scope.InGame)]
    public class RInfoPacket : PacketBase
    {
        // The client does not read this field.
        [PacketIndex(0)]
        public byte Unknown { get; set; }

        [PacketIndex(1)]
        public PerfumeAnswer Answer { get; set; }

        // Replaces the item's own level in the price.
        [PacketIndex(2, IsOptional = true)]
        public byte? ItemLevel { get; set; }
    }
}
