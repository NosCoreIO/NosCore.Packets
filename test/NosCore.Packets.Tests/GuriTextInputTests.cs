//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Packets.ClientPackets.UI;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.Tests
{
    [TestClass]
    public class GuriTextInputTests
    {
        private static readonly Serializer Serializer = new(new[] { typeof(GuriPacket) });
        private static readonly Deserializer Deserializer = new(new[] { typeof(GuriPacket) });

        [TestMethod]
        public void ASpeakerMessageShowingAnItemNamesItsPocketAndSlot()
        {
            var packet = (GuriPacket)Deserializer.Deserialize("guri 10 3 4 999 2 7 WTS {%s} cheap");

            Assert.AreEqual(PocketType.Etc, packet.LinkedItemPocket);
            Assert.AreEqual((short)7, packet.LinkedItemSlot);
            Assert.AreEqual("WTS {%s} cheap", packet.Value);
        }

        [TestMethod]
        public void APlainSpeakerMessageIsAllText()
        {
            var packet = (GuriPacket)Deserializer.Deserialize("guri 10 3 4 0 2 7 hello");

            Assert.IsNull(packet.LinkedItemPocket);
            Assert.IsNull(packet.LinkedItemSlot);
            Assert.AreEqual("2 7 hello", packet.Value);
        }

        [TestMethod]
        public void AnotherTextInputOn999KeepsItsValue()
        {
            var packet = (GuriPacket)Deserializer.Deserialize("guri 10 2 4 999 Rex");

            Assert.IsNull(packet.LinkedItemPocket);
            Assert.AreEqual("Rex", packet.Value);
        }

        [TestMethod]
        public void APetNamedOnTransport999KeepsItsName()
        {
            var packet = (GuriPacket)Deserializer.Deserialize("guri 4 1 0 999 Rex");

            Assert.IsNull(packet.LinkedItemSlot);
            Assert.AreEqual("Rex", packet.Value);
        }

        [TestMethod]
        [DataRow("guri 10 3 4 999 2 7 WTS {%s} cheap")]
        [DataRow("guri 10 3 4 0 hello world")]
        [DataRow("guri 4 1 0 999 Rex")]
        [DataRow("guri 10 2 4 999")]
        public void ATextInputReadsBackAsWritten(string line)
        {
            Assert.AreEqual(line, Serializer.Serialize(Deserializer.Deserialize(line)));
        }
    }
}
