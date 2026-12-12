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
    // Updates the online mark of the listed members in an open family member list.
    [PacketHeader("gcon", Scope.InGame)]
    public class GconPacket : PacketBase
    {
        [PacketIndex(0, SpecialSeparator = "|")]
        public List<GconSubPacket?>? Members { get; set; }
    }
}
