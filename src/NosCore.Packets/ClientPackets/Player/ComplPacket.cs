//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;
using NosCore.Shared.Enumerations;

namespace NosCore.Packets.ClientPackets.Player
{
    [PacketHeader("compl", Scope.InGame)]
    public class ComplPacket : PacketBase
    {
        // The client always sends 1 here, ahead of the commended player's id.
        [PacketIndex(0)]
        public VisualType VisualType { get; set; } = VisualType.Player;

        [PacketIndex(1)]
        public long CharacterId { get; set; }
    }
}