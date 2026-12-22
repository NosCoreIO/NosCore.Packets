//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System;

namespace NosCore.Packets.Attributes
{
    // An optional field that is left off the line for some values of an earlier field.
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
    public class PacketAbsentWhenAttribute : Attribute
    {
        public PacketAbsentWhenAttribute(string field, params object[] values)
        {
            Field = field;
            Values = values;
        }

        public string Field { get; }

        public object[] Values { get; }
    }
}
