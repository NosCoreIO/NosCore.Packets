//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;
using NosCore.Shared.Enumerations;

namespace NosCore.Packets.ServerPackets.Player
{
    // Shaped like eff, with one more field (0 on every traced line): "eff_s 3 2895 256 0" on a monster,
    // "eff_s 1 1000001 7688 0" on a player.
    [PacketHeader("eff_s", Scope.InGame)]
    public class EffSPacket : PacketBase
    {
        [PacketIndex(0)]
        public VisualType EffectType { get; set; }
        [PacketIndex(1)]
        public long VisualEntityId { get; set; }
        [PacketIndex(2)]
        public int Id { get; set; }
        [PacketIndex(3)]
        public int Unknown { get; set; }
    }
}
