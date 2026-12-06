//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------
namespace NosCore.Packets.Enumerations
{
    public enum CamouflageType : byte
    {
        Shown = 0,
        Hidden = 1,
        // Sent to a hidden player who attacks, just before the hit.
        Attacking = 2
    }
}
