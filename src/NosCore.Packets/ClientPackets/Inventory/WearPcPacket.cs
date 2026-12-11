//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ClientPackets.Inventory
{
    // A partner specialist card dropped on a partner; the other equipment goes through wear.
    [PacketHeader("wear_pc", Scope.InGame)]
    public class WearPcPacket : PacketBase
    {
        [PacketIndex(0)]
        public byte InventorySlot { get; set; }

        // The partner's slot plus one.
        [PacketIndex(1)]
        public byte PartnerSlot { get; set; }
    }
}
