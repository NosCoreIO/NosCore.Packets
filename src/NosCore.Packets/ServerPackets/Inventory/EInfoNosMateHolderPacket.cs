//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.Inventory
{
    // Answer to eqinfo for a pet or partner bead. Everything after IsFull is only sent when it holds a NosMate; the
    // client draws "<NosMate> In Custody", the level, the experience as a percentage of XpMaximum, the attack and
    // defence levels and, for a pet, its star rating.
    [PacketHeader("e_info", Scope.InGame, AllowDuplicateHeader = true)]
    public class EInfoNosMateHolderPacket : PacketBase
    {
        [PacketIndex(0)]
        public EInfoPacketType Type { get; set; } = EInfoPacketType.NosMateHolder;

        public short ItemVNum { get; set; }

        public bool IsLimited { get; set; }

        [PacketIndex(1)]
        public short WireItemVNum
        {
            get => LimitedItem.ToWire(ItemVNum, IsLimited);
            set
            {
                ItemVNum = LimitedItem.VNum(value);
                IsLimited = LimitedItem.IsLimited(value);
            }
        }

        [PacketIndex(2)]
        public bool IsFull { get; set; }

        [PacketIndex(3, IsOptional = true)]
        public short? HoldingVNum { get; set; }

        [PacketIndex(4, IsOptional = true)]
        public byte? Level { get; set; }

        [PacketIndex(5, IsOptional = true)]
        public long? Xp { get; set; }

        [PacketIndex(6, IsOptional = true)]
        public long? XpMaximum { get; set; }

        [PacketIndex(7, IsOptional = true)]
        public byte? AttackLevel { get; set; }

        [PacketIndex(8, IsOptional = true)]
        public byte? DefenceLevel { get; set; }

        // Read for a pet bead only.
        [PacketIndex(9, IsOptional = true)]
        public byte? StarRating { get; set; }
    }
}
