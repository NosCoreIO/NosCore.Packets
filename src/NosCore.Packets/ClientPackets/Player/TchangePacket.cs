//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ClientPackets.Player
{
    // Sent when a tattoo switch item is confirmed on a worn tattoo.
    [PacketHeader("tchange", Scope.InGame)]
    public class TchangePacket : PacketBase
    {
        [PacketIndex(0)]
        public TattooChangeType Type { get; set; }

        [PacketIndex(1)]
        public short TattooVNum { get; set; }

        [PacketIndex(2, IsOptional = true)]
        public short? Choice { get; set; }
    }
}
