//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;

namespace NosCore.Packets.Writing
{
    // The field writers the generated packet writers call. A writer returns null for a field that is left off
    // the line, and otherwise the field's text with the separator in front of it.
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static class PacketText
    {
        // The wire format does not depend on the culture of the machine writing it.
        public static string? Text(object? value) =>
            value is IFormattable formattable ? formattable.ToString(null, CultureInfo.InvariantCulture) : value?.ToString();

        public static string Value(object? value, string? separator) => string.Concat(separator, Text(value));

        public static string? Boolean(bool? value, string? separator) =>
            value is { } flag ? string.Concat(separator, flag ? "1" : "0") : null;

        public static string Enumeration(long value, string? separator) =>
            string.Concat(separator, value.ToString(CultureInfo.InvariantCulture));

        public static string? Nullable(string? value, bool isOptional, string? separator) =>
            value is null ? isOptional ? null : string.Concat(separator, "-1") : string.Concat(separator, value);

        public static string? String(string? value, string? separator, string? escapeSeparator, StringField field)
        {
            if (value is null)
            {
                return field.IsOptional ? null : string.Concat(separator, "-");
            }

            if (string.IsNullOrEmpty(escapeSeparator) || field is { IsLast: true, EscapeSpaces: false })
            {
                return string.Concat(separator, value);
            }

            var escaped = field.EscapeSpaces ? value.Replace(" ", field.SpaceEscape) : value;
            escaped = escaped.Replace(escapeSeparator, "^");
            // A nested value also sits inside a field of the packet above it.
            if (field.IsNested)
            {
#pragma warning disable NosCoreWireEscape // the serializer is where the wire escape belongs
                escaped = escaped.Replace(" ", "^");
#pragma warning restore NosCoreWireEscape
            }

            return string.Concat(separator, escaped);
        }

        public static string Join<T>(string separator, IEnumerable<T> items, Func<T, bool, Serializer, string?> write,
            bool injected, Serializer serializer)
        {
            var written = new List<string?>();
            foreach (var item in items)
            {
                written.Add(write(item, injected, serializer));
            }

            return string.Join(separator, written);
        }

        public static bool AllAbsent(IEnumerable items)
        {
            var any = false;
            foreach (var item in items)
            {
                if (item != null && !(item is sbyte or short or int or long && Convert.ToInt64(item, CultureInfo.InvariantCulture) == -1))
                {
                    return false;
                }

                any = true;
            }

            return any;
        }

        public static List<T> PadToMinimumLength<T>(IEnumerable<T>? source, int minimum) where T : new()
        {
            var list = source?.ToList() ?? new List<T>();
            while (list.Count < minimum)
            {
                list.Add(new T());
            }

            return list;
        }
    }

    [EditorBrowsable(EditorBrowsableState.Never)]
    public readonly record struct StringField(bool IsLast, bool IsOptional, bool IsNested, bool EscapeSpaces, string SpaceEscape);
}
