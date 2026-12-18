//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Packets.Enumerations
{
    public enum RaidBannerType : byte
    {
        Started = 0,
        BossDefeated = 1,
        // A member is out of the raid: knocked out with no life left, or leaving as the raid is lost.
        MemberOut = 4
    }
}
