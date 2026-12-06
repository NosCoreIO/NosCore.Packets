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
    // One vnum.time pair per timed or permanent bonus item in use: the time is the hours left, -1 for a
    // permanent one.
    [PacketHeader("umi", Scope.InGame)]
    public class UmiPacket : PacketBase
    {
        [PacketListIndex(0)]
        public List<UmiSubPacket?>? Items { get; set; }
    }
}
