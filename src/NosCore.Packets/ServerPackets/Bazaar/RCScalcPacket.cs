//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System.ComponentModel.DataAnnotations;
using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;
using NosCore.Shared.Enumerations;

namespace NosCore.Packets.ServerPackets.Bazaar
{
    [PacketHeader("rc_scalc", Scope.InGame)]
    public class RCScalcPacket : PacketBase
    {
        [PacketIndex(0)]
        public VisualType Type { get; set; }
        [PacketIndex(1)]
        [Range(1, long.MaxValue)]
        public long Price { get; set; }
        [PacketIndex(2)]
        public short RemainingAmount { get; set; }
        [PacketIndex(3)]
        public short Amount { get; set; }
        [PacketIndex(4)]
        public short Taxes { get; set; }
        [PacketIndex(5)]
        public long Total { get; set; }
        // The item sold, as in "rc_scalc 1 80998 10 10 0 809980 1429" for a listing of item 1429.
        [PacketIndex(6, IsOptional = true)]
        public short? ItemVNum { get; set; }
    }
}