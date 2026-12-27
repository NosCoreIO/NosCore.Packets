//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NosCore.Packets.ClientPackets.Shops
{
    [PacketHeader("pdtse", Scope.InGame)]
    public class PdtsePacket : PacketBase, IValidatableObject
    {
        private const short CookingMarkerValue = -200;

        public static short CookingMarker => CookingMarkerValue;

        [PacketIndex(0)]
        public PdtsePacketType Type { get; set; }

        [PacketIndex(1)]
        public short VNum { get; set; }

        // A cooking request ends at the marker. Its delay reply names the station where gear names a button.
        [PacketIndex(2, EnumNames = typeof(PocketType))]
        public short? PocketOrMarker { get; set; }

        [PacketIndex(3, IsOptional = true)]
        [PacketAbsentWhen(nameof(PocketOrMarker), CookingMarkerValue)]
        public short Slot { get; set; } = -1;

        [PacketIndex(4, IsOptional = true, EnumNames = typeof(PdtseOption))]
        [PacketAbsentWhen(nameof(PocketOrMarker), CookingMarkerValue)]
        public long OptionOrStationId { get; set; }

        // A nullable Boolean would read a trailing -1 as absent and any other non-1 token as false.
        [PacketIndex(5, IsOptional = true)]
        public string? MaterialFlag { get; set => field = value?.TrimEnd(); }

        public bool? UseLimitedMaterials
        {
            get => MaterialFlag switch { "0" => false, "1" => true, _ => null };
            set => MaterialFlag = value switch { true => "1", false => "0", _ => null };
        }

        public bool StartsCooking => Type == PdtsePacketType.Produce && PocketOrMarker == CookingMarker;

        public PocketType? EquipmentPocket
        {
            get => PocketOrMarker is >= 0 and <= byte.MaxValue && Enum.IsDefined((PocketType)PocketOrMarker.Value)
                ? (PocketType)PocketOrMarker.Value : null;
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
                if (Slot != -1 || OptionOrStationId != 0 || MaterialFlag != null)
                {
                    yield return new ValidationResult("A cooking request ends at the list marker.");
                }

                yield break;
            }

            if (MaterialFlag is not (null or "" or "-1" or "0" or "1"))
            {
                yield return new ValidationResult("Invalid production material choice.");
            }

            if (PocketOrMarker != null && EquipmentPocket == null)
            {
                yield return new ValidationResult("Invalid production pocket.");
            }

            if (CookingStationId == null && OptionOrStationId != -1 && OptionOrStationId != (long)Option)
            {
                yield return new ValidationResult("Invalid production option.");
            }
        }
    }
}
