//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.Inventory
{
    // The two upgrade-rare fields of equip on their own, without the worn item list: the client updates
    // its own character's weapon and armour upgrade and rare from them.
    [PacketHeader("equp", Scope.InGame)]
    public class EqupPacket : PacketBase
    {
        [PacketIndex(0)]
        public UpgradeRareSubPacket? WeaponUpgradeRareSubPacket { get; set; }

        [PacketIndex(1)]
        public UpgradeRareSubPacket? ArmorUpgradeRareSubPacket { get; set; }
    }
}
