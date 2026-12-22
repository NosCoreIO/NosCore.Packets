//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ClientPackets.Player
{
    [PacketHeader("up_gr", Scope.InGame)]
    public class UpgradePacket : PacketBase
    {
        [PacketIndex(0)]
        public UpgradePacketType UpgradeType { get; set; }

        [PacketIndex(1)]
        public PocketType InventoryType { get; set; }

        // A tattoo's skill vnum in the tattoo upgrade window, hence wider than a pocket slot.
        [PacketIndex(2)]
        public short Slot { get; set; }

        [PacketIndex(3, IsOptional = true)]
        [PacketAbsentWhen(nameof(UpgradeType), UpgradePacketType.CarveRune, UpgradePacketType.CarveRunePremiumFortune, UpgradePacketType.CarveRuneFortune, UpgradePacketType.CarveRunePremium,
            UpgradePacketType.UpgradeFairy, UpgradePacketType.EnchantFairy, UpgradePacketType.UpgradeShell, UpgradePacketType.EngraveShell)]
        public PocketType? InventoryType2 { get; set; }

        [PacketIndex(4, IsOptional = true)]
        [PacketAbsentWhen(nameof(UpgradeType), UpgradePacketType.CarveRune, UpgradePacketType.CarveRunePremiumFortune, UpgradePacketType.CarveRuneFortune, UpgradePacketType.CarveRunePremium,
            UpgradePacketType.UpgradeFairy, UpgradePacketType.EnchantFairy, UpgradePacketType.UpgradeShell, UpgradePacketType.EngraveShell)]
        public byte? Slot2 { get; set; }

        [PacketIndex(5, IsOptional = true)]
        [PacketAbsentWhen(nameof(UpgradeType), UpgradePacketType.CarveRune, UpgradePacketType.CarveRunePremiumFortune, UpgradePacketType.CarveRuneFortune, UpgradePacketType.CarveRunePremium,
            UpgradePacketType.UpgradeFairy, UpgradePacketType.EnchantFairy, UpgradePacketType.UpgradeShell, UpgradePacketType.EngraveShell)]
        public PocketType? CellonInventoryType { get; set; }

        [PacketIndex(6, IsOptional = true)]
        [PacketAbsentWhen(nameof(UpgradeType), UpgradePacketType.CarveRune, UpgradePacketType.CarveRunePremiumFortune, UpgradePacketType.CarveRuneFortune, UpgradePacketType.CarveRunePremium,
            UpgradePacketType.UpgradeFairy, UpgradePacketType.EnchantFairy, UpgradePacketType.UpgradeShell, UpgradePacketType.EngraveShell)]
        public byte? CellonSlot { get; set; }

        // In a rune window InventoryType is the action and Slot the gear's pocket.
        [PacketIndex(7, IsOptional = true)]
        [PacketPresentWhen(nameof(UpgradeType), UpgradePacketType.CarveRune, UpgradePacketType.CarveRunePremiumFortune, UpgradePacketType.CarveRuneFortune, UpgradePacketType.CarveRunePremium)]
        public short? RuneGearSlot { get; set; }

        // 1 from a rune window, 0 from the fairy enchantment one.
        [PacketIndex(8, IsOptional = true)]
        [PacketPresentWhen(nameof(UpgradeType), UpgradePacketType.CarveRune, UpgradePacketType.CarveRunePremiumFortune, UpgradePacketType.CarveRuneFortune, UpgradePacketType.CarveRunePremium,
            UpgradePacketType.EnchantFairy)]
        public byte? Unknown { get; set; }

        // The first argument of the wopen that opened the window, sent back.
        [PacketIndex(9, IsOptional = true)]
        [PacketPresentWhen(nameof(UpgradeType), UpgradePacketType.CarveRune, UpgradePacketType.CarveRunePremiumFortune, UpgradePacketType.CarveRuneFortune, UpgradePacketType.CarveRunePremium,
            UpgradePacketType.UpgradeFairy, UpgradePacketType.EnchantFairy, UpgradePacketType.UpgradeShell, UpgradePacketType.EngraveShell)]
        public short? WindowArgument { get; set; }

        // The option the enchantment leaves alone, from 1; 0 for none.
        [PacketIndex(10, IsOptional = true)]
        [PacketPresentWhen(nameof(UpgradeType), UpgradePacketType.EnchantFairy)]
        public byte? KeptOption { get; set; }
    }
}