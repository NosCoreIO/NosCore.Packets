//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ClientPackets.Parcel
{
    [PacketHeader("pst", Scope.InGame)]
    public class PstClientPacket : PacketBase
    {
        [PacketIndex(0)]
        public PostActionType ActionType { get; set; }

        [PacketIndex(1)]
        public MailBoxType Type { get; set; }

        [PacketIndex(2)]
        public long Id { get; set; }

        [PacketIndex(3)]
        public int? Unknow1 { get; set; }

        [PacketIndex(4)]
        public int Unknow2 { get; set; }

        [PacketIndex(5)]
        public string? ReceiverName { get; set; }

        [PacketIndex(6, IsOptional = true, EscapeSpaces = true, SpaceEscape = "\v")]
        public string? Title { get; set; }

        [PacketIndex(7, IsOptional = true, EscapeSpaces = true, SpaceEscape = "\v")]
        public string? Text { get; set; }
    }
}
