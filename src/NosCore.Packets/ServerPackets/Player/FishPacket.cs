//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System.Collections.Generic;
using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.Player
{
    // At login the fish log carries one row per fish ("<index>.<a>.<b>"), then the entry
    // "2 -1.<shown title>.<title in effect>".
    [PacketHeader("fish", Scope.InGame)]
    public class FishPacket : PacketBase
    {
        [PacketIndex(0)]
        public byte Type { get; set; }

        [PacketListIndex(1, SpecialSeparator = ".", IsOptional = true)]
        public List<FishLogRowSubPacket>? Rows { get; set; }

        // Written before the title entry; every login trace sends 2.
        [PacketIndex(2, IsOptional = true)]
        public byte? TitleEntryType { get; set; }

        [PacketIndex(3, SpecialSeparator = ".", IsOptional = true)]
        public FishTitleSubPacket? Title { get; set; }
    }
}
