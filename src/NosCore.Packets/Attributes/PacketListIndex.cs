//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System;

namespace NosCore.Packets.Attributes
{
    // A collection under PacketIndex is already read and written as a list; this is only for the settings below.
    [AttributeUsage(AttributeTargets.All)]
    public class PacketListIndexAttribute : PacketIndexAttribute
    {
        public PacketListIndexAttribute(int index) : base(index)
        {
        }

        public string? ListSeparator { get; set; }
        public sbyte Length { get; set; }

        // A list whose items are all absent ends with its separator ("-1.-1.-1.").
        public bool TrailingSeparatorWhenAllAbsent { get; set; }

        // An empty list is written as "-1" rather than left blank.
        public bool MinusOneWhenEmpty { get; set; }
    }
}