//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;
using NosCore.Packets.Interfaces;

namespace NosCore.Packets.ServerPackets.UI
{
    // The string-argument twin of qnamli: a question parked as a notification icon, whose text is a
    // client string with arguments (a raid team's call for members names the raid by its boss's vnum).
    [PacketHeader("qnamli2", Scope.InGame)]
    public class Qnamli2Packet : PacketBase
    {
        [PacketIndex(0)]
        public QnamlType Type { get; set; }

        [PacketIndex(1)]
        public IPacket? YesPacket { get; set; }

        [PacketIndex(2)]
        public Game18NConstString Question { get; set; }

        [PacketIndex(3)]
        public byte ArgumentType { get; set; }

        [PacketIndex(4)]
        public Game18NArguments Game18NArguments { get; set; } = new(2);
    }
}
