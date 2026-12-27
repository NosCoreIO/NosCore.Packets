//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Packets.Enumerations
{
    public enum WindowType : byte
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
        Production = 27,
        Production2 = 28,
        ExamineRelics = 29,
        Exchange = 30,
        NosBazaar = 32,
        ExamineRelics2 = 33,
        UpgradeSpChiken = 35, // Scroll Chiken - event
        ListFamilySkills = 37,
        UpgradeSpPyjama = 38, // Scroll Pyjama - Event
        UpgradeSpJajamaru = 39,
        PerfectSp = 41,
        UpgradeSpPirate = 42, // Scroll Pirate - Event

        UpgradeItemGoldScroll =
            43, // UpgradeMode.Reduced, UpgradeProtection.Protected, hasAmulet: hasAmulet ( Gold scroll)
        GoldenSPCardHolder = 44,
        CreateFairyZenas = 50,
        CreateFairyErenia = 51,
        CreateFairyFernon = 52,
        FusionItem = 53,
        ApplyTattoo = 81,
        UpgradeTattoo = 82,
        CarveRune = 83,
        CarveRunePremiumFortune = 84,
        UpgradeTattooProtected = 85,
        CarveRuneFortune = 86,
        UpgradeSpDragonProtected = 90,
        CarveRunePremium = 91,
        UpgradeFairy = 95,
        EnchantFairy = 96,
        ProduceShellPowder = 99,
        UpgradeShell = 104,
        EngraveShell = 105,
        PerfectSpDivine = 106,
        SumResistanceBlessed = 107
    }
}