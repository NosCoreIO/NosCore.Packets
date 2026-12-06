//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.UI
{
    // The two camps' gauges in Act 6, as in "act6 2 0 68 0 0 0 100 1 3591 3600": each camp sends a
    // percentage, a mode and, once its gauge is full (mode 1), the seconds left out of the total. A bare
    // "act6" carries none of them.
    [PacketHeader("act6", Scope.InGame)]
    public class Act6Packet : PacketBase
    {
        [PacketIndex(0, IsOptional = true)]
        public byte? Type { get; set; }
        [PacketIndex(1, IsOptional = true)]
        public byte? Unknown { get; set; }
        [PacketIndex(2, IsOptional = true)]
        public byte? FirstCampPercentage { get; set; }
        [PacketIndex(3, IsOptional = true)]
        public byte? FirstCampMode { get; set; }
        [PacketIndex(4, IsOptional = true)]
        public int? FirstCampCurrentTime { get; set; }
        [PacketIndex(5, IsOptional = true)]
        public int? FirstCampTotalTime { get; set; }
        [PacketIndex(6, IsOptional = true)]
        public byte? SecondCampPercentage { get; set; }
        [PacketIndex(7, IsOptional = true)]
        public byte? SecondCampMode { get; set; }
        [PacketIndex(8, IsOptional = true)]
        public int? SecondCampCurrentTime { get; set; }
        [PacketIndex(9, IsOptional = true)]
        public int? SecondCampTotalTime { get; set; }
    }
}
