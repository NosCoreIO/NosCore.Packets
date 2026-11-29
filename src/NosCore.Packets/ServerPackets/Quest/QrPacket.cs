//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.Quest
{
    // The reward window. An unused slot is sent as 0 0 0. Only gold rewards print their amount; item rewards show
    // the item and its count, the others only their icon. A line can also stop after its first reward, with no
    // other slot and no quest id, as in "qr 8 914 1" for an item a quest hands out on its way.
    [PacketHeader("qr", Scope.InGame)]
    public class QrPacket : PacketBase
    {
        [PacketIndex(0)]
        public QuestRewardType Reward1Type { get; set; }

        [PacketIndex(1)]
        public int Reward1Data { get; set; }

        [PacketIndex(2)]
        public int Reward1Amount { get; set; }

        [PacketIndex(3, IsOptional = true)]
        public QuestRewardType? Reward2Type { get; set; } = (QuestRewardType)0;

        [PacketIndex(4, IsOptional = true)]
        public int? Reward2Data { get; set; } = 0;

        [PacketIndex(5, IsOptional = true)]
        public int? Reward2Amount { get; set; } = 0;

        [PacketIndex(6, IsOptional = true)]
        public QuestRewardType? Reward3Type { get; set; } = (QuestRewardType)0;

        [PacketIndex(7, IsOptional = true)]
        public int? Reward3Data { get; set; } = 0;

        [PacketIndex(8, IsOptional = true)]
        public int? Reward3Amount { get; set; } = 0;

        [PacketIndex(9, IsOptional = true)]
        public QuestRewardType? Reward4Type { get; set; } = (QuestRewardType)0;

        [PacketIndex(10, IsOptional = true)]
        public int? Reward4Data { get; set; } = 0;

        [PacketIndex(11, IsOptional = true)]
        public int? Reward4Amount { get; set; } = 0;

        [PacketIndex(12, IsOptional = true)]
        public short? QuestId { get; set; } = 0;
    }
}
