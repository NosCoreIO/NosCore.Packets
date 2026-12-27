//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;
using NosCore.Shared.Enumerations;

namespace NosCore.Packets.ClientPackets.Commands
{
    [PacketHeader("$Accompany", Scope.InGame | Scope.InTrade)]
    [PacketHeaderAlias("$Accompagner", Flag = nameof(RegionType.FR))]
    [PacketHeaderAlias("$Begleiten", Flag = nameof(RegionType.DE))]
    [PacketHeaderAlias("$Accompagna", Flag = nameof(RegionType.IT))]
    [PacketHeaderAlias("$Acompañar", Flag = nameof(RegionType.ES))]
    [PacketHeaderAlias("$Accompany", Flag = nameof(RegionType.PL))]
    [PacketHeaderAlias("$Сопровождать", Flag = nameof(RegionType.RU))]
    [PacketHeaderAlias("$Eşlik", Flag = nameof(RegionType.TR))]
    [PacketHeaderAlias("$Doprovázet", Flag = nameof(RegionType.CS))]
    [PacketHeaderAlias("$Eşlik et", Flag = nameof(RegionType.TR))]
    public class TimeSpaceInvitePacket : PacketBase
    {
        [PacketIndex(0)]
        public required string CharacterName { get; set; }
    }
}