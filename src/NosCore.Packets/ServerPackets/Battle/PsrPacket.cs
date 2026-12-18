//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.Battle
{
    // Alone, a state value (0, 1 or 2 in traces). With -10 first, the gauge of one of the partner's skills, right
    // after the pski that lists them: its place in that list, the gauge's maximum (fixed per skill) and its value.
    [PacketHeader("psr", Scope.InGame)]
    public class PsrPacket : PacketBase
    {
        [PacketIndex(0)]
        public short Type { get; set; }

        [PacketIndex(1, IsOptional = true)]
        public byte? SkillSlot { get; set; }

        [PacketIndex(2, IsOptional = true)]
        public short? Maximum { get; set; }

        [PacketIndex(3, IsOptional = true)]
        public short? Value { get; set; }
    }
}
