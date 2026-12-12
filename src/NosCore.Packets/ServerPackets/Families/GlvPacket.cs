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
    // Updates the level and champion level of the listed members in an open family member list.
    [PacketHeader("glv", Scope.InGame)]
    public class GlvPacket : PacketBase
    {
        [PacketIndex(0, SpecialSeparator = "|")]
        public List<GlvSubPacket?>? Members { get; set; }
    }
}
