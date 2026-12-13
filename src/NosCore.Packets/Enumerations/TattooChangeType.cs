//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Packets.Enumerations
{
    public enum TattooChangeType : byte
    {
        // Loa Switch Crystal: the choice is the cast id of the loa picked in the window.
        Loa = 0,

        // Tattoo Switch Scroll: the choice is the skill vnum picked in the window.
        Skill = 1,

        // Tattoo Switch Scroll (random): no choice is sent.
        RandomSkill = 2
    }
}
