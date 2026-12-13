//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Packets.Enumerations
{
    // Traces also carry 2, which the client keeps as 1 and adds a second flag of its own; its meaning is not known yet.
    public enum CharacterCreationMode : byte
    {
        Default = 0,
        AllClasses = 1
    }
}
