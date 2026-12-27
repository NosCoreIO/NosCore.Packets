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
    // The character's skill list: the class's primary and secondary attack (under a
    // specialist, its first skill twice) followed by every skill it knows.
    [PacketHeader("ski", Scope.InGame)]
    public class SkiPacket : PacketBase
    {
        // Set after a specialist's level-up; without it the client turns the quickbar back to its first page.
        [PacketIndex(0)]
        public bool KeepsQuickbarPage { get; set; }

        [PacketIndex(1)]
        public short PrimarySkillVnum { get; set; }

        [PacketIndex(2)]
        public short SecondarySkillVnum { get; set; }

        [PacketIndex(3, SpecialSeparator = "|", IsOptional = true)]
        public List<SkiSubPacket?>? Skills { get; set; }
    }
}
