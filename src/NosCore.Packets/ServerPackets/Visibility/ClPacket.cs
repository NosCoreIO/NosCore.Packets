//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.Visibility
{
    [PacketHeader("cl", Scope.InGame)]
    public class ClPacket : PacketBase
    {
        [PacketIndex(0)]
        public long VisualId { get; set; }

        // 0 shown and 1 hidden; a hidden player who attacks gets 2 just before the hit.
        [PacketIndex(1)]
        public byte Camouflage { get; set; }

        [PacketIndex(2)]
        public bool Invisible { get; set; }
    }
}