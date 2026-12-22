//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Packets.ServerPackets.Inventory
{
    // An option kept by an effect lock is sent with its level raised by 10.
    internal static class LockedOption
    {
        private const byte LockedOffset = 10;

        public static byte ToWire(byte level, bool isLocked) => (byte)(isLocked ? level + LockedOffset : level);

        public static bool IsLocked(byte wire) => wire > LockedOffset;

        public static byte Level(byte wire) => (byte)(IsLocked(wire) ? wire - LockedOffset : wire);
    }
}
