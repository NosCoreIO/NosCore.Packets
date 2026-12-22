//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.SheepFarm
{
    // Hides the Sheep Farm raid's catch button until the next sh_o.
    [PacketHeader("sh_c", Scope.InGame)]
    public class ShClosePacket : PacketBase
    {
    }
}
