//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.Battle
{
    // A cast range change from a card: while active, the client adds RangeBonus to every skill's range
    // (never below 1) before checking the target's distance. Inactive resets it to 0.
    [PacketHeader("bf_d", Scope.InGame)]
    public class BfdPacket : PacketBase
    {
        [PacketIndex(0)]
        public short RangeBonus { get; set; }

        [PacketIndex(1)]
        public bool IsActive { get; set; }
    }
}
