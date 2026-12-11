//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ClientPackets.Chat
{
    // The client's own speech bubble is gone: its time ran out or the player removed it.
    [PacketHeader("csp_e", Scope.InGame)]
    public class ClientBubbleEndPacket : PacketBase
    {
    }
}
