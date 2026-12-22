//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Packets.ClientPackets.SheepFarm;
using NosCore.Packets.ClientPackets.UI;
using NosCore.Packets.Enumerations;
using NosCore.Packets.ServerPackets.SheepFarm;
using NosCore.Shared.Enumerations;

namespace NosCore.Packets.Tests
{
    [TestClass]
    public class SheepFarmPacketTests
    {
        private static readonly Serializer Serializer = new(new[] { typeof(SrlstPacket), typeof(ShOpenPacket), typeof(ShClosePacket) });

        private static readonly Deserializer Deserializer = new(new[] { typeof(ShPacket), typeof(GuriPacket) });

        [TestMethod]
        public void AScoreLineCarriesANegativeScore()
        {
            var line = Serializer.Serialize(new SrlstPacket
            {
                Type = SrlstType.Score, CharacterId = 12, Name = "Shepherd", Score = -3, Sheep = 2, Kills = 1
            });

            Assert.AreEqual("srlst 2 12 Shepherd -3 2 1", line);
        }

        [TestMethod]
        public void AnOpeningLineHasOnlyItsType()
        {
            Assert.AreEqual("srlst 0", Serializer.Serialize(new SrlstPacket { Type = SrlstType.Open }));
        }

        [TestMethod]
        public void TheCatchButtonLinesHaveNoField()
        {
            Assert.AreEqual("sh_o", Serializer.Serialize(new ShOpenPacket()));
            Assert.AreEqual("sh_c", Serializer.Serialize(new ShClosePacket()));
        }

        [TestMethod]
        [DataRow("sh 3 2045", VisualType.Monster, 2045L)]
        [DataRow("sh 1 7", VisualType.Player, 7L)]
        public void ACatchNamesItsTarget(string line, VisualType visualType, long id)
        {
            var packet = (ShPacket)Deserializer.Deserialize(line);

            Assert.AreEqual(visualType, packet.TargetVisualType);
            Assert.AreEqual(id, packet.TargetId);
        }

        [TestMethod]
        public void TheSignUpAnswerIsRead()
        {
            var packet = (GuriPacket)Deserializer.Deserialize("guri 514");

            Assert.AreEqual(GuriPacketType.SheepFarmJoin, packet.Type);
        }
    }
}
