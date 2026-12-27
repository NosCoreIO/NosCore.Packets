//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Packets.Enumerations
{
    // What the perfume window does with the item put in it.
    public enum PerfumeAnswer : byte
    {
        // The item leaves the window again, which only takes items bound to someone else.
        Refused = 1,

        // The window shows the perfumes and the gold the item costs.
        Accepted = 2
    }
}
