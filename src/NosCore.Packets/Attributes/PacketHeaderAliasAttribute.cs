//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System;

namespace NosCore.Packets.Attributes
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class PacketHeaderAliasAttribute : Attribute
    {
        public PacketHeaderAliasAttribute(string identification)
        {
            Identification = identification;
        }

        /// <summary>
        ///     the header as the client writes it, which may be several words
        /// </summary>
        public string Identification { get; set; }

        /// <summary>
        ///     the first field of the packet, for a header whose words already say it
        /// </summary>
        public string? FirstField { get; set; }

        /// <summary>
        ///     anything that can be used to filter alias
        /// </summary>
        public string? Flag { get; set; }
    }
}