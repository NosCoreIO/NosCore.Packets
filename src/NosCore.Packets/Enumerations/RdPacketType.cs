//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Packets.Enumerations
{
    public enum RdPacketType : short
    {
        Join = 1,
        Leave = 2,
        Kick = 3,
        Disband = 4,

        // Clicking a team on the raid board, answered with rdlstv.
        ShowListedTeam = 6
    }
}
