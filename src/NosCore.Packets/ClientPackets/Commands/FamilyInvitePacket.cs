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
    [PacketHeader("%Familyinvite", Scope.InGame | Scope.InTrade)]
    [PacketHeaderAlias("%Invitationdefamille", Flag = nameof(RegionType.FR))]
    [PacketHeaderAlias("%Familieneinladung", Flag = nameof(RegionType.DE))]
    [PacketHeaderAlias("%Invita", Flag = nameof(RegionType.IT))]
    [PacketHeaderAlias("%Familyinvite", Flag = nameof(RegionType.ES))]
    [PacketHeaderAlias("%Familyinvite", Flag = nameof(RegionType.PL))]
    [PacketHeaderAlias("%Пригласить-семья", Flag = nameof(RegionType.RU))]
    [PacketHeaderAlias("%Ailedaveti", Flag = nameof(RegionType.TR))]
    [PacketHeaderAlias("%Familyinvite", Flag = nameof(RegionType.CS))]
    [PacketHeaderAlias("%Family Invite", Flag = nameof(RegionType.EN))]
    [PacketHeaderAlias("%Invita in famiglia", Flag = nameof(RegionType.IT))]
    [PacketHeaderAlias("%Invito nella Famiglia", Flag = nameof(RegionType.IT))]
    [PacketHeaderAlias("%Invitación Familia", Flag = nameof(RegionType.ES))]
    [PacketHeaderAlias("%Aile Daveti", Flag = nameof(RegionType.TR))]
    [PacketHeaderAlias("%Rodina pozvání", Flag = nameof(RegionType.CS))]
    [PacketHeaderAlias("%Pozvání do rodiny", Flag = nameof(RegionType.CS))]
    public class FamilyInvitePacket : PacketBase
    {
        [PacketIndex(0)]
        public required string CharacterName { get; set; }
    }
}