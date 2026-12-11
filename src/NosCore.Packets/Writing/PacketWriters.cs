//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using NosCore.Packets.Interfaces;

namespace NosCore.Packets.Writing
{
    // Writes a packet as a line, or with a leading '#' and '^' separators when it sits in another packet's field.
    public delegate string PacketWriter(IPacket packet, bool injected, Serializer serializer);

    // The writers generated for every headered packet, registered by each assembly that declares packets
    // when that assembly is loaded.
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static class PacketWriters
    {
        private static readonly ConcurrentDictionary<Type, PacketWriter> Writers = new();

        public static void Register(Type type, PacketWriter writer) => Writers[type] = writer;

        public static bool TryGet(Type type, [NotNullWhen(true)] out PacketWriter? writer)
        {
            RuntimeHelpers.RunModuleConstructor(type.Module.ModuleHandle);
            return Writers.TryGetValue(type, out writer);
        }
    }
}
