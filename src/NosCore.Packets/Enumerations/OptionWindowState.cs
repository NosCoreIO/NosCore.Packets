//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------


namespace NosCore.Packets.Enumerations
{
    public enum OptionWindowState
    {
        Close = -2,
        Reset = -1,

        // The options the gear in the window has now.
        Current = 1,

        // The options it has after the roll, beside the ones it had.
        Result = 2
    }
}
