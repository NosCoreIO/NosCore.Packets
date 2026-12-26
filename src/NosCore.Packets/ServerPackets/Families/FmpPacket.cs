//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System.Collections.Generic;
using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.Families
{
    // The Rewards tab of the family's missions window. Each packet replaces the whole list.
    [PacketHeader("fmp", Scope.InGame)]
    public class FmpPacket : PacketBase
    {
        [PacketIndex(0, SpecialSeparator = "|")]
        public List<FmpSubPacket?>? Entries { get; set; }
    }
}
