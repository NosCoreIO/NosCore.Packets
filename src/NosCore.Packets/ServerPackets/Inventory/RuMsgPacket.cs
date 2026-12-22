//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;
using NosCore.Packets.Interfaces;

namespace NosCore.Packets.ServerPackets.Inventory
{
    // Asks before an item removes a rune.
    [PacketHeader("ru_msg", Scope.InGame)]
    public class RuMsgPacket : PacketBase
    {
        [PacketIndex(0, ".")]
        public EInfoRuneSubPacket Rune { get; set; } = new();

        [PacketIndex(1)]
        public IPacket? YesPacket { get; set; }

        [PacketIndex(2)]
        public Game18NConstString Message { get; set; }
    }
}
