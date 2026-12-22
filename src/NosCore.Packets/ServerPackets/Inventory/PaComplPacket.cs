//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.Inventory
{
    // Tells which option a fairy upgrade changed.
    [PacketHeader("pa_compl", Scope.InGame)]
    public class PaComplPacket : PacketBase
    {
        [PacketIndex(0)]
        public byte OptionLevel { get; set; }

        [PacketIndex(1)]
        public byte OptionType { get; set; }

        public int OptionValue { get; set; }

        [PacketIndex(2)]
        public int WireOptionValue
        {
            get => FairyOptionValue.ToWire(OptionType, OptionValue);
            set => OptionValue = FairyOptionValue.FromWire(OptionType, value);
        }

        [PacketIndex(3)]
        public Game18NConstString Message { get; set; }

        [PacketIndex(4)]
        public short ItemVNum { get; set; }

        [PacketIndex(5)]
        public byte Level { get; set; }

        [PacketIndex(6)]
        public bool Unknown { get; set; }
    }
}
