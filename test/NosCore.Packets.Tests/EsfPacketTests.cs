//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Packets.Enumerations;
using NosCore.Packets.ServerPackets.Event;

namespace NosCore.Packets.Tests
{
    [TestClass]
    public class EsfPacketTests
    {
        private static readonly Serializer Serializer = new(new[] { typeof(EsfPacket) });

        private static readonly Deserializer Deserializer = new(new[] { typeof(EsfPacket) });

        [TestMethod]
        [DataRow("esf 0", EsfEventType.RainbowBattle)]
        [DataRow("esf 1", EsfEventType.SheepFarm)]
        [DataRow("esf 2", EsfEventType.DodgeMeteor)]
        [DataRow("esf 3", EsfEventType.BushiKingDefence)]
        [DataRow("esf 4", EsfEventType.AsgobasInstantCombat)]
        public void TheClosedSignUpRoundTrips(string line, EsfEventType eventType)
        {
            var packet = (EsfPacket)Deserializer.Deserialize(line);

            Assert.AreEqual(eventType, packet.Event);
            Assert.AreEqual(line, Serializer.Serialize(packet));
        }
    }
}
