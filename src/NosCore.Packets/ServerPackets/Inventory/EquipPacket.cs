//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System;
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

        private readonly EquipmentSubPacket?[] _slots = new EquipmentSubPacket?[(int)EquipmentType.MiniPet + 1];

        // The line holds only the worn slots, each naming its own type, so a reader places them by that type.
        [PacketIndex(2, IsOptional = true)]
        public List<EquipmentSubPacket>? WornItems
        {
            get
            {
                var worn = _slots.OfType<EquipmentSubPacket>().ToList();
                return worn.Count == 0 ? null : worn;
            }
            set
            {
                Array.Clear(_slots);
                foreach (var item in (value ?? []).Where(item => (int)item.EquipmentType < _slots.Length))
                {
                    _slots[(int)item.EquipmentType] = item;
                }
            }
        }

        public EquipmentSubPacket? MainWeapon
        {
            get => _slots[(int)EquipmentType.MainWeapon];
            set => _slots[(int)EquipmentType.MainWeapon] = value;
        }

        public EquipmentSubPacket? Armor
        {
            get => _slots[(int)EquipmentType.Armor];
            set => _slots[(int)EquipmentType.Armor] = value;
        }

        public EquipmentSubPacket? Hat
        {
            get => _slots[(int)EquipmentType.Hat];
            set => _slots[(int)EquipmentType.Hat] = value;
        }

        public EquipmentSubPacket? Gloves
        {
            get => _slots[(int)EquipmentType.Gloves];
            set => _slots[(int)EquipmentType.Gloves] = value;
        }

        public EquipmentSubPacket? Boots
        {
            get => _slots[(int)EquipmentType.Boots];
            set => _slots[(int)EquipmentType.Boots] = value;
        }

        public EquipmentSubPacket? SecondaryWeapon
        {
            get => _slots[(int)EquipmentType.SecondaryWeapon];
            set => _slots[(int)EquipmentType.SecondaryWeapon] = value;
        }

        public EquipmentSubPacket? Necklace
        {
            get => _slots[(int)EquipmentType.Necklace];
            set => _slots[(int)EquipmentType.Necklace] = value;
        }

        public EquipmentSubPacket? Ring
        {
            get => _slots[(int)EquipmentType.Ring];
            set => _slots[(int)EquipmentType.Ring] = value;
        }

        public EquipmentSubPacket? Bracelet
        {
            get => _slots[(int)EquipmentType.Bracelet];
            set => _slots[(int)EquipmentType.Bracelet] = value;
        }

        public EquipmentSubPacket? Mask
        {
            get => _slots[(int)EquipmentType.Mask];
            set => _slots[(int)EquipmentType.Mask] = value;
        }

        public EquipmentSubPacket? Fairy
        {
            get => _slots[(int)EquipmentType.Fairy];
            set => _slots[(int)EquipmentType.Fairy] = value;
        }

        public EquipmentSubPacket? Amulet
        {
            get => _slots[(int)EquipmentType.Amulet];
            set => _slots[(int)EquipmentType.Amulet] = value;
        }

        public EquipmentSubPacket? Sp
        {
            get => _slots[(int)EquipmentType.Sp];
            set => _slots[(int)EquipmentType.Sp] = value;
        }

        public EquipmentSubPacket? CostumeSuit
        {
            get => _slots[(int)EquipmentType.CostumeSuit];
            set => _slots[(int)EquipmentType.CostumeSuit] = value;
        }

        public EquipmentSubPacket? CostumeHat
        {
            get => _slots[(int)EquipmentType.CostumeHat];
            set => _slots[(int)EquipmentType.CostumeHat] = value;
        }

        public EquipmentSubPacket? WeaponSkin
        {
            get => _slots[(int)EquipmentType.WeaponSkin];
            set => _slots[(int)EquipmentType.WeaponSkin] = value;
        }

        public EquipmentSubPacket? WingSkin
        {
            get => _slots[(int)EquipmentType.WingSkin];
            set => _slots[(int)EquipmentType.WingSkin] = value;
        }

        public EquipmentSubPacket? MiniPet
        {
            get => _slots[(int)EquipmentType.MiniPet];
            set => _slots[(int)EquipmentType.MiniPet] = value;
        }
    }
}
