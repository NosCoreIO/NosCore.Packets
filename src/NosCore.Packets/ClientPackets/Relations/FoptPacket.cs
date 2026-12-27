//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ClientPackets.Relations
{
    // The Reject Friend box under the friend list, which the client shows unticked at every login.
    [PacketHeader("fopt", Scope.InGame | Scope.InTrade | Scope.WhileDead)]
    public class FoptPacket : PacketBase
    {
        // Always 0.
        [PacketIndex(0)]
        public byte Option { get; set; }

        [PacketIndex(1)]
        public bool RejectFriendRequests { get; set; }
    }
}
