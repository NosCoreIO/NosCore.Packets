//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NosCore.Packets.ClientPackets.Shops
{
    [PacketHeader("pdtse", Scope.InGame)]
    public class PdtsePacket : PacketBase, IValidatableObject
    {
        public const short CookingMarker = -200;

        [PacketIndex(0)]
        public PdtsePacketType Type { get; set; }

        [PacketIndex(1)]
        public short VNum { get; set; }

        // A cooking request ends at the marker. Its delay reply names the station where gear names a button.
        [PacketIndex(2)]
        public short? PocketOrMarker { get; set; }

        [PacketIndex(3, IsOptional = true)]
        [PacketAbsentWhen(nameof(PocketOrMarker), CookingMarker)]
        public short Slot { get; set; } = -1;

        [PacketIndex(4, IsOptional = true)]
        [PacketAbsentWhen(nameof(PocketOrMarker), CookingMarker)]
        public long OptionOrStationId { get; set; }

        // Asked only when the bag holds limited copies of the materials: the product is then limited too.
        [PacketIndex(5, IsOptional = true)]
        public bool? UseLimitedMaterials { get; set; }

        public bool StartsCooking => Type == PdtsePacketType.Produce && PocketOrMarker == CookingMarker;

        public PocketType? EquipmentPocket
        {
            get => PocketOrMarker is >= 0 and <= byte.MaxValue ? (PocketType)PocketOrMarker.Value : null;
            set => PocketOrMarker = (short?)value;
        }

        public short? EquipmentSlot
        {
            get => Slot == -1 ? null : Slot;
            set => Slot = value ?? -1;
        }

        public PdtseOption Option
        {
            get => OptionOrStationId is >= 0 and <= (long)PdtseOption.RandomOptions ? (PdtseOption)OptionOrStationId : PdtseOption.None;
            set => OptionOrStationId = (long)value;
        }

        public long? CookingStationId => Type == PdtsePacketType.Produce && PocketOrMarker == 0 && Slot == 0
            && OptionOrStationId > 0 && UseLimitedMaterials == false ? OptionOrStationId : null;

        public static PdtsePacket FinishCooking(short itemVNum, long stationId) => new()
        {
            Type = PdtsePacketType.Produce, VNum = itemVNum, PocketOrMarker = 0, Slot = 0,
            OptionOrStationId = stationId, UseLimitedMaterials = false
        };

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (StartsCooking)
            {
                if (Slot != -1 || OptionOrStationId != 0 || UseLimitedMaterials != null)
                {
                    yield return new ValidationResult("A cooking request ends at the list marker.");
                }

                yield break;
            }

            if (PocketOrMarker is < 0 or > byte.MaxValue)
            {
                yield return new ValidationResult("Invalid production pocket.");
            }

            if (CookingStationId == null && OptionOrStationId != (long)Option)
            {
                yield return new ValidationResult("Invalid production option.");
            }
        }
    }
}
