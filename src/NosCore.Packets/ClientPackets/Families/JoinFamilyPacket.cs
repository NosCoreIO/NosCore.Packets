//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ClientPackets.Families
{
    [PacketHeader("gjoin", Scope.InGame | Scope.InTrade)]
    public class JoinFamilyPacket : PacketBase
    {
        [PacketIndex(0)]
        public FamilyInviteAnswerType Type { get; set; }

        [PacketIndex(1)]
        public long CharacterId { get; set; }
    }
}