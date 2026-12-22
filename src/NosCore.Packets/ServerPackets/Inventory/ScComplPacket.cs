//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.Inventory
{
    // Tells which option a shell upgrade changed.
    [PacketHeader("sc_compl", Scope.InGame)]
    public class ScComplPacket : PacketBase
    {
        [PacketIndex(0)]
        public byte OptionLevel { get; set; }

        [PacketIndex(1)]
        public byte OptionType { get; set; }

        [PacketIndex(2)]
        public int OptionValue { get; set; }

        [PacketIndex(3)]
        public short UpgradeBonus { get; set; }

        [PacketIndex(4)]
        public bool IsArmor { get; set; }

        [PacketIndex(5)]
        public Game18NConstString Message { get; set; }

        [PacketIndex(6)]
        public short ItemVNum { get; set; }

        [PacketIndex(7)]
        public byte Level { get; set; }
    }
}
