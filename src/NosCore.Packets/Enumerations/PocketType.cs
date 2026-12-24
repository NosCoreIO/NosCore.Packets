//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Packets.Enumerations
{
    public enum PocketType : byte
    {
        Equipment = 0,
        Main = 1,
        Etc = 2,
        Miniland = 3,

        // The client names these two only when it asks to sort them.
        Warehouse = 4,
        PartnerBackpack = 5,

        Specialist = 6,
        Costume = 7,
        Mount = 9,
        Raid = 10,

        // Worn equipment, as the client names it when an item is dropped onto it.
        Wear = 100
    }
}