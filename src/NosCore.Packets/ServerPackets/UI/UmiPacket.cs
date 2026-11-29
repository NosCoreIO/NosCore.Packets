//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;
using System.Collections.Generic;

namespace NosCore.Packets.ServerPackets.UI
{
    // One vnum.time pair per item, as in "umi 5061.157 5675.-1": the first one's time counts down from one
    // line to the next, the other's stays -1.
    [PacketHeader("umi", Scope.InGame)]
    public class UmiPacket : PacketBase
    {
        [PacketListIndex(0)]
        public List<UmiSubPacket?>? Items { get; set; }
    }
}
