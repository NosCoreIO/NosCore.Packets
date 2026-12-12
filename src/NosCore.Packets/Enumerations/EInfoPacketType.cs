//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Packets.Enumerations
{
    public enum EInfoPacketType
    {
        WeaponDefault = 0,
        MainWeaponArcher = 1,
        Armor = 2,
        Hat = 3,
        Jewelery = 4,
        MainWeaponMagician = 5,
        SpecialistHolder = 7,
        // The client tells a card holder from a pet or partner bead by the item, not by this type.
        NosMateHolder = 7,
        Specialist = 8,
        Shell = 9,
        SpeedBooster = 11,
        FairyBead = 12,
        PartnerSpecialistHolder = 13
    }
}