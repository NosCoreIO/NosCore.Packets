//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System.Collections.Generic;
using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.Event
{
    // The Celestial Spire Information window: the rbr fields of one floor, then the monsters met there.
    [PacketHeader("rbr2", Scope.InGame)]
    public class Rbr2Packet : PacketBase
    {
        // TsId is 800 plus the floor, or 897 to 899 for the lower, middle and top level of the story spire.
        [PacketIndex(0, SpecialSeparator = ".")]
        public RbrSubPacketBasicInfo? TsBasicInfo { get; set; }

        // The client lists the monsters of an open floor, and says that the one below comes first for another.
        [PacketIndex(1)]
        public bool IsOpen { get; set; }

        [PacketIndex(2)]
        public byte Unknown { get; set; }

        [PacketIndex(3, SpecialSeparator = ".")]
        public RbrSubPacketMinMaxLevel? MinMaxLevel { get; set; }

        [PacketIndex(4)]
        public short RequiredSeeds { get; set; }

        [PacketListIndex(5, Length = 5)]
        public List<RbrSubPacketItem?>? DrawRewards { get; set; }

        [PacketListIndex(6, Length = 2)]
        public List<RbrSubPacketItem?>? SpecialRewards { get; set; }

        // The client reads these and shows nothing for them.
        [PacketListIndex(7, Length = 3)]
        public List<RbrSubPacketItem?>? BonusRewards { get; set; }

        [PacketIndex(8, SpecialSeparator = ".")]
        public Rbr2SubPacketRecord? Record { get; set; }

        [PacketIndex(9)]
        public bool IsHidden { get; set; }

        [PacketIndex(10)]
        public bool LoserMode { get; set; }

        [PacketIndex(11, IsOptional = true)]
        public List<Rbr2SubPacketMonster>? Monsters { get; set; }
    }
}
