//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Packets.Enumerations
{
    public enum ReqInfoType
    {
        PlayerInfo = 1,
        NpcInfo = 5,
        MateInfo = 6,
        ItemInfo = 12,

        // Gear dropped into its upgrade window; the target is its equipment slot.
        FairyOptions = 13,
        ShellOptions = 14,
        BetOptions = 15
    }
}