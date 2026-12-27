//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ClientPackets.Shops
{
    [PacketHeader("pdtse", Scope.InGame)]
    public class PdtsePacket : PacketBase
    {
        [PacketIndex(0)]
        public PdtsePacketType Type { get; set; }

        [PacketIndex(1)]
        public short VNum { get; set; }

        // The piece of equipment put in the window, -1 -1 when the recipe takes none.
        [PacketIndex(2)]
        public PocketType? EquipmentPocket { get; set; }

        [PacketIndex(3)]
        public short? EquipmentSlot { get; set; }

        [PacketIndex(4)]
        public PdtseOption Option { get; set; }

        // Asked only when the bag holds limited copies of the materials: the product is then limited too.
        [PacketIndex(5, IsOptional = true)]
        public bool? UseLimitedMaterials { get; set; }
    }
}