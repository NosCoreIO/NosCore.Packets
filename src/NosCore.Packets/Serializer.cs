//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using NosCore.Packets.Attributes;
using NosCore.Packets.Interfaces;
using NosCore.Packets.Writing;

namespace NosCore.Packets
{
    public class Serializer : ISerializer
    {
        private readonly Dictionary<Type, (PacketWriter Write, bool IsChatPrefix)> _writers = new();

        public Serializer(IEnumerable<Type> types)
        {
            foreach (var type in types)
            {
                Initialize(type);
            }
        }

        private void Initialize(Type type)
        {
            var header = type.GetCustomAttribute<PacketHeaderAttribute>()?.Identification;
            if (string.IsNullOrEmpty(header))
            {
                return;
            }

            if (!PacketWriters.TryGet(type, out var writer))
            {
                throw new InvalidOperationException(
                    $"{type.FullName} has no generated writer: the assembly declaring it must be built with the NosCore.Packets generator.");
            }

            // A chat prefix ("/name text", ":text", ";text") is the start of its line's first word.
            _writers[type] = (writer, header is "/" or ":" or ";");
        }

        public string Serialize(IPacket packet)
        {
            var (write, isChatPrefix) = _writers[packet.GetType()];
            var line = write(packet, false, this);
            return isChatPrefix && line.Length > 1 && line[1] == ' ' ? line.Remove(1, 1) : line;
        }

        public string Serialize(IEnumerable<IPacket> packets)
        {
            return string.Join('￿', packets.Select(Serialize));
        }

        // A field declared as IPacket can hold any packet, so its writer is looked up from the value. RemoveHash
        // writes the packet inline as a line of its own ("e_info 7 4240 ...") instead of "#e_info^7^4240", and
        // RemoveHeader keeps only the fields of its line, joined with '^' so that they stay one token ("7^4240").
        [EditorBrowsable(EditorBrowsableState.Never)]
        public string? WriteAnyPacket(IPacket? value, bool inline, bool isOptional, bool removeHeader)
        {
            if (value == null)
            {
                return isOptional ? null : "-1";
            }

            if (removeHeader)
            {
                var line = _writers[value.GetType()].Write(value, false, this);
                var fields = line.IndexOf(' ');
#pragma warning disable NosCoreWireEscape // the serializer is where the wire escape belongs
                return fields < 0 ? "" : line[(fields + 1)..].Replace(' ', '^');
#pragma warning restore NosCoreWireEscape
            }

            var written = _writers[value.GetType()].Write(value, !inline, this);

            return !inline && value is PacketBase { IsWrittenWithoutHash: true } ? written[1..] : written;
        }
    }
}
