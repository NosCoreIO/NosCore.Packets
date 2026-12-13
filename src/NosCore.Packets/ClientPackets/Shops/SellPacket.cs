//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System.ComponentModel.DataAnnotations;
using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;
using NosCore.Shared.Enumerations;

namespace NosCore.Packets.ClientPackets.Shops
{
    [PacketHeader("sell", Scope.InGame)]
    public class SellPacket : PacketBase
    {
        [PacketIndex(0)]
        public VisualType VisualType { get; set; }

        [PacketIndex(1)]
        public long VisualId { get; set; }

        // The pocket of the item sold, or the vnum of the skill deleted at a teacher.
        [PacketIndex(2)]
        public short Data { get; set; }

        // A skill deletion sends neither slot nor amount.
        [PacketIndex(3, IsOptional = true)]
        [Range(0, byte.MaxValue)]
        public byte? Slot { get; set; }

        [PacketIndex(4, IsOptional = true)]
        [Range(1, short.MaxValue)]
        public short? Amount { get; set; }

        [PacketIndex(5, IsOptional = true)]
        public byte? Unknown { get; set; }
    }
}
