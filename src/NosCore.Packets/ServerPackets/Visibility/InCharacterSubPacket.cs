//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System.Collections.Generic;
using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;
using NosCore.Packets.ServerPackets.Inventory;
using NosCore.Shared.Enumerations;

namespace NosCore.Packets.ServerPackets.Visibility
{
    public class InCharacterSubPacket : PacketBase
    {
        [PacketIndex(0)]
        public AuthorityType Authority { get; set; }

        [PacketIndex(1)]
        public GenderType Gender { get; set; }

        [PacketIndex(2)]
        public HairStyleType HairStyle { get; set; }

        [PacketIndex(3)]
        public HairColorType HairColor { get; set; }

        [PacketIndex(4)]
        public CharacterClassType Class { get; set; }

        [PacketIndex(5, SpecialSeparator = ".")]
        public InEquipmentSubPacket? Equipment { get; set; }

        [PacketIndex(6)]
        public InAliveSubPacket? InAliveSubPacket { get; set; }

        private const byte SittingAnimation = 1;

        // The action animation the client plays on the character as it appears, the same one act and su
        // carry.
        [PacketIndex(7)]
        public byte Animation { get; set; }

        public bool IsSitting
        {
            get => Animation == SittingAnimation;
            set => Animation = value ? SittingAnimation : default;
        }

        [PacketIndex(8)]
        public long? GroupId { get; set; }

        [PacketIndex(9)]
        public byte Fairy { get; set; }

        [PacketIndex(10)]
        public byte FairyElement { get; set; }

        [PacketIndex(11)]
        public bool FairyBooster { get; set; }

        [PacketIndex(12)]
        public byte FairyMorph { get; set; }

        [PacketIndex(13)]
        public bool HideSummonCircle { get; set; }

        [PacketIndex(14)]
        public int Morph { get; set; }

        [PacketIndex(15)]
        public UpgradeRareSubPacket? WeaponUpgradeRareSubPacket { get; set; }

        [PacketIndex(16)]
        public UpgradeRareSubPacket? ArmorUpgradeRareSubPacket { get; set; }

        [PacketIndex(17, SpecialSeparator = ".")]
        public FamilySubPacket? FamilySubPacket { get; set; }

        [PacketIndex(18)]
        public string? FamilyName { get; set; }

        [PacketIndex(19)]
        public short ReputIco { get; set; }

        [PacketIndex(20)]
        public bool Invisible { get; set; }

        [PacketIndex(21)]
        public byte MorphUpgrade { get; set; }

        [PacketIndex(22)]
        public InFactionType Faction { get; set; }

        [PacketIndex(23)]
        public byte MorphUpgrade2 { get; set; }

        [PacketIndex(24)]
        public byte Level { get; set; }

        [PacketIndex(25)]
        public byte FamilyLevel { get; set; }

        // The family tag shows at most one icon: the third value 2, else the third 1, else the second 1,
        // else the first 1 picks it.
        [PacketListIndex(26, ListSeparator = "|")]
        public List<byte>? FamilyIcons { get; set; }

        [PacketIndex(27)]
        public bool ArenaWinner { get; set; }

        [PacketIndex(28)]
        public short Compliment { get; set; }

        [PacketIndex(29)]
        public byte Size { get; set; }

        [PacketIndex(30)]
        public byte HeroLevel { get; set; }

        [PacketIndex(31)]
        public short Title { get; set; }
    }
}