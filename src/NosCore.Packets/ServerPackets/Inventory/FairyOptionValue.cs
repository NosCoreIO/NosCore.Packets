//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Packets.ServerPackets.Inventory
{
    // The client writes a 0 behind the value of a flat HP or MP option, so the line holds a tenth of it.
    internal static class FairyOptionValue
    {
        private const byte Hp = 1;
        private const byte Mp = 2;
        private const int Tenth = 10;

        public static int ToWire(byte type, int value) => type is Hp or Mp ? value / Tenth : value;

        public static int FromWire(byte type, int value) => type is Hp or Mp ? value * Tenth : value;
    }
}
