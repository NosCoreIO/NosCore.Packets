//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.CharacterSelectionScreen
{
    [PacketHeader("clist_start", Scope.InGame)]
    public class ClistStartPacket : PacketBase
    {
        // 0, 1 or 2; the client keeps the value and, on 2, raises a second flag of its own.
        [PacketIndex(0)]
        public byte Unknown { get; set; }
    }
}