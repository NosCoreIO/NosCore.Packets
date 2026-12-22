//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.Inventory
{
    public class FairyRollOptionSubPacket : PacketBase
    {
        [PacketIndex(0)]
        public byte Level { get; set; }

        [PacketIndex(1)]
        public byte Type { get; set; }

        public int Value { get; set; }

        [PacketIndex(2)]
        public int WireValue
        {
            get => FairyOptionValue.ToWire(Type, Value);
            set => Value = FairyOptionValue.FromWire(Type, value);
        }

        [PacketIndex(3, IsOptional = true)]
        public OptionTrend? Trend { get; set; }
    }
}
