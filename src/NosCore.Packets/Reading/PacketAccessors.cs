//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace NosCore.Packets.Reading
{
    // A field the validation reads: an enumeration that must hold a named value, or a reference that must be set.
    [EditorBrowsable(EditorBrowsableState.Never)]
    public sealed record PacketCheck(string Name, Type Type, Func<object, object?> Read, bool IsEnum, bool Required);

    // What reading and validating a packet needs from its type, written at compile time so nothing is compiled
    // or reflected over when the readers are built. A property missing from Getters or Setters (one set only by
    // init, or through a non-public accessor) is reached by reflection instead.
    [EditorBrowsable(EditorBrowsableState.Never)]
    public sealed class PacketAccessor(
        Func<object>? create,
        IReadOnlyDictionary<string, Func<object, object?>> getters,
        IReadOnlyDictionary<string, Action<object, object?>> setters,
        PacketCheck[]? checks,
        bool hasValidationAttributes)
    {
        public Func<object>? Create { get; } = create;

        public IReadOnlyDictionary<string, Func<object, object?>> Getters { get; } = getters;

        public IReadOnlyDictionary<string, Action<object, object?>> Setters { get; } = setters;

        // Null when a checked property could not be read from generated code.
        public PacketCheck[]? Checks { get; } = checks;

        public bool HasValidationAttributes { get; } = hasValidationAttributes;
    }

    // The accessors generated for every packet, registered by each assembly that declares packets when it is loaded.
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static class PacketAccessors
    {
        private static readonly ConcurrentDictionary<Type, PacketAccessor> Accessors = new();

        public static void Register(Type type, PacketAccessor accessor) => Accessors[type] = accessor;

        public static bool TryGet(Type type, [NotNullWhen(true)] out PacketAccessor? accessor)
        {
            RuntimeHelpers.RunModuleConstructor(type.Module.ModuleHandle);
            return Accessors.TryGetValue(type, out accessor);
        }
    }
}
