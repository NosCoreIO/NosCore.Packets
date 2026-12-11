//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Packets.Enumerations
{
    public enum FbRequestType : byte
    {
        // A member leaving the team window; sent as `fb 2 1`.
        Leave = 2,
        // The same button once the battle has been entered (fbt 5 2).
        LeaveBattle = 7
    }
}
