//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.Quest
{
    // Sent with no field just before the reward window (qr) of a quest the player has finished.
    [PacketHeader("qt", Scope.InGame)]
    public class ServerQtPacket : PacketBase
    {
    }
}
