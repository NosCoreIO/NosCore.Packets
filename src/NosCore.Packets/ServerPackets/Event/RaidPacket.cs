//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;
using System.Collections.Generic;

namespace NosCore.Packets.ServerPackets.Event
{
    // A raid team's state. Seen: raid 1 1 on joining the team and raid 1 0 on entering the raid, raid 2 with
    // the leader's id (-1 once out of the team), then raid 5 0 and raid 4 with no value once inside. The
    // members' HP and MP (raid 3) are RaidMemberStatsPacket. raid 0 lists the members' character ids, one more
    // each time a member joins ("raid 0 1000001 1000002 1000003").
    [PacketHeader("raid", Scope.InGame, AllowDuplicateHeader = true)]
    public class RaidPacket : PacketBase
    {
        [PacketIndex(0)]
        public byte Type { get; set; }

        [PacketListIndex(1, ListSeparator = " ")]
        public List<long?>? Values { get; set; }

        // The one value every type but raid 0 carries; a list reads -1 as an absent item, given back here as -1.
        public long? Value
        {
            get => Values is { Count: > 0 } ? Values[0] ?? -1 : null;
            set => Values = value is { } single ? new List<long?> { single } : null;
        }
    }
}
