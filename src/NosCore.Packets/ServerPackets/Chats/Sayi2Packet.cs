//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;
using NosCore.Shared.Enumerations;

namespace NosCore.Packets.ServerPackets.Chats
{
    [PacketHeader("sayi2", Scope.InGame)]
    public class Sayi2Packet : PacketBase
    {
        [PacketIndex(0)]
        public VisualType VisualType { get; set; }

        // Absent on a line without a sender.
        [PacketIndex(1)]
        public long? VisualId { get; set; }

        // A line without a sender leaves an empty field after the id.
        [PacketIndex(2, IsOptional = true)]
        [PacketPresentWhen(nameof(HasNoSender), true)]
        public string? ExtraSpace => HasNoSender ? string.Empty : null;

        public bool HasNoSender => VisualId == null;

        [PacketIndex(3)]
        public SayColorType Type { get; set; }

        [PacketIndex(4)]
        public Game18NConstString Message { get; set; }

        [PacketIndex(5)]
        public short ArgumentType { get; set; }

        [PacketIndex(6)]
        [PacketFreeTextWhen(nameof(ArgumentType), (short)999)]
        public Game18NArguments Game18NArguments { get; set; } = new(1);
    }
}
