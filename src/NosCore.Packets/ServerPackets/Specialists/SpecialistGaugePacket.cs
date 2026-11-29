using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.Specialists
{
    // The token gauge under the portrait: the bar fills out of 100 and lights that many of its three
    // token icons. Hidden closes it and carries neither value.
    [PacketHeader("ftpt", Scope.InGame)]
    public class SpecialistGaugePacket : PacketBase
    {
        [PacketIndex(0)]
        public SpecialistGaugeType Type { get; set; }

        [PacketIndex(1, IsOptional = true)]
        public byte? Gauge { get; set; }

        [PacketIndex(2, IsOptional = true)]
        public byte? Tokens { get; set; }
    }
}
