//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Packets.Attributes;
using NosCore.Packets.ClientPackets.Battle;
using NosCore.Packets.ClientPackets.Drops;
using NosCore.Packets.ClientPackets.Families;
using NosCore.Packets.ClientPackets.Groups;
using NosCore.Packets.ClientPackets.Inventory;
using NosCore.Packets.ClientPackets.Player;
using NosCore.Packets.ClientPackets.Relations;
using NosCore.Packets.ClientPackets.Shops;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.Tests
{
    // ClientLines.txt holds one line per shape the client builds, spacing included and with invented values. A line that
    // cannot be read in full yet carries the reason after a tab.
    [TestClass]
    public class ClientLineTests
    {
        private static readonly Deserializer Deserializer = new(TypesSent(onLoginScreen: false));
        private static readonly Deserializer LoginDeserializer = new(TypesSent(onLoginScreen: true));
        private static readonly Serializer Serializer = new(PacketCorpus.SerializableTypes);

        // Classes beside the client's packets that the current client never sends: old headers and the server's own lines.
        private static readonly string[] NotSentByTheClient =
        [
            nameof(FlPacket), nameof(PinvPacket), nameof(ReloadFinfoPacket),
            nameof(BpmPacket), nameof(BpoPacket), nameof(BppPacket), nameof(GidxPacket),
            nameof(MultiTargetListSubPacket), nameof(PdtiPacket), nameof(RsfiPacket), nameof(SellListPacket)
        ];

        public static IEnumerable<object[]> Lines => File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "ClientLines.txt"))
            .Select(line => line.Split('\t'))
            .Select(parts => new object[] { parts[0], parts.ElementAtOrDefault(1) ?? string.Empty });

        [TestMethod]
        [DynamicData(nameof(Lines))]
        public void EveryLineTheClientSendsIsReadInFull(string line, string knownGap)
        {
            var problem = Problem(line);

            if (knownGap.Length > 0)
            {
                Assert.IsNotNull(problem, $"'{line}' is read in full now, so its reason can go: {knownGap}");
                return;
            }

            Assert.IsNull(problem, $"'{line}' {problem}");
        }

        [TestMethod]
        public void EveryClientPacketHasALine()
        {
            var read = Lines.Select(line => Read((string)line[0])?.GetType()).ToHashSet();
            var missing = PacketCorpus.PacketTypes
                .Where(type => type.IsPublic && type.FullName?.Contains(".ClientPackets") == true && !read.Contains(type))
                .Select(type => type.Name)
                .Except(NotSentByTheClient);

            CollectionAssert.AreEqual(Array.Empty<string>(), missing.ToArray(), string.Join(", ", missing));
        }

        private static string? Problem(string line)
        {
            if (Read(line) is not { } packet)
            {
                return "is refused";
            }

            if (packet is UnresolvedPacket)
            {
                return "has no packet class";
            }

            if (!packet.IsValid)
            {
                return $"is not valid: {string.Join(", ", packet.ValidationResult.Select(result => result.ErrorMessage))}";
            }

            // Fields the line leaves out are written back at its end, so only what it does hold is compared.
            var sent = Tokens(line);
            var kept = Tokens(Serializer.Serialize(packet));
            return sent.SequenceEqual(kept.Take(sent.Count)) ? null : $"is read as '{string.Join(' ', kept)}'";
        }

        private static PacketBase? Read(string line)
        {
            try
            {
                // Once in the world the client numbers its lines.
                var packet = line.StartsWith("NoS0", StringComparison.Ordinal)
                    ? (PacketBase)LoginDeserializer.Deserialize(line)
                    : (PacketBase)Deserializer.Deserialize($"1234 {line}");
                packet.KeepAliveId = null;
                return packet;
            }
            catch (ArgumentException)
            {
                return null;
            }
        }

        // Without the header, which an alias changes, nor the zeros in front of a number.
        private static List<string> Tokens(string line) =>
            line.Split([' ', '.', '\v'], StringSplitOptions.RemoveEmptyEntries).Skip(1)
                .Select(token => long.TryParse(token, out var number) ? $"{number}" : token).ToList();

        private static IEnumerable<Type> TypesSent(bool onLoginScreen) => PacketCorpus.SerializableTypes
            .Where(type => type.GetCustomAttribute<PacketHeaderAttribute>() is not { } header
                || (header.Scopes & Scope.OnLoginScreen) != 0 == onLoginScreen);
    }
}
