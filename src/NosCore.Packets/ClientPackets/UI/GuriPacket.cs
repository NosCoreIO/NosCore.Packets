//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ClientPackets.UI
{
    [PacketHeader("guri", Scope.InGame)]
    public class GuriPacket : PacketBase
    {
        [PacketIndex(0)]
        public GuriPacketType Type { get; set; }

        // A guri a dialog sends back, such as the event registration's guri 506, ends after its type.
        [PacketIndex(1, IsOptional = true)]
        public int? Argument { get; set; }

        [PacketIndex(2, IsOptional = true)]
        public long? VisualId { get; set; }

        [PacketIndex(3, IsOptional = true)]
        public long? Data { get; set; }

        // A speaker message that shows an item names the item's pocket and slot before its text.
        [PacketIndex(4, IsOptional = true)]
        [PacketPresentWhen(nameof(Type), GuriPacketType.TextInputReply)]
        [PacketPresentWhen(nameof(Argument), 3)]
        [PacketPresentWhen(nameof(Data), 999L)]
        public PocketType? LinkedItemPocket { get; set; }

        [PacketIndex(5, IsOptional = true)]
        [PacketPresentWhen(nameof(Type), GuriPacketType.TextInputReply)]
        [PacketPresentWhen(nameof(Argument), 3)]
        [PacketPresentWhen(nameof(Data), 999L)]
        public short? LinkedItemSlot { get; set; }

        [PacketIndex(6, IsOptional = true)]
        public string? Value { get; set; }
    }
}