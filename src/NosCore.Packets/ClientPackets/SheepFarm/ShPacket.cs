//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;
using NosCore.Shared.Enumerations;

namespace NosCore.Packets.ClientPackets.SheepFarm
{
    // A catch in the Sheep Farm raid: at a sheep (a monster) or at another player.
    [PacketHeader("sh", Scope.InGame)]
    public class ShPacket : PacketBase
    {
        [PacketIndex(0)]
        public VisualType TargetVisualType { get; set; }

        [PacketIndex(1)]
        public long TargetId { get; set; }
    }
}
