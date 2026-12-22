//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System.Collections.Generic;
using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.Inventory
{
    // Fills the fairy upgrade and enchantment windows.
    [PacketHeader("pa_suc", Scope.InGame)]
    public class PaSucPacket : PacketBase
    {
        [PacketIndex(0)]
        public OptionWindowState State { get; set; }

        [PacketIndex(1, IsOptional = true)]
        public byte? OptionCount { get; set; }

        [PacketIndex(2, IsOptional = true)]
        public List<FairyRollOptionSubPacket>? Options { get; set; }
    }
}
