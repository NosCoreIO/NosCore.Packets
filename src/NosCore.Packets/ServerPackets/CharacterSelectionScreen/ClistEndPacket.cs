//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.CharacterSelectionScreen
{
    [PacketHeader("clist_end", Scope.InGame | Scope.OnCharacterScreen)]
    public class ClistEndPacket : PacketBase
    {
        [PacketIndex(0, IsOptional = true)]
        public byte? Unknown { get; set; }
    }
}