//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.Miniland
{
    // Sent to a visitor as they arrive in a Miniland: its visits in all and today, this one included.
    [PacketHeader("mlvisit", Scope.InGame)]
    public class MlvisitPacket : PacketBase
    {
        [PacketIndex(0)]
        public int TotalVisits { get; set; }

        [PacketIndex(1)]
        public int DailyVisits { get; set; }

        // 10 in every trace.
        [PacketIndex(2)]
        public byte Unknown { get; set; }
    }
}
