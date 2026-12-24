//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System.ComponentModel.DataAnnotations;
using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ClientPackets.Inventory
{
    // Moves part of a stack from the main bag to the raid inventory.
    [PacketHeader("mviitor", Scope.InGame)]
    public class MviitorPacket : PacketBase
    {
        [Range(0, short.MaxValue)]
        [PacketIndex(0)]
        public short Slot { get; set; }

        [Range(1, short.MaxValue)]
        [PacketIndex(1)]
        public short Amount { get; set; }

        [Range(0, short.MaxValue)]
        [PacketIndex(2)]
        public short DestinationSlot { get; set; }
    }
}
