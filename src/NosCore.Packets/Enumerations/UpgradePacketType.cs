//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Packets.Enumerations
{
    public enum UpgradePacketType
    {
        ItemToPart = 0,
        UpgradeItem = 1, //  UpgradeMode.Normal, UpgradeProtection.None, hasAmulet: HasAmulet
        CellonItem = 3,
        RarifyItem = 7, // mode, protection
        SumResistance = 8,
        UpgradeSpNoProtection = 9, // UpgradeProtection.None
        UpgradeItemProtected = 20, // UpgradeMode.Normal, UpgradeProtection.Protected, hasAmulet: HasAmulet
        RarifyItemProtected = 21, // RarifyMode.Normal, RarifyProtection.Scroll
        UpgradeSpProtected = 25, // Scroll Blue or red - Need to verify
        UpgradeSpProtected2 = 26, // Scroll Blue or red - Need to verify
        UpgradeSpChiken = 35, // Scroll Chiken - event
        UpgradeSpPyjama = 38, // Scroll Pyjama - Event
        UpgradeSpJajamaru = 39,
        PerfectSp = 41,
        UpgradeSpPirate = 42, // Scroll Pirate - Event

        UpgradeItemGoldScroll =
            43, // UpgradeMode.Reduced, UpgradeProtection.Protected, hasAmulet: hasAmulet ( Gold scroll)
        CreateFairyZenas = 50,
        CreateFairyErenia = 51,
        CreateFairyFernon = 52,
        FusionItem = 53,

        // Sent by the tattoo window that wopen 81 opens, with the pocket and slot of the pattern to ink.
        ApplyTattoo = 81,

        // Sent by the tattoo upgrade window that wopen 82 opens. The pocket field carries the action
        // (1 upgrades, 2 removes with a Tattoo Remover) and the slot field the tattoo's skill vnum.
        UpgradeTattoo = 82,

        // Sent by the protected tattoo upgrade window that wopen 85 opens: the pocket field is always 3
        // and the slot field the tattoo's skill vnum.
        UpgradeTattooProtected = 85,

        // The rune windows. The pocket field carries the action, then come the gear's pocket and slot.
        CarveRune = 83,
        CarveRunePremiumFortune = 84,
        CarveRuneFortune = 86,
        CarveRunePremium = 91,

        // Sent by the window of the Dragon Card Protection Scroll.
        UpgradeSpDragonProtected = 90,

        UpgradeFairy = 95,
        EnchantFairy = 96,
        UpgradeShell = 104,
        EngraveShell = 105,
        PerfectSpDivine = 106,
        SumResistanceBlessed = 107
    }
}