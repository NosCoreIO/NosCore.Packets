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
    // Asks before an item changes one of a shell's options.
    [PacketHeader("sc_compl2", Scope.InGame)]
    public class ScCompl2Packet : PacketBase
    {
        [PacketIndex(0)]
        public byte OptionLevel { get; set; }

        [PacketIndex(1)]
        public byte OptionType { get; set; }

        [PacketIndex(2)]
        public int OptionValue { get; set; }

        [PacketIndex(3)]
        public short UpgradeCount { get; set; }

        [PacketIndex(4)]
        public bool IsArmor { get; set; }

        [PacketIndex(5)]
        public IPacket? YesPacket { get; set; }

        [PacketIndex(6)]
        public Game18NConstString Message { get; set; }
    }
}
