//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Packets.Enumerations
{
    // The button pressed to start the production. Only champion gear made out of another piece has two.
    public enum PdtseOption : byte
    {
        None = 0,
        KeepOptions = 1,
        RandomOptions = 2
    }
}
