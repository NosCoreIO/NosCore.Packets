//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Packets.ClientPackets.Bazaar;
using NosCore.Packets.Enumerations;
using NosCore.Packets.Interfaces;
using NosCore.Packets.ServerPackets.Battle;
using NosCore.Packets.ServerPackets.Entities;
using NosCore.Packets.ServerPackets.Event;
using NosCore.Packets.ServerPackets.Mates;
using NosCore.Packets.ServerPackets.Miniland;
using NosCore.Shared.Enumerations;

namespace NosCore.Packets.Tests
{
    [TestClass]
    public class TraceShapeBatchTests
    {
        private static readonly System.Type[] Types =
        [
            typeof(EventbPacket), typeof(RaidbfPacket), typeof(PsrPacket), typeof(PSkiPacket), typeof(MlvisitPacket),
            typeof(RvmPacket), typeof(CModPacket), typeof(RaidfPacket), typeof(ServerRlPacket), typeof(ServerRlSubPacket)
        ];

        private static readonly ISerializer Serializer = new Serializer(Types);
        private static readonly IDeserializer Deserializer = new Deserializer(Types);

        [TestMethod]
        public void TheEventBonusLineHasTwentyNineFields()
        {
            var line = "evtb 0 0 0 0 0 0 1 2 1 1 0 0 0 0 0 0 0 0 0 0 0 2 0 0 1 0 3 50 0";

            var packet = (EventbPacket)Deserializer.Deserialize(line);

            Assert.AreEqual(50, packet.Unknown27);
            Assert.AreEqual(line, Serializer.Serialize(packet));
        }

        [TestMethod]
        public void AMemberOutOfTheRaidHasItsOwnBanner()
        {
            var packet = (RaidbfPacket)Deserializer.Deserialize("raidbf 0 4 25");

            Assert.AreEqual(RaidBannerType.MemberOut, packet.Type);
        }

        [TestMethod]
        public void APartnerSkillGaugeFollowsTheMinusTen()
        {
            var packet = (PsrPacket)Deserializer.Deserialize("psr -10 1 220 98");

            Assert.AreEqual(-10, packet.Type);
            Assert.AreEqual((byte)1, packet.SkillSlot);
            Assert.AreEqual((short)220, packet.Maximum);
            Assert.AreEqual((short)98, packet.Value);
            Assert.AreEqual("psr 1", Serializer.Serialize(new PsrPacket { Type = 1 }));
        }

        [TestMethod]
        public void APartnerWithOneSkillListsItAlone()
        {
            var packet = (PSkiPacket)Deserializer.Deserialize("pski 1446");

            Assert.AreEqual(1446, packet.FirstSkill);
            Assert.IsNull(packet.SecondSkill);
            Assert.AreEqual("pski 1446", Serializer.Serialize(packet));
        }

        [TestMethod]
        public void AMinilandVisitorIsToldItsVisits()
        {
            Assert.AreEqual("mlvisit 31 1 10", Serializer.Serialize(new MlvisitPacket { TotalVisits = 31, DailyVisits = 1, Unknown = 10 }));
        }

        [TestMethod]
        public void WindPressureIsSwitchedOnAndOff()
        {
            var packet = (RvmPacket)Deserializer.Deserialize("rv_m 12345 1 1");

            Assert.AreEqual(12345, packet.VisualId);
            Assert.AreEqual(VisualType.Player, packet.VisualType);
            Assert.IsTrue(packet.IsOn);
            Assert.AreEqual("rv_m 12345 1 0", Serializer.Serialize(new RvmPacket { VisualId = 12345, VisualType = VisualType.Player }));
        }

        [TestMethod]
        public void APriceChangeReadsTheListingAfterTheTwoLeadingFields()
        {
            var packet = (CModPacket)Deserializer.Deserialize("c_mod 0 1 2 1012 1 5000000");

            Assert.AreEqual(2, packet.BazaarId);
            Assert.AreEqual((short)1012, packet.VNum);
            Assert.AreEqual((short)1, packet.Amount);
            Assert.AreEqual(5000000, packet.NewPrice);
        }

        [TestMethod]
        public void AClearedRaidLeaderIsMinusOneAndTheInsideStateHasNoValue()
        {
            Assert.AreEqual("raidf 2 -1", Serializer.Serialize(new RaidfPacket { Type = 2, Value = null }));
            Assert.AreEqual("raidf 2 42", Serializer.Serialize(new RaidfPacket { Type = 2, Value = 42 }));
            Assert.AreEqual("raidf 4", Serializer.Serialize(new RaidfPacket { Type = 4 }));
        }

        [TestMethod]
        public void AnAccessoryThatNeverExpiresSendsMinusOneForItsRemainingHours()
        {
            var serializer = new Serializer([typeof(NosCore.Packets.ServerPackets.Inventory.EInfoAccessoryPacket)]);

            var never = serializer.Serialize(new NosCore.Packets.ServerPackets.Inventory.EInfoAccessoryPacket()).Split(' ');
            var timed = serializer.Serialize(new NosCore.Packets.ServerPackets.Inventory.EInfoAccessoryPacket { RemainingHours = 30 }).Split(' ');

            Assert.AreEqual("-1", never[^1]);
            Assert.AreEqual("30", timed[^1]);
        }

        [TestMethod]
        public void AnEmptyRaidListEndsAtItsMode()
        {
            Assert.AreEqual("rl 2", Serializer.Serialize(new ServerRlPacket { Mode = 2, Teams = [] }));
            Assert.AreEqual("rl 2", Serializer.Serialize(new ServerRlPacket { Mode = 2 }));
        }
    }
}
