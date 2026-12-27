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
    [PacketHeader("%Familydismiss", Scope.InGame | Scope.InTrade)]
    [PacketHeaderAlias("%Rejetdefamille", Flag = nameof(RegionType.FR))]
    [PacketHeaderAlias("%Familienentlassung", Flag = nameof(RegionType.DE))]
    [PacketHeaderAlias("%Caccia", Flag = nameof(RegionType.IT))]
    [PacketHeaderAlias("%Familydismiss", Flag = nameof(RegionType.ES))]
    [PacketHeaderAlias("%Familydismiss", Flag = nameof(RegionType.PL))]
    [PacketHeaderAlias("%Выгнать", Flag = nameof(RegionType.RU))]
    [PacketHeaderAlias("%Ailedenatılma", Flag = nameof(RegionType.TR))]
    [PacketHeaderAlias("%Familydismiss", Flag = nameof(RegionType.CS))]
    [PacketHeaderAlias("%Dismiss", Flag = nameof(RegionType.EN))]
    [PacketHeaderAlias("%Allontana dalla famiglia", Flag = nameof(RegionType.IT))]
    [PacketHeaderAlias("%Expulsión Familia", Flag = nameof(RegionType.ES))]
    [PacketHeaderAlias("%Aileden Çıkarma", Flag = nameof(RegionType.TR))]
    [PacketHeaderAlias("%Vyhození", Flag = nameof(RegionType.CS))]
    public class FamilyDismissPacket : PacketBase
    {
        [PacketIndex(0)]
        public required string CharacterName { get; set; }
    }
}