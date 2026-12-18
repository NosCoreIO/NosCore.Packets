//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.Mates
{
    [PacketHeader("pski", Scope.InGame)]
    public class PSkiPacket : PacketBase
    {
        [PacketIndex(0)]
        public long FirstSkill { get; set; }

        // A partner that has learned only one skill sends that one alone.
        [PacketIndex(1, IsOptional = true)]
        public long? SecondSkill { get; set; }

        [PacketIndex(2, IsOptional = true)]
        public long? ThirdSkill { get; set; }
    }
}