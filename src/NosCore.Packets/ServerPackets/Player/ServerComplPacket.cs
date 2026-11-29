//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;
using NosCore.Shared.Enumerations;

namespace NosCore.Packets.ServerPackets.Player
{
    // A player's compliment count, as in "compl 1 1000001 9": the count goes up by one between two lines
    // for the same player.
    [PacketHeader("compl", Scope.InGame)]
    public class ServerComplPacket : PacketBase
    {
        [PacketIndex(0)]
        public VisualType VisualType { get; set; } = VisualType.Player;
        [PacketIndex(1)]
        public long VisualId { get; set; }
        [PacketIndex(2)]
        public short Compliment { get; set; }
    }
}
