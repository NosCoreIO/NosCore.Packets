//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------
using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.Families
{
    public class FslogStcSubPacket : PacketBase
    {
        [PacketIndex(0)]
        public FamilyWarehouseLogType Type { get; set; }

        [PacketIndex(1)]
        public string? CharacterName { get; set; }

        [PacketIndex(2)]
        public short ItemVNum { get; set; }

        [PacketIndex(3)]
        public short Amount { get; set; }

        [PacketIndex(4)]
        public int HoursAgo { get; set; }
    }
}
