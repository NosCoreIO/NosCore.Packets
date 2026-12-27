//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using NosCore.Packets.Attributes;
using NosCore.Packets.Interfaces;
using NosCore.Packets.Reading;

namespace NosCore.Packets
{
    // What a packet type's attributes say about its fields, read once per type instead of once per line.
    internal sealed class PacketLayout
    {
        private static readonly ConcurrentDictionary<Type, PacketLayout> Layouts = new();

        private PacketLayout(Type type)
        {
            var properties = type.GetProperties();
            Fields = properties
                .SelectMany(property => property.GetCustomAttributes(true).OfType<PacketIndexAttribute>().Take(1),
                    (property, index) => new PacketField(type, property, index))
                .OrderBy(field => field.Index.Index)
                .ToArray();
            MaxIndex = Fields.Length == 0 ? 0 : Fields.Max(field => field.Index.Index);
            HasHeader = type.GetCustomAttribute<PacketHeaderAttribute>() != null;

            var required = 0;
            for (var position = Fields.Length - 1; position >= 0; position--)
            {
                Fields[position].RequiredAfter = required;
                Fields[position].OptionalMarkerAfter = position + 1 < Fields.Length
                    && Fields[position + 1] is { Index.IsOptional: true, Underlying: { IsEnum: true } marker } ? marker : null;
                required += Fields[position].Index.IsOptional ? 0 : 1;
            }

            JoinSeparators = Fields
                .Select(field => field.Index)
                .Where(index => index.Index > 0)
                .Select(index => index.SpecialSeparator)
                .OfType<string>()
                .Where(separator => separator.Length > 0 && separator != " ")
                .ToArray();
            ValueSeparators = properties
                .Where(property => !typeof(IPacket).IsAssignableFrom(property.PropertyType))
                .Select(property => property.GetCustomAttribute<PacketIndexAttribute>()?.SpecialSeparator)
                .OfType<string>()
                .Where(separator => separator.Length > 0 && separator != " ")
                .Distinct()
                .ToArray();
            TokenSpan = MaxIndex + 1 - Fields.Count(field => field.Index.Index > 0 && field.JoinedSeparator != null);
            LeftOutCandidates = Fields
                .Where(field => field.Index.IsOptional && field.Index.Index != MaxIndex && field.IsScalar)
                .Select(field => field.Name)
                .ToArray();
        }

        public static PacketLayout Of(Type type) => Layouts.GetOrAdd(type, static type => new PacketLayout(type));

        // The indexed properties, in index order.
        public PacketField[] Fields { get; }

        public int MaxIndex { get; }

        public bool HasHeader { get; }

        // How many of the line's tokens the type spans when its fields are space-separated: a field joined to the
        // one before it ("2/3") shares that one's token.
        public int TokenSpan { get; }

        // The separators a field after the first names for itself ("id|experience"), which mark a sub-packet
        // written as one token.
        public string[] JoinSeparators { get; }

        // The separators a value field names for itself ("vnum.current/total"), in declaration order.
        public string[] ValueSeparators { get; }

        // The optional fields that a line may leave out ahead of the last one.
        public string[] LeftOutCandidates { get; }

        // Whether a text of the packet, or of a sub-packet in it, writes its spaces as vertical tabs.
        public bool HoldsVerticalTabs() => HoldsVerticalTabs(new HashSet<PacketLayout>());

        private bool HoldsVerticalTabs(HashSet<PacketLayout> visited) => visited.Add(this) && Fields.Any(field =>
            field.Index is { EscapeSpaces: true, SpaceEscape: "\v" }
            || (field.Kind == FieldKind.SubPacket && field.Layout.HoldsVerticalTabs(visited))
            || (field.Kind == FieldKind.List && typeof(IPacket).IsAssignableFrom(field.ElementType) && field.ElementLayout.HoldsVerticalTabs(visited)));

        // A sub-packet written as one token joins its fields with the list's separator, or with the
        // separator a field names for itself (gexp's "id|experience").
        public bool IsJoined(string token, string listSeparator)
        {
            if (token.Contains(listSeparator, StringComparison.Ordinal))
            {
                return true;
            }

            foreach (var separator in JoinSeparators)
            {
                if (token.Contains(separator, StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }
    }

    internal enum FieldKind
    {
        Text,
        Guid,
        Boolean,
        Enumeration,
        Arguments,
        Array,
        List,
        AnyPacket,
        SubPacket,
        Value,
    }

    internal sealed class PacketField
    {
        private PacketLayout? _layout;
        private PacketLayout? _elementLayout;
        private Func<IEnumerable<object?>, object>? _fillList;

        public PacketField(Type packetType, PropertyInfo property, PacketIndexAttribute index)
        {
            Property = property;
            Name = property.Name;
            Type = property.PropertyType;
            Index = index;
            Underlying = Nullable.GetUnderlyingType(Type);
            Kind = KindOf(Type);
            var scalar = Underlying ?? Type;
            IsScalar = scalar.IsEnum || scalar.IsPrimitive || scalar == typeof(Guid);
            AcceptsNull = Underlying != null || !Type.IsValueType;
            Default = Type.GetDefaultValue();
            JoinedSeparator = index is not PacketListIndexAttribute && (IsScalar || Type == typeof(string))
                && index.SpecialSeparator is { Length: > 0 } separator && !separator.Any(char.IsWhiteSpace)
                    ? separator
                    : null;
            SubPacketSeparator = index is PacketListIndexAttribute list ? list.ListSeparator : index.SpecialSeparator;
            ElementType = Type.GetElementType() ?? (Type.GetGenericArguments() is { Length: > 0 } arguments ? arguments[0] : null);

            if (Kind == FieldKind.Enumeration)
            {
                var enumType = Underlying ?? Type;
                MinusOneIsDefault = !(Enum.TryParse(enumType, "-1", out var minusOne) && minusOne is { } value && Enum.IsDefined(enumType, value));
            }

            foreach (var presentWhen in property.GetCustomAttributes<PacketPresentWhenAttribute>().Reverse())
            {
                PresentWhen = new FieldCondition(packetType, presentWhen.Field, presentWhen.Values, PresentWhen);
            }

            foreach (var absentWhen in property.GetCustomAttributes<PacketAbsentWhenAttribute>())
            {
                PresentWhen = new FieldCondition(packetType, absentWhen.Field, absentWhen.Values, PresentWhen, negated: true);
            }

            if (Type == typeof(Game18NArguments) && property.GetCustomAttribute<PacketFreeTextWhenAttribute>() is { } freeTextWhen)
            {
                FreeTextWhen = new FieldCondition(packetType, freeTextWhen.Field, freeTextWhen.Values);
            }
        }

        public PropertyInfo Property { get; }

        public string Name { get; }

        public Type Type { get; }

        public Type? Underlying { get; }

        public PacketIndexAttribute Index { get; }

        public FieldKind Kind { get; }

        public bool IsScalar { get; }

        public bool AcceptsNull { get; }

        public object? Default { get; }

        public bool MinusOneIsDefault { get; }

        // A field written with its own separator rides on the token before it ("familyId.title").
        public string? JoinedSeparator { get; }

        public string? SubPacketSeparator { get; }

        public Type? ElementType { get; }

        public FieldCondition? PresentWhen { get; }

        public FieldCondition? FreeTextWhen { get; }

        // How many of the fields after this one the line cannot leave out.
        public int RequiredAfter { get; set; }

        // The enumeration of the next field when a line can leave that field out.
        public Type? OptionalMarkerAfter { get; set; }

        public Type RequiredElementType => ElementType ?? throw new InvalidOperationException($"{Name} is not a list.");

        public PacketLayout ElementLayout => _elementLayout ??= PacketLayout.Of(RequiredElementType);

        public PacketLayout Layout => _layout ??= PacketLayout.Of(Type);

        public Func<IEnumerable<object?>, object> FillList => _fillList ??= RequiredElementType.GetAndFillListMethod();

        private static FieldKind KindOf(Type type) => type switch
        {
            _ when type == typeof(string) => FieldKind.Text,
            _ when type == typeof(Guid) || type == typeof(Guid?) => FieldKind.Guid,
            _ when type == typeof(bool) || type == typeof(bool?) => FieldKind.Boolean,
            _ when type.BaseType == typeof(Enum) || (Nullable.GetUnderlyingType(type)?.IsEnum ?? false) => FieldKind.Enumeration,
            _ when type == typeof(Game18NArguments) => FieldKind.Arguments,
            { IsArray: true } => FieldKind.Array,
            _ when typeof(ICollection).IsAssignableFrom(type) => FieldKind.List,
            _ when type == typeof(IPacket) => FieldKind.AnyPacket,
            _ when typeof(IPacket).IsAssignableFrom(type) => FieldKind.SubPacket,
            _ => FieldKind.Value,
        };
    }

    // A field that is on the line, or read a certain way, only for some values of an earlier field.
    internal sealed class FieldCondition
    {
        private readonly Func<object, object?> _read;
        private readonly object[] _values;
        private readonly FieldCondition? _also;
        private readonly bool _negated;

        public FieldCondition(Type packetType, string field, object[] values, FieldCondition? also = null, bool negated = false)
        {
            _negated = negated;
            _values = values;
            _also = also;
            if (packetType.GetProperty(field) is not { } property)
            {
                _read = static _ => null;
                return;
            }

            if (PacketAccessors.TryGet(packetType, out var accessor) && accessor.Getters.TryGetValue(field, out var read))
            {
                _read = read;
                return;
            }

            var packet = Expression.Parameter(typeof(object));
            _read = Expression.Lambda<Func<object, object?>>(
                Expression.Convert(Expression.Property(property.GetMethod?.IsStatic == true ? null : Expression.Convert(packet, packetType), property), typeof(object)),
                packet).Compile();
        }

        public bool Holds(object packet)
        {
            var value = _read(packet);
            return Array.IndexOf(_values, value) >= 0 != _negated && (_also?.Holds(packet) ?? true);
        }
    }
}
