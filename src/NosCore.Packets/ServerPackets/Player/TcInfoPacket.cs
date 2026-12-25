//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;
using NosCore.Shared.Enumerations;

namespace NosCore.Packets.ServerPackets.Player
{
    [PacketHeader("tc_info", Scope.InGame)]
    public class TcInfoPacket : PacketBase
    {
        [PacketIndex(0)]
        public long Level { get; set; }

        [PacketIndex(1)]
        public string? Name { get; set; }

        [PacketIndex(2)]
        public ElementType Element { get; set; }

        [PacketIndex(3)]
        public long ElementRate { get; set; }

        [PacketIndex(4)]
        public CharacterClassType Class { get; set; }

        [PacketIndex(5)]
        public GenderType Gender { get; set; }

        // Absent without a family.
        [PacketIndex(6)]
        public long? FamilyId { get; set; }

        // The member's rank in the family, as the number of the client's own text for it.
        [PacketIndex(7, SpecialSeparator = ".", IsOptional = true)]
        public Game18NConstString? FamilyRank { get; set; }

        [PacketIndex(8)]
        public string? FamilyName { get; set; }

        [PacketIndex(9)]
        public ExtendedReputationType ReputationIco { get; set; }

        [PacketIndex(10)]
        public DignityType DignityIco { get; set; }

        [PacketIndex(11)]
        public bool HaveWeapon { get; set; }

        [PacketIndex(12)]
        public long WeaponRare { get; set; }

        [PacketIndex(13)]
        public long WeaponUpgrade { get; set; }

        [PacketIndex(14)]
        public bool HaveSecondary { get; set; }

        [PacketIndex(15)]
        public long SecondaryRare { get; set; }

        [PacketIndex(16)]
        public long SecondaryUpgrade { get; set; }

        [PacketIndex(17)]
        public bool HaveArmor { get; set; }

        [PacketIndex(18)]
        public long ArmorRare { get; set; }

        [PacketIndex(19)]
        public long ArmorUpgrade { get; set; }

        [PacketIndex(20)]
        public long Act4Kill { get; set; }

        [PacketIndex(21)]
        public long Act4Dead { get; set; }

        [PacketIndex(22)]
        public long Reputation { get; set; }

        [PacketIndex(23)]
        public long CombatPointsLeft { get; set; }

        [PacketIndex(24)]
        public long MonthlyCombatPoints { get; set; }

        [PacketIndex(25)]
        public long Unknow3 { get; set; } = 0; // Always 0

        [PacketIndex(26)]
        public long Morph { get; set; }

        [PacketIndex(27)]
        public long TalentWin { get; set; }

        [PacketIndex(28)]
        public long TalentLose { get; set; }

        [PacketIndex(29)]
        public long TalentSurrender { get; set; }

        [PacketIndex(30)]
        public long MasterPoints { get; set; }

        [PacketIndex(31)]
        public long MasterEntries { get; set; }

        [PacketIndex(32)]
        public long Compliments { get; set; }

        [PacketIndex(33)]
        public long Act4Points { get; set; }

        [PacketIndex(34)]
        public bool IsPvpPrimary { get; set; }

        [PacketIndex(35)]
        public bool IsPvpSecondary { get; set; }

        [PacketIndex(36)]
        public bool IsPvpArmor { get; set; }

        [PacketIndex(37)]
        public long HeroLevel { get; set; }

        // Shown as "(+N)" after the element on the class line when above 0.
        [PacketIndex(38)]
        public long Unknow5 { get; set; }

        // The client shows its own "no introduction" line when the field is that message's number.
        [PacketIndex(39, EscapeSpaces = true, SpaceEscape = "\v")]
        public string? Biography
        {
            get => string.IsNullOrEmpty(field) ? ((int)Game18NConstString.NoIntroMessage).ToString() : field;
            set;
        }
    }
}