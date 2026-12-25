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

        // What the rune windows were asked to do; no other window sends it.
        [PacketIndex(1, IsOptional = true)]
        [PacketPresentWhen(nameof(UpgradeType), UpgradePacketType.CarveRune, UpgradePacketType.CarveRunePremiumFortune, UpgradePacketType.CarveRuneFortune, UpgradePacketType.CarveRunePremium)]
        public RuneAction? RuneAction { get; set; }

        // The window numbers its two boxes: 0 before the jewel, 1 before the cellon.
        [PacketIndex(2, IsOptional = true)]
        [PacketPresentWhen(nameof(UpgradeType), UpgradePacketType.CellonItem)]
        public byte? JewelBox { get; set; }

        [PacketIndex(3)]
        public PocketType InventoryType { get; set; }

        // A tattoo's skill vnum in the tattoo upgrade window, hence wider than a pocket slot.
        [PacketIndex(4)]
        public short Slot { get; set; }

        [PacketIndex(5, IsOptional = true)]
        [PacketAbsentWhen(nameof(UpgradeType), UpgradePacketType.CarveRune, UpgradePacketType.CarveRunePremiumFortune, UpgradePacketType.CarveRuneFortune, UpgradePacketType.CarveRunePremium,
            UpgradePacketType.UpgradeFairy, UpgradePacketType.EnchantFairy, UpgradePacketType.UpgradeShell, UpgradePacketType.EngraveShell, UpgradePacketType.CellonItem,
            UpgradePacketType.UpgradeItem, UpgradePacketType.UpgradeItemProtected, UpgradePacketType.UpgradeItemGoldScroll, UpgradePacketType.RarifyItem, UpgradePacketType.RarifyItemProtected,
            UpgradePacketType.UpgradeSpNoProtection, UpgradePacketType.UpgradeSpProtected, UpgradePacketType.UpgradeSpProtected2, UpgradePacketType.UpgradeSpChiken, UpgradePacketType.UpgradeSpPyjama, UpgradePacketType.UpgradeSpJajamaru, UpgradePacketType.UpgradeSpPirate,
            UpgradePacketType.PerfectSp, UpgradePacketType.PerfectSpDivine)]
        public PocketType? InventoryType2 { get; set; }

        [PacketIndex(6, IsOptional = true)]
        [PacketAbsentWhen(nameof(UpgradeType), UpgradePacketType.CarveRune, UpgradePacketType.CarveRunePremiumFortune, UpgradePacketType.CarveRuneFortune, UpgradePacketType.CarveRunePremium,
            UpgradePacketType.UpgradeFairy, UpgradePacketType.EnchantFairy, UpgradePacketType.UpgradeShell, UpgradePacketType.EngraveShell, UpgradePacketType.CellonItem,
            UpgradePacketType.UpgradeItem, UpgradePacketType.UpgradeItemProtected, UpgradePacketType.UpgradeItemGoldScroll, UpgradePacketType.RarifyItem, UpgradePacketType.RarifyItemProtected,
            UpgradePacketType.UpgradeSpNoProtection, UpgradePacketType.UpgradeSpProtected, UpgradePacketType.UpgradeSpProtected2, UpgradePacketType.UpgradeSpChiken, UpgradePacketType.UpgradeSpPyjama, UpgradePacketType.UpgradeSpJajamaru, UpgradePacketType.UpgradeSpPirate,
            UpgradePacketType.PerfectSp, UpgradePacketType.PerfectSpDivine)]
        public byte? Slot2 { get; set; }

        [PacketIndex(7, IsOptional = true)]
        [PacketPresentWhen(nameof(UpgradeType), UpgradePacketType.CellonItem)]
        public byte? CellonBox { get; set; }

        [PacketIndex(8, IsOptional = true)]
        [PacketPresentWhen(nameof(UpgradeType), UpgradePacketType.CellonItem)]
        public PocketType? CellonInventoryType { get; set; }

        [PacketIndex(9, IsOptional = true)]
        [PacketPresentWhen(nameof(UpgradeType), UpgradePacketType.CellonItem)]
        public byte? CellonSlot { get; set; }

        // How many cellons the stack holds, not how many are used.
        [PacketIndex(10, IsOptional = true)]
        [PacketPresentWhen(nameof(UpgradeType), UpgradePacketType.CellonItem)]
        public short? CellonAmount { get; set; }

        // 1 from a rune window, 0 from the fairy enchantment one.
        [PacketIndex(11, IsOptional = true)]
        [PacketPresentWhen(nameof(UpgradeType), UpgradePacketType.CarveRune, UpgradePacketType.CarveRunePremiumFortune, UpgradePacketType.CarveRuneFortune, UpgradePacketType.CarveRunePremium,
            UpgradePacketType.EnchantFairy)]
        public byte? Unknown { get; set; }

        // How many of the item the window took; always 1 for gear and cards.
        [PacketIndex(12, IsOptional = true)]
        [PacketPresentWhen(nameof(UpgradeType), UpgradePacketType.UpgradeItem, UpgradePacketType.UpgradeItemProtected, UpgradePacketType.UpgradeItemGoldScroll,
            UpgradePacketType.UpgradeSpNoProtection, UpgradePacketType.UpgradeSpProtected, UpgradePacketType.UpgradeSpProtected2, UpgradePacketType.UpgradeSpChiken, UpgradePacketType.UpgradeSpPyjama, UpgradePacketType.UpgradeSpJajamaru, UpgradePacketType.UpgradeSpPirate,
            UpgradePacketType.PerfectSp, UpgradePacketType.PerfectSpDivine)]
        public short? Amount { get; set; }

        // The first argument of the wopen that opened the window, sent back.
        [PacketIndex(13, IsOptional = true)]
        [PacketPresentWhen(nameof(UpgradeType), UpgradePacketType.CarveRune, UpgradePacketType.CarveRunePremiumFortune, UpgradePacketType.CarveRuneFortune, UpgradePacketType.CarveRunePremium,
            UpgradePacketType.UpgradeFairy, UpgradePacketType.EnchantFairy, UpgradePacketType.UpgradeShell, UpgradePacketType.EngraveShell,
            UpgradePacketType.UpgradeItem, UpgradePacketType.UpgradeItemProtected, UpgradePacketType.UpgradeItemGoldScroll, UpgradePacketType.RarifyItem, UpgradePacketType.RarifyItemProtected,
            UpgradePacketType.UpgradeSpNoProtection, UpgradePacketType.UpgradeSpProtected, UpgradePacketType.UpgradeSpProtected2,
            UpgradePacketType.PerfectSp, UpgradePacketType.PerfectSpDivine, UpgradePacketType.SumResistance, UpgradePacketType.SumResistanceBlessed)]
        public short? WindowArgument { get; set; }

        // Set by the "Max. Upgrade" button. The client tries again on each shop_cont.
        [PacketIndex(14, IsOptional = true)]
        [PacketPresentWhen(nameof(UpgradeType), UpgradePacketType.UpgradeItem, UpgradePacketType.UpgradeItemProtected, UpgradePacketType.UpgradeItemGoldScroll,
            UpgradePacketType.UpgradeSpNoProtection, UpgradePacketType.UpgradeSpProtected, UpgradePacketType.UpgradeSpProtected2)]
        public bool? RepeatUntilSuccess { get; set; }

        // The rarity automatic bets stop at; 0 for a single bet.
        [PacketIndex(15, IsOptional = true)]
        [PacketPresentWhen(nameof(UpgradeType), UpgradePacketType.RarifyItem, UpgradePacketType.RarifyItemProtected)]
        public byte? TargetRarity { get; set; }

        // The option the enchantment leaves alone, from 1; 0 for none.
        [PacketIndex(16, IsOptional = true)]
        [PacketPresentWhen(nameof(UpgradeType), UpgradePacketType.EnchantFairy)]
        public byte? KeptOption { get; set; }
    }
}
