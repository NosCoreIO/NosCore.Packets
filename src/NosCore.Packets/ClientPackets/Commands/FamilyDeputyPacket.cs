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
    [PacketHeader("%Familydeputy", Scope.InGame | Scope.InTrade)]
    [PacketHeaderAlias("%Assistantdefamille", Flag = nameof(RegionType.FR))]
    [PacketHeaderAlias("%Familienvertreter", Flag = nameof(RegionType.DE))]
    [PacketHeaderAlias("%Vicecapo", Flag = nameof(RegionType.IT))]
    [PacketHeaderAlias("%Familydeputy", Flag = nameof(RegionType.ES))]
    [PacketHeaderAlias("%Reprezentant", Flag = nameof(RegionType.PL))]
    [PacketHeaderAlias("%Представитель", Flag = nameof(RegionType.RU))]
    [PacketHeaderAlias("%Ailetemsilcisi", Flag = nameof(RegionType.TR))]
    [PacketHeaderAlias("%Familydeputy", Flag = nameof(RegionType.CS))]
    [PacketHeaderAlias("%Family Deputy", Flag = nameof(RegionType.EN))]
    [PacketHeaderAlias("%Vicecapo della Famiglia", Flag = nameof(RegionType.IT))]
    [PacketHeaderAlias("%Representante Familia", Flag = nameof(RegionType.ES))]
    [PacketHeaderAlias("%Representante de familia", Flag = nameof(RegionType.ES))]
    [PacketHeaderAlias("%Reprezentant rodziny", Flag = nameof(RegionType.PL))]
    [PacketHeaderAlias("%Aile Temsilcisi", Flag = nameof(RegionType.TR))]
    [PacketHeaderAlias("%Zástupce rodiny", Flag = nameof(RegionType.CS))]
    public class FamilyDeputyPacket : PacketBase
    {
        [PacketIndex(0)]
        public required string CharacterName { get; set; }

        [PacketIndex(1, IsOptional = true)]
        public string? ReplacedCharacterName { get; set; }
    }
}