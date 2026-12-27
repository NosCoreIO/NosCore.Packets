//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace NosCore.Packets.Generator
{
    // What PacketIndexAttribute and PacketListIndexAttribute say about one field.
    internal sealed record IndexInfo(int Index)
    {
        public bool IsOptional { get; init; }
        public string? SpecialSeparator { get; init; }
        public bool RemoveHeader { get; init; }
        public bool RemoveHash { get; init; }
        public bool EscapeSpaces { get; init; }
        public string SpaceEscape { get; init; } = "^";
        public string? ListSeparator { get; init; }
        public int Length { get; init; }
        public bool TrailingSeparatorWhenAllAbsent { get; init; }
        public bool MinusOneWhenEmpty { get; init; }
    }

    internal sealed record IndexedProperty(IPropertySymbol Property, IndexInfo Index)
    {
        public string Name => Property.Name;

        public ITypeSymbol Type => Property.Type;
    }

    // An attribute derived from a packet attribute: its constructor can compute anything, so it cannot be read.
    internal sealed class UnreadableAttributeException(string message) : System.Exception(message);

    internal static class Symbols
    {
        public const string PacketBase = "NosCore.Packets.PacketBase";
        private const string IPacket = "NosCore.Packets.Interfaces.IPacket";
        private const string PacketIndexAttribute = "NosCore.Packets.Attributes.PacketIndexAttribute";
        private const string PacketListIndexAttribute = "NosCore.Packets.Attributes.PacketListIndexAttribute";
        private const string PacketHeaderAttribute = "NosCore.Packets.Attributes.PacketHeaderAttribute";

        public static string Name(ITypeSymbol type) => type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

        // A property named after a keyword ("@class") has to keep its '@' in generated code.
        public static string Identifier(string name) =>
            Microsoft.CodeAnalysis.CSharp.SyntaxFacts.GetKeywordKind(name) != Microsoft.CodeAnalysis.CSharp.SyntaxKind.None ? "@" + name : name;

        public static string MetadataName(ITypeSymbol type) =>
            type.ContainingNamespace is { IsGlobalNamespace: false } ns ? $"{ns.ToDisplayString()}.{type.MetadataName}" : type.MetadataName;

        public static bool DerivesFrom(ITypeSymbol? type, string baseName)
        {
            for (var current = type; current != null; current = current.BaseType)
            {
                if (MetadataName(current) == baseName)
                {
                    return true;
                }
            }

            return false;
        }

        public static bool IsIPacket(ITypeSymbol type) => type.TypeKind == TypeKind.Interface && MetadataName(type) == IPacket;

        public static bool IsPacket(ITypeSymbol type) => IsIPacket(type) || type.AllInterfaces.Any(IsIPacket);

        public static ITypeSymbol? NullableUnderlying(ITypeSymbol type) =>
            type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable
                ? nullable.TypeArguments[0]
                : null;

        public static bool IsCollection(ITypeSymbol type) =>
            type is IArrayTypeSymbol || type.AllInterfaces.Any(i => MetadataName(i) == "System.Collections.ICollection");

        // The first generic argument, or the array's element type; null for anything else.
        public static ITypeSymbol? ElementType(ITypeSymbol type) => type switch
        {
            IArrayTypeSymbol array => array.ElementType,
            INamedTypeSymbol { TypeArguments.Length: > 0 } named => named.TypeArguments[0],
            _ => null,
        };

        public static bool IsPrimitive(ITypeSymbol type) => type.SpecialType is SpecialType.System_Boolean or SpecialType.System_Char
            or SpecialType.System_SByte or SpecialType.System_Byte or SpecialType.System_Int16 or SpecialType.System_UInt16
            or SpecialType.System_Int32 or SpecialType.System_UInt32 or SpecialType.System_Int64 or SpecialType.System_UInt64
            or SpecialType.System_Single or SpecialType.System_Double or SpecialType.System_IntPtr or SpecialType.System_UIntPtr;

        // What `new T()` needs: a class gets an implicit public constructor, a struct only an explicit one counts.
        public static bool HasPublicParameterlessConstructor(ITypeSymbol type) =>
            type is INamedTypeSymbol { IsAbstract: false } named && named.InstanceConstructors.Any(ctor =>
                ctor.Parameters.Length == 0 && ctor.DeclaredAccessibility == Accessibility.Public
                && (named.TypeKind == TypeKind.Class || !ctor.IsImplicitlyDeclared));

        // The packet's header, inherited from a base class when the type has none of its own.
        public static string? Header(ITypeSymbol type)
        {
            for (var current = type; current != null; current = current.BaseType)
            {
                var attribute = current.GetAttributes().FirstOrDefault(a => DerivesFrom(a.AttributeClass, PacketHeaderAttribute));
                if (attribute != null)
                {
                    var named = attribute.NamedArguments.FirstOrDefault(a => a.Key == "Identification");
                    return named.Key != null
                        ? named.Value.Value as string
                        : AttributeArguments.Of(attribute, PacketHeaderAttribute).TryGetValue("identification", out var header) ? header as string : null;
                }
            }

            return null;
        }

        public static IPropertySymbol? PropertyNamed(ITypeSymbol type, string name)
        {
            for (var current = type; current != null; current = current.BaseType)
            {
                if (current.GetMembers(name).OfType<IPropertySymbol>().FirstOrDefault() is { } property)
                {
                    return property;
                }
            }

            return null;
        }

        // The public properties carrying a PacketIndex, in index order: the type's own first, then its base classes',
        // with an override or a hiding property taking the place of the one it replaces.
        public static List<IndexedProperty> IndexedProperties(ITypeSymbol type)
        {
            var seen = new HashSet<string>();
            var properties = new List<IPropertySymbol>();
            for (var current = type; current != null; current = current.BaseType)
            {
                foreach (var property in current.GetMembers().OfType<IPropertySymbol>())
                {
                    if (property.IsIndexer || property.DeclaredAccessibility != Accessibility.Public
                        || (property.IsStatic && !SymbolEqualityComparer.Default.Equals(current, type)))
                    {
                        continue;
                    }

                    if (seen.Add(property.Name))
                    {
                        properties.Add(property);
                    }
                }
            }

            return properties
                .Select(property => (Property: property, Index: Index(property) is { } index ? Implied(index, property.Type) : null))
                .Where(field => field.Index != null)
                .Select((field, order) => (field.Property, Index: field.Index!, Order: order))
                .OrderBy(field => field.Index.Index)
                .ThenBy(field => field.Order)
                .Select(field => new IndexedProperty(field.Property, field.Index))
                .ToList();
        }

        // A sub-packet field is spread over the line's tokens unless it names a separator, and one with a header of
        // its own is written without '#', so neither needs saying on the attribute.
        private static IndexInfo Implied(IndexInfo index, ITypeSymbol type)
        {
            if (!IsPacket(type) || IsIPacket(type) || IsCollection(type))
            {
                return index;
            }

            return Header(type) == null
                ? index with { SpecialSeparator = index.SpecialSeparator == " " ? null : index.SpecialSeparator }
                : index with { RemoveHash = true };
        }

        private static IndexInfo? Index(IPropertySymbol property)
        {
            var attribute = property.GetAttributes().FirstOrDefault(a => DerivesFrom(a.AttributeClass, PacketIndexAttribute));
            if (attribute == null)
            {
                return null;
            }

            var arguments = AttributeArguments.Of(attribute, PacketIndexAttribute, PacketListIndexAttribute);
            var info = new IndexInfo(arguments.TryGetValue("index", out var index) && index is int position ? position : 0)
            {
                SpecialSeparator = arguments.TryGetValue("specialSeparator", out var separator) ? separator as string : null,
            };

            foreach (var argument in attribute.NamedArguments)
            {
                var value = argument.Value.Value;
                info = argument.Key switch
                {
                    "Index" => info with { Index = (int)value! },
                    "IsOptional" => info with { IsOptional = (bool)value! },
                    "SpecialSeparator" => info with { SpecialSeparator = value as string },
                    "RemoveHeader" => info with { RemoveHeader = (bool)value! },
                    "RemoveHash" => info with { RemoveHash = (bool)value! },
                    "EscapeSpaces" => info with { EscapeSpaces = (bool)value! },
                    "SpaceEscape" => info with { SpaceEscape = (string)value! },
                    "ListSeparator" => info with { ListSeparator = value as string },
                    "Length" => info with { Length = (sbyte)value! },
                    "TrailingSeparatorWhenAllAbsent" => info with { TrailingSeparatorWhenAllAbsent = (bool)value! },
                    "MinusOneWhenEmpty" => info with { MinusOneWhenEmpty = (bool)value! },
                    _ => info,
                };
            }

            return info;
        }
    }
}
