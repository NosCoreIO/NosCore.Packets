//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;

namespace NosCore.Packets.ServerPackets.Inventory
{
    // One effect of an item's runes, written as a card effect ("105.4.4.7680.1"): like in the client's data,
    // both values are four times what they mean.
    public class EInfoRuneSubPacket : PacketBase
    {
        private const int Quarters = 4;

        [PacketIndex(0)]
        public byte Type { get; set; }

        [PacketIndex(1)]
        public byte SubType { get; set; }

        public int FirstData { get; set; }

        [PacketIndex(2)]
        public int WireFirstData
        {
            get => FirstData * Quarters;
            set => FirstData = value / Quarters;
        }

        public int SecondData { get; set; }

        [PacketIndex(3)]
        public int WireSecondData
        {
            get => SecondData * Quarters;
            set => SecondData = value / Quarters;
        }

        // From 1 to 6.
        public byte Level { get; set; }

        // The rune carved last, the one a removal takes away.
        public bool IsNewest { get; set; }

        [PacketIndex(4)]
        public short WireLevel
        {
            get => IsNewest ? (short)-Level : Level;
            set
            {
                Level = (byte)(value < 0 ? -value : value);
                IsNewest = value < 0;
            }
        }
    }
}
