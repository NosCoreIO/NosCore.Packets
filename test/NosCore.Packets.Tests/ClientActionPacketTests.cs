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
    // Lines as the client builds them for the team window, the speech bubble, the partner card and the raid team.
    [TestClass]
    public class ClientActionPacketTests
    {
        private static readonly Deserializer Deserializer = new(new[]
        {
            typeof(FbPacket), typeof(ClientBubbleEndPacket), typeof(WearPcPacket), typeof(RlPacket), typeof(RdPacket),
            typeof(MviexPacket), typeof(MviitorPacket), typeof(MvirtoiPacket), typeof(UseItemPacket)
        });

        private static readonly Serializer Serializer = new(new[] { typeof(RdPacket), typeof(RlPacket) });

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
        public void AMoveInsideTheRaidInventoryIsRead()
        {
            var packet = (MviexPacket)Deserializer.Deserialize("mviex 10 0 1 12");

            Assert.IsTrue(packet.IsValid);
            Assert.AreEqual(PocketType.Raid, packet.InventoryType);
            Assert.AreEqual((short)0, packet.Slot);
            Assert.AreEqual((short)1, packet.Amount);
            Assert.AreEqual((short)12, packet.DestinationSlot);
        }

        [TestMethod]
        public void PartOfAStackMovedIntoOrOutOfTheRaidInventoryIsRead()
        {
            var into = (MviitorPacket)Deserializer.Deserialize("mviitor 3 5 12");
            var outOf = (MvirtoiPacket)Deserializer.Deserialize("mvirtoi 12 5 3");

            Assert.AreEqual(((short)3, (short)5, (short)12), (into.Slot, into.Amount, into.DestinationSlot));
            Assert.AreEqual(((short)12, (short)5, (short)3), (outOf.Slot, outOf.Amount, outOf.DestinationSlot));
        }

        [TestMethod]
        public void AnItemUsedFromTheRaidInventoryIsValid()
        {
            var packet = (UseItemPacket)Deserializer.Deserialize("u_i 1 1 10 2 0 0");

            Assert.IsTrue(packet.IsValid);
            Assert.AreEqual(PocketType.Raid, packet.Type);
        }

        [TestMethod]
        public void ARaidCallAnswerIsReadAsItsRequest()
        {
            var packet = (RlPacket)Deserializer.Deserialize("rl 1 Tester");

            Assert.AreEqual(RlPacketType.WantToRegister, packet.Type);
            Assert.AreEqual("Tester", packet.CharacterName);
        }

        [TestMethod]
        public void ARaidTeamKickIsReadAsItsRequest()
        {
            var packet = (RdPacket)Deserializer.Deserialize("rd 3 42");

            Assert.AreEqual(RdPacketType.Kick, packet.Type);
            Assert.AreEqual(42L, packet.CharacterId);
        }

        [TestMethod]
        public void PickingATeamOnTheRaidBoardNamesItsLeader()
        {
            var packet = (RdPacket)Deserializer.Deserialize("rd 6 Tester");

            Assert.AreEqual(RdPacketType.ShowListedTeam, packet.Type);
            Assert.AreEqual("Tester", packet.LeaderName);
            Assert.AreEqual("rd 6 Tester", Serializer.Serialize(packet));
        }

        [TestMethod]
        public void AFieldThatDoesNotBelongToTheRequestIsNotWritten()
        {
            Assert.AreEqual("rd 6 Tester", Serializer.Serialize(new RdPacket
            {
                Type = RdPacketType.ShowListedTeam, CharacterId = 42, Parameter = 1, LeaderName = "Tester"
            }));
            Assert.AreEqual("rd 3 42 1", Serializer.Serialize(new RdPacket
            {
                Type = RdPacketType.Kick, CharacterId = 42, Parameter = 1, LeaderName = "Tester"
            }));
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
