//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ClientPackets.Event
{
    [PacketHeader("rl", Scope.InGame)]
    public class RlPacket : PacketBase
    {
        // Both fields are absent from the bare `rl` a raid team's call for members answers with.
        [PacketIndex(0, IsOptional = true)]
        public RlPacketType? Type { get; set; }

        [PacketIndex(1, IsOptional = true)]
        public string? CharacterName { get; set; }
    }
}