//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Packets.Enumerations
{
    public enum FamilyRewardState : short
    {
        // "[Effect active]"
        Active = 0,

        // "[Only usable by Family Head/Family Deputy.]"
        Usable = 1,

        // "[Already used today]"
        UsedToday = 2
    }
}
