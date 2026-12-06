//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------
using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ClientPackets.Event
{
    // Sent when the player accepts re-inviting the last raid team.
    [PacketHeader("reinvite", Scope.InGame)]
    public class ReinvitePacket : PacketBase
    {
        [PacketIndex(0)]
        public byte Type { get; set; }
    }
}
