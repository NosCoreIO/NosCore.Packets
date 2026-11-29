//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.Groups
{
    // A gauge some specialists fill while they fight: "ftpt 7 12 101" after a hit, counting back down by 5 a
    // second out of combat; "ftpt -1" alone hides it when the specialist card is taken off.
    [PacketHeader("ftpt", Scope.InGame)]
    public class FtptPacket : PacketBase
    {
        [PacketIndex(0)]
        public int Type { get; set; }
        [PacketIndex(1, IsOptional = true)]
        public int? Value { get; set; }
        // 101 on every traced line.
        [PacketIndex(2, IsOptional = true)]
        public int? Unknown { get; set; }
    }
}
