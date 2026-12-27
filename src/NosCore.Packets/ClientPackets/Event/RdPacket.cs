//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ClientPackets.Event
{
    [PacketHeader("rd", Scope.InGame)]
    public class RdPacket : PacketBase
    {
        [PacketIndex(0)]
        public RdPacketType Type { get; set; }

        [PacketIndex(1, IsOptional = true)]
        [PacketAbsentWhen(nameof(Type), RdPacketType.ShowListedTeam)]
        public long? CharacterId { get; set; }

        [PacketIndex(2, IsOptional = true)]
        [PacketAbsentWhen(nameof(Type), RdPacketType.ShowListedTeam)]
        public short? Parameter { get; set; }

        // The leader of the team picked on the raid board.
        [PacketIndex(3, IsOptional = true)]
        [PacketPresentWhen(nameof(Type), RdPacketType.ShowListedTeam)]
        public string? LeaderName { get; set; }
    }
}