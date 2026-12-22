//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.Inventory
{
    // Tells which rune a carving added or raised.
    [PacketHeader("ru_suc", Scope.InGame)]
    public class RuSucPacket : PacketBase
    {
        // False for a rune the gear did not have yet.
        [PacketIndex(0)]
        public bool IsUpgrade { get; set; }

        [PacketIndex(1, ".")]
        public EInfoRuneSubPacket Rune { get; set; } = new();

        [PacketIndex(2)]
        public Game18NConstString Message { get; set; }

        [PacketIndex(3)]
        public short ItemVNum { get; set; }

        [PacketIndex(4)]
        public byte Level { get; set; }
    }
}
