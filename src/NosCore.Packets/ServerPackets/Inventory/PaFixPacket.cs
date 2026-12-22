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
    // Opens the window that picks which of a fairy's options an effect lock keeps.
    [PacketHeader("pa_fix", Scope.InGame)]
    public class PaFixPacket : PacketBase
    {
        [PacketIndex(0)]
        public short Slot { get; set; }

        [PacketIndex(1)]
        public byte OptionCount { get; set; }

        [PacketIndex(2, IsOptional = true)]
        public List<EInfoFairyOptionSubPacket>? Options { get; set; }
    }
}
