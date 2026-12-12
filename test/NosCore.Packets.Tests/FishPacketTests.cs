//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Packets.Enumerations;
using NosCore.Packets.Interfaces;
using NosCore.Packets.ServerPackets.Player;

namespace NosCore.Packets.Tests
{
    [TestClass]
    public class FishPacketTests
    {
        private static readonly ISerializer Serializer = new Serializer(new[] { typeof(FishPacket) });
        private static readonly IDeserializer Deserializer = new Deserializer(new[] { typeof(FishPacket), typeof(FishLogRowSubPacket), typeof(FishTitleSubPacket) });

        [TestMethod]
        public void TheLoginFishLogWritesEachRowDottedAndTheTitleEntryLast()
        {
            var wire = Serializer.Serialize(new FishPacket
            {
                Type = FishPacketType.Login,
                Rows = new List<FishLogRowSubPacket>
                {
                    new() { Index = 0, A = 0, B = 0 },
                    new() { Index = 3, A = 5, B = 12 },
                },
                TitleEntryType = 2,
                Title = new FishTitleSubPacket { ShownTitleVNum = 9300, EffectiveTitleVNum = 9301 },
            });

            Assert.AreEqual("fish 0 0.0.0 3.5.12 2 -1.9300.9301", wire);
        }

        [TestMethod]
        public void TheLoginFishLogCarriesAllHundredRows()
        {
            var wire = Serializer.Serialize(new FishPacket
            {
                Rows = Enumerable.Range(0, 100).Select(index => new FishLogRowSubPacket { Index = (short)index }).ToList(),
                TitleEntryType = 2,
                Title = new FishTitleSubPacket { ShownTitleVNum = 0, EffectiveTitleVNum = 0 },
            });

            var expected = $"fish 0 {string.Join(' ', Enumerable.Range(0, 100).Select(index => $"{index}.0.0"))} 2 -1.0.0";
            Assert.AreEqual(expected, wire);
        }

        [TestMethod]
        public void AFishPacketWithoutALogWritesOnlyItsType()
        {
            Assert.AreEqual("fish 2", Serializer.Serialize(new FishPacket { Type = FishPacketType.Fishing }));
        }

        [TestMethod]
        public void TheLoginFishLogReadsBackIntoRowsAndTitle()
        {
            var packet = (FishPacket)Deserializer.Deserialize("fish 0 0.0.0 3.5.12 2 -1.9300.9301");

            Assert.AreEqual(2, packet.Rows?.Count);
            Assert.AreEqual((short)3, packet.Rows?[1].Index);
            Assert.AreEqual(5, packet.Rows?[1].A);
            Assert.AreEqual(12, packet.Rows?[1].B);
            Assert.AreEqual((byte?)2, packet.TitleEntryType);
            Assert.AreEqual((short)-1, packet.Title?.Unknown);
            Assert.AreEqual((short)9300, packet.Title?.ShownTitleVNum);
            Assert.AreEqual((short)9301, packet.Title?.EffectiveTitleVNum);
        }

        [TestMethod]
        [DataRow("fish 0 0.0.0 3.5.12 2 -1.9300.9301")]
        [DataRow("fish 2")]
        public void TheFishPacketReadsBackFromTheWire(string wire)
        {
            Assert.AreEqual(wire, Serializer.Serialize(Deserializer.Deserialize(wire)));
        }
    }
}
