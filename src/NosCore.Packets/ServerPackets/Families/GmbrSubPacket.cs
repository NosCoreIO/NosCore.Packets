//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;
using NosCore.Shared.Enumerations;

namespace NosCore.Packets.ServerPackets.Families
{
    public class GmbrSubPacket : PacketBase
    {
        [PacketIndex(0)]
        public long CharacterId { get; set; }

        // Year, month, day and hour as yyMMddHH.
        [PacketIndex(1)]
        public int JoinedAt { get; set; }

        [PacketIndex(2)]
        public string? Name { get; set; }

        [PacketIndex(3)]
        public byte Level { get; set; }

        [PacketIndex(4)]
        public CharacterClassType Class { get; set; }

        [PacketIndex(5)]
        public FamilyAuthority Authority { get; set; }

        [PacketIndex(6)]
        public FamilyMemberRank Rank { get; set; }

        [PacketIndex(7)]
        public bool IsConnected { get; set; }

        [PacketIndex(8)]
        public byte HeroLevel { get; set; }

        // Written after the name of an offline member; -1 writes nothing.
        [PacketIndex(9)]
        public int HoursOffline { get; set; }
    }
}
