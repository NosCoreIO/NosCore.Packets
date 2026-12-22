//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ClientPackets.Event
{
    // The yes answer of the arena NPC's entry question; the server puts it in the question itself.
    [PacketHeader("arena", Scope.InGame)]
    public class ArenaPacket : PacketBase
    {
        // The same arena type the NPC line's n_run carries.
        [PacketIndex(0)]
        public short Type { get; set; }

        [PacketIndex(1)]
        public bool Confirmed { get; set; }
    }
}
