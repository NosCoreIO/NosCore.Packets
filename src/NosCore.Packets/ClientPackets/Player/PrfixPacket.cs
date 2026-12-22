//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ClientPackets.Player
{
    // Locks one option of a fairy.
    [PacketHeader("prfix", Scope.InGame)]
    public class PrfixPacket : PacketBase
    {
        [PacketIndex(0)]
        public short Slot { get; set; }

        // The option's place in the pa_fix list, from 0.
        [PacketIndex(1)]
        public byte OptionIndex { get; set; }
    }
}
