//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Packets.ClientPackets.Chat;
using NosCore.Packets.ClientPackets.Event;
using NosCore.Packets.ClientPackets.Inventory;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.Tests
{
    // Lines as the client builds them for the team window, the speech bubble, the partner card and the raid call.
    [TestClass]
    public class ClientActionPacketTests
    {
        private static readonly Deserializer Deserializer = new(new[]
        {
            typeof(FbPacket), typeof(ClientBubbleEndPacket), typeof(WearPcPacket), typeof(RlPacket)
        });

        private static readonly Serializer Serializer = new(new[] { typeof(RlPacket) });

        [TestMethod]
        public void LeavingTheTeamWindowIsRead()
        {
            var packet = (FbPacket)Deserializer.Deserialize("fb 2 1");

            Assert.AreEqual(FbRequestType.Leave, packet.Type);
        }

        [TestMethod]
        public void LeavingAnEnteredBattleIsReadWithoutArgument()
        {
            var packet = (FbPacket)Deserializer.Deserialize("fb 7");

            Assert.AreEqual(FbRequestType.LeaveBattle, packet.Type);
            Assert.IsNull(packet.CharacterId);
        }

        [TestMethod]
        public void TheEndOfTheOwnBubbleIsRead()
        {
            Assert.IsInstanceOfType(Deserializer.Deserialize("csp_e"), typeof(ClientBubbleEndPacket));
        }

        [TestMethod]
        public void APartnerCardDroppedOnAPartnerIsRead()
        {
            var packet = (WearPcPacket)Deserializer.Deserialize("wear_pc 3 2");

            Assert.AreEqual((byte)3, packet.InventorySlot);
            Assert.AreEqual((byte)2, packet.PartnerSlot);
        }

        [TestMethod]
        public void TheBareRaidCallAnswerIsRead()
        {
            var packet = (RlPacket)Deserializer.Deserialize("rl");

            Assert.IsNull(packet.Type);
            Assert.IsNull(packet.CharacterName);
        }

        [TestMethod]
        public void AnEmptyRaidCallAnswerIsWrittenBare()
        {
            Assert.AreEqual("rl", Serializer.Serialize(new RlPacket()));
        }
    }
}
