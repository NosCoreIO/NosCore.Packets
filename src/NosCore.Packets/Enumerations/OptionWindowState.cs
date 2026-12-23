//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------


namespace NosCore.Packets.Enumerations
{
    public enum OptionWindowState
    {
        // The Bet window only: the bet changed nothing, and automatic bets go on.
        Unchanged = -3,
        Close = -2,
        Reset = -1,

        // The options the gear in the window has now.
        Current = 1,

        // The options it has after the roll, beside the ones it had.
        Result = 2,

        // The Bet window only: like Result, and automatic bets stop.
        FinalResult = 3
    }
}
