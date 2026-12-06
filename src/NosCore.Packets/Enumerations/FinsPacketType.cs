//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Packets.Enumerations
{
    // Official EU trace 2026-11-29: "dlgi2 #fins^-1^<id> #fins^-99^<id> 243 1 <name>"; the client answered
    // "#fins^-1^<id>" and was told it is now a friend (infoi 937).
    public enum FinsPacketType : sbyte
    {
        Accepted = -1,
        Rejected = -99
    }
}