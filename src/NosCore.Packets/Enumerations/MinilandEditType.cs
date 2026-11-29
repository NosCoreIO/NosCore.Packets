//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Packets.Enumerations
{
    public enum MinilandEditType : byte
    {
        // Sent alone when the owner leaves Install mode.
        EndInstall = 0,
        Intro = 1,
        State = 2
    }
}
