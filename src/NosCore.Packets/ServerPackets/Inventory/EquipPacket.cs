//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System.Collections.Generic;
using System.Linq;
using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.Inventory
{
    [PacketHeader("equip", Scope.InGame)]
    public class EquipPacket : PacketBase
    {
        [PacketIndex(0)]
        public UpgradeRareSubPacket? WeaponUpgradeRareSubPacket { get; set; }

        [PacketIndex(1)]
        public UpgradeRareSubPacket? ArmorUpgradeRareSubPacket { get; set; }

        // The line holds only the worn slots, each naming its own type, so a reader places them by that type.
        [PacketListIndex(2, IsOptional = true, SpecialSeparator = ".")]
        public List<EquipmentSubPacket>? WornItems
        {
            get
            {
                var worn = Slots.Where(slot => slot != null).Select(slot => slot!).ToList();
                return worn.Count == 0 ? null : worn;
            }
            set
            {
                MainWeapon = Armor = Hat = Gloves = Boots = SecondaryWeapon = Necklace = Ring = Bracelet = Mask = Fairy =
                    Amulet = Sp = CostumeSuit = CostumeHat = WeaponSkin = WingSkin = null;
                foreach (var item in value ?? Enumerable.Empty<EquipmentSubPacket>())
                {
                    Place(item);
                }
            }
        }

        private IEnumerable<EquipmentSubPacket?> Slots => new[]
        {
            MainWeapon, Armor, Hat, Gloves, Boots, SecondaryWeapon, Necklace, Ring, Bracelet, Mask, Fairy, Amulet, Sp,
            CostumeSuit, CostumeHat, WeaponSkin, WingSkin,
        };

        private void Place(EquipmentSubPacket item)
        {
            switch (item.EquipmentType)
            {
                case EquipmentType.MainWeapon: MainWeapon = item; break;
                case EquipmentType.Armor: Armor = item; break;
                case EquipmentType.Hat: Hat = item; break;
                case EquipmentType.Gloves: Gloves = item; break;
                case EquipmentType.Boots: Boots = item; break;
                case EquipmentType.SecondaryWeapon: SecondaryWeapon = item; break;
                case EquipmentType.Necklace: Necklace = item; break;
                case EquipmentType.Ring: Ring = item; break;
                case EquipmentType.Bracelet: Bracelet = item; break;
                case EquipmentType.Mask: Mask = item; break;
                case EquipmentType.Fairy: Fairy = item; break;
                case EquipmentType.Amulet: Amulet = item; break;
                case EquipmentType.Sp: Sp = item; break;
                case EquipmentType.CostumeSuit: CostumeSuit = item; break;
                case EquipmentType.CostumeHat: CostumeHat = item; break;
                case EquipmentType.WeaponSkin: WeaponSkin = item; break;
                case EquipmentType.WingSkin: WingSkin = item; break;
            }
        }

        public EquipmentSubPacket? MainWeapon { get; set; }

        public EquipmentSubPacket? Armor { get; set; }

        public EquipmentSubPacket? Hat { get; set; }

        public EquipmentSubPacket? Gloves { get; set; }

        public EquipmentSubPacket? Boots { get; set; }

        public EquipmentSubPacket? SecondaryWeapon { get; set; }

        public EquipmentSubPacket? Necklace { get; set; }

        public EquipmentSubPacket? Ring { get; set; }

        public EquipmentSubPacket? Bracelet { get; set; }

        public EquipmentSubPacket? Mask { get; set; }

        public EquipmentSubPacket? Fairy { get; set; }

        public EquipmentSubPacket? Amulet { get; set; }

        public EquipmentSubPacket? Sp { get; set; }

        public EquipmentSubPacket? CostumeSuit { get; set; }

        public EquipmentSubPacket? CostumeHat { get; set; }

        public EquipmentSubPacket? WeaponSkin { get; set; }

        public EquipmentSubPacket? WingSkin { get; set; }
    }
}
