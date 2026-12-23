//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Packets.Enumerations;
using NosCore.Packets.Interfaces;
using NosCore.Packets.ServerPackets.Battle;
using NosCore.Packets.ServerPackets.Event;
using NosCore.Packets.ServerPackets.Inventory;
using NosCore.Packets.ServerPackets.Visibility;
using NosCore.Shared.Enumerations;

namespace NosCore.Packets.Tests
{
    [TestClass]
    public class ClientHandlerShapePacketTests
    {
        private static T RoundTrip<T>(string line) where T : PacketBase
        {
            var types = new[] { typeof(T), typeof(UpgradeRareSubPacket), typeof(ServerRlSubPacket), typeof(InCharacterSubPacket), typeof(InAliveSubPacket), typeof(InEquipmentSubPacket), typeof(FamilySubPacket), typeof(RbrSubPacketBasicInfo), typeof(RbrSubPacketMinMaxLevel), typeof(RbrSubPacketItem), typeof(Rbr2SubPacketRecord), typeof(Rbr2SubPacketMonster) };
            var deserializer = new Deserializer(types);
            ISerializer serializer = new Serializer(types);
            var packet = (T)deserializer.Deserialize(line);
            Assert.AreEqual(line, serializer.Serialize(packet));
            return packet;
        }

        [TestMethod]
        public void EqupCarriesTheWeaponAndArmourUpgradeRare()
        {
            var packet = RoundTrip<EqupPacket>("equp 96 86");

            Assert.AreEqual(9, packet.WeaponUpgradeRareSubPacket.NotNull().Upgrade);
            Assert.AreEqual(6, packet.WeaponUpgradeRareSubPacket.Rare);
            Assert.AreEqual(8, packet.ArmorUpgradeRareSubPacket.NotNull().Upgrade);
            Assert.AreEqual(6, packet.ArmorUpgradeRareSubPacket.Rare);
        }

        [TestMethod]
        public void Rbr2DescribesASpireFloorAndItsMonsters()
        {
            var packet = RoundTrip<Rbr2Packet>("rbr2 812.0.0 1 0 88.99 1 2481.1 -1.0 -1.0 -1.0 -1.0 -1.0 -1.0 -1.0 -1.0 -1.0 45480.Tester 0 0 3029.90 3030.92");

            Assert.AreEqual((short)812, packet.TsBasicInfo.NotNull().TsId);
            Assert.IsTrue(packet.IsOpen);
            Assert.AreEqual(45480, packet.Record.NotNull().Score);
            Assert.AreEqual("Tester", packet.Record.Nickname);
            CollectionAssert.AreEqual(new[] { ((short)3029, (short)90), ((short)3030, (short)92) },
                packet.Monsters.NotNull().Select(m => (m.MonsterVNum, m.Level)).ToArray());
        }

        [TestMethod]
        public void Rbr2OfAClosedFloorListsNoMonster()
        {
            var packet = RoundTrip<Rbr2Packet>("rbr2 813.0.0 0 0 88.99 1 -1.0 -1.0 -1.0 -1.0 -1.0 -1.0 -1.0 -1.0 -1.0 -1.0 0 0 0");

            Assert.IsFalse(packet.IsOpen);
            Assert.IsNull(packet.Monsters);
        }

        [TestMethod]
        [DataRow(KeyBind.CtrlA)]
        [DataRow(KeyBind.SecondOffer)]
        [DataRow(KeyBind.ThirdOffer)]
        public void ASkillCanOfferThreeOthersAtOnce(KeyBind place)
        {
            Assert.IsTrue(new MslotPacket { SkillCastId = 11, KeyId = place }.IsValid);
        }

        [TestMethod]
        public void ActNamesTheEntityAndItsAnimation()
        {
            var packet = RoundTrip<ActPacket>("act 3 2895 22");

            Assert.AreEqual(VisualType.Monster, packet.VisualType);
            Assert.AreEqual(2895, packet.VisualId);
            Assert.AreEqual(22, packet.Animation);
        }

        [TestMethod]
        public void HawkSNamesTheMarkedEntity()
        {
            var packet = RoundTrip<HawkSPacket>("hawk_s 3 2895");

            Assert.AreEqual(VisualType.Monster, packet.VisualType);
            Assert.AreEqual(2895, packet.VisualId);
        }

        [TestMethod]
        public void BfdCarriesARangeBonusAndWhetherItIsActive()
        {
            var packet = RoundTrip<BfdPacket>("bf_d 3 1");

            Assert.AreEqual(3, packet.RangeBonus);
            Assert.IsTrue(packet.IsActive);
            Assert.IsFalse(RoundTrip<BfdPacket>("bf_d 0 0").IsActive);
        }

        [TestMethod]
        public void APlayerAppearsWithTheAnimationTheTraceCarries()
        {
            var packet = RoundTrip<InPacket>("in 1 Anonymous - 1000001 104 217 2 0 1 1 4 2 428.170.143.79.227.279.4441.4260.-1.-1.8696 100 100 14 -1 4 2 0 6 0 4 2 2 -1 - 11 0 4 0 10 37 0 0|0|0 0 0 100 0 0");

            Assert.AreEqual(14, packet.InCharacterSubPacket.NotNull().Animation);
            Assert.IsFalse(packet.InCharacterSubPacket.IsSitting);
        }

        [TestMethod]
        public void SittingIsAnimationOne()
        {
            Assert.AreEqual(1, new InCharacterSubPacket { IsSitting = true }.Animation);
        }

        [TestMethod]
        public void ARaidBoardEntryKeepsItsEleventhField()
        {
            var packet = RoundTrip<ServerRlPacket>("rl 0 1.80.-10.Anonymous.90.0.1.0.3.5.7");

            Assert.AreEqual(7, packet.Teams.NotNull()[0].NotNull().Unknown);
        }
    }
}
