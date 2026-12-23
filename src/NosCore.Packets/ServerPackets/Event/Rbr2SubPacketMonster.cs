//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;

namespace NosCore.Packets.ServerPackets.Event
{
    public class Rbr2SubPacketMonster : PacketBase
    {
        [PacketIndex(0)]
        public short MonsterVNum { get; set; }

        // Shown as text after the monster's name.
        [PacketIndex(1)]
        public short Level { get; set; }
    }
}
