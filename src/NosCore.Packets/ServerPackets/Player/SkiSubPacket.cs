//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;

namespace NosCore.Packets.ServerPackets.Player
{
    // One skill of the list. Only a tattoo carries a level: the client shows it in the tattoo
    // upgrade window and reads the window's odds and costs from it.
    public class SkiSubPacket : PacketBase
    {
        [PacketIndex(0)]
        public short SkillVnum { get; set; }

        [PacketIndex(1, IsOptional = true)]
        public byte? Level { get; set; }
    }
}
