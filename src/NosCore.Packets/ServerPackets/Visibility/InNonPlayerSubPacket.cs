//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.Visibility
{
    public class InNonPlayerSubPacket : PacketBase
    {
        [PacketIndex(1)]
        public InAliveSubPacket? InAliveSubPacket { get; set; }

        [PacketIndex(2)]
        public short Dialog { get; set; }

        [PacketIndex(3)]
        public InFactionType Faction { get; set; }

        [PacketIndex(4)]
        
        public short GroupEffect { get; set; }

        [PacketIndex(5)]
        public long? Owner { get; set; }

        [PacketIndex(6)]
        public SpawnEffectType SpawnEffect { get; set; }

        [PacketIndex(7)]
        public bool IsSitting { get; set; }

        [PacketIndex(8)]
        public short? Morph { get; set; }

        [PacketIndex(9)]
        public string? Name { get; set; }

        [PacketIndex(10)]
        public MateVisualType MateType { get; set; }

        // Null for a pet.
        [PacketIndex(11)]
        public short? PartnerSlot { get; set; }

        // Set while a partner shows another look, a specialist card's or a skin's.
        [PacketIndex(12)]
        public bool HasMorph { get; set; }

        [PacketIndex(13)]
        public short Skill1 { get; set; }

        [PacketIndex(14)]
        public short Skill2 { get; set; }

        [PacketIndex(15)]
        public short Skill3 { get; set; }

        [PacketIndex(16)]
        public short SkillRank1 { get; set; }

        [PacketIndex(17)]
        public short SkillRank2 { get; set; }

        [PacketIndex(18)]
        public short SkillRank3 { get; set; }

        [PacketIndex(19)]
        public bool IsInvisible { get; set; }

        // A transformed partner's card name, among others.
        [PacketIndex(20)]
        public Game18NConstString Title { get; set; }

        // The title's one argument, such as the owner's name in "%s's [Miniland]"; 0 when it takes none.
        [PacketListIndex(21, Length = 1, ListSeparator = " ")]
        public Game18NArguments TitleArguments { get; set; } = new(1);

        [PacketIndex(22)]
        public byte Unknow6 { get; set; }

        // Sent for every non-player: 1, 2 or 3 for a pet (as in its sc_p), 0 for partners, npcs and monsters.
        [PacketIndex(23)]
        public byte Unknow7 { get; set; }

        // Marks a monster the raid's objective counter counts.
        [PacketIndex(24)]
        public bool IsRaidTarget { get; set; }
    }
}