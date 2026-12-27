//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System;

namespace NosCore.Packets.Attributes
{
    [AttributeUsage(AttributeTargets.All)]
    public class PacketIndexAttribute : Attribute
    {
        public PacketIndexAttribute(int index)
        {
            Index = index;
        }

        public PacketIndexAttribute(int index, string specialSeparator)
        {
            Index = index;
            SpecialSeparator = specialSeparator;
        }

        public int Index { get; set; }

        public bool IsOptional { get; set; }

        // A numeric field shared with an enum still accepts its member names on input.
        public Type? EnumNames { get; set; }

        public string? SpecialSeparator { get; set; }

        public bool RemoveHeader { get; set; }

        // The header a packet field written with RemoveHeader is read back with, when the field is declared as IPacket.
        public string? EmbeddedHeader { get; set; }

        // For a field declared as IPacket; a sub-packet with a header of its own is always written without '#'.
        public bool RemoveHash { get; set; }

        public bool EscapeSpaces { get; set; }

        // What EscapeSpaces writes in place of a space; a few client handlers read another mark than '^'.
        public string SpaceEscape { get; set; } = "^";
    }
}
