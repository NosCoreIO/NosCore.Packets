//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Packets.Enumerations
{
    // Picks the gauge's title and token icons for each specialist. The first four count Mineral,
    // Explosive Charge, Pyrosphere and Spare Battery tokens, the last four Dimensional Synchronisation.
    public enum SpecialistGaugeType : sbyte
    {
        Hidden = -1,
        StoneBreaker = 8,
        FogHunter = 9,
        FireStorm = 10,
        Thunderer = 11,
        Achilles = 12,
        AdmiralYi = 13,
        Merlin = 14,
        Thor = 15
    }
}
