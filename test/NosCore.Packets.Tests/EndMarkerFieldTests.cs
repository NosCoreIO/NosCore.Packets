//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Packets.Enumerations;
using NosCore.Packets.ServerPackets.Inventory;
using NosCore.Packets.ServerPackets.Login;

namespace NosCore.Packets.Tests
{
    [TestClass]
    public class EndMarkerFieldTests
    {
        private static readonly Serializer Serializer = new(new[] { typeof(SlInfoPacket), typeof(NsTestPacket), typeof(NsTeStSubPacket), typeof(WorldCharacterCount) });
        private static readonly Deserializer Deserializer = new(new[] { typeof(SlInfoPacket), typeof(NsTestPacket), typeof(NsTeStSubPacket), typeof(WorldCharacterCount) });

        [TestMethod]
        public void ASpecialistWithoutSkillsWritesMinusOneAndReadsBackNone()
        {
            var line = Serializer.Serialize(new SlInfoPacket { InventoryType = PocketType.Equipment, ItemVnum = 901 });
            Assert.AreEqual("-1", line.Split(' ')[21]);
            Assert.IsEmpty(((SlInfoPacket)Deserializer.Deserialize(line)).Skills);
        }

        [TestMethod]
        public void ASpecialistsSkillsAreJoinedWithDots()
        {
            var line = Serializer.Serialize(new SlInfoPacket { Skills = new List<short> { 890, 891 } });
            Assert.AreEqual("890.891", line.Split(' ')[21]);
            CollectionAssert.AreEqual(new List<short> { 890, 891 }, ((SlInfoPacket)Deserializer.Deserialize(line)).Skills);
        }

        [TestMethod]
        public void TheServerListEndsWithItsOwnClosingEntry()
        {
            var packet = new NsTestPacket
            {
                AccountName = "test",
                SessionId = 1,
                EndOfServerListCode = 4,
                SubPacket = new List<NsTeStSubPacket?>
                {
                    new() { Host = "127.0.0.1", Port = 4000, Color = 1, WorldCount = 0, WorldId = 1, Name = "S1" }
                }
            };
            var line = Serializer.Serialize(packet);
            StringAssert.EndsWith(line, " 1 127.0.0.1:4000:1:0.1.S1 -1:-1:-1:10000.10000.4");
            var read = (NsTestPacket)Deserializer.Deserialize(line);
            Assert.HasCount(1, read.SubPacket.NotNull());
            Assert.AreEqual("S1", read.SubPacket.NotNull()[0].NotNull().Name);
        }
    }
}
