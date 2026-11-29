//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;
using System;

namespace NosCore.Packets.ServerPackets.UI
{
    [Obsolete("this packet is obsolete please use MsgiPacket")]
    [PacketHeader("msg", Scope.InGame)]
    public class MsgPacket : PacketBase
    {
        [PacketIndex(0)]
        public MessageType Type { get; set; }

        // Traces also hold a bare "msg 0", with no text at all.
        [PacketIndex(1, IsOptional = true)]
        public string? Message { get; set; }
    }
}