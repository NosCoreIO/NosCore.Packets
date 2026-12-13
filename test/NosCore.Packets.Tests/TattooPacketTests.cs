//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Packets.ClientPackets.Player;
using NosCore.Packets.Enumerations;
using NosCore.Packets.ServerPackets.Player;
using NosCore.Packets.ServerPackets.UI;

namespace NosCore.Packets.Tests
{
    [TestClass]
    public class TattooPacketTests
    {
        private static readonly Deserializer Deserializer = new(new[] { typeof(UpgradePacket), typeof(SkiPacket), typeof(SkiSubPacket) });
        private static readonly Serializer Serializer = new(new[] { typeof(SkiPacket) });

        [TestMethod]
        public void ApplyingATattooNamesThePatternsPocketAndSlot()
        {
            var packet = (UpgradePacket)Deserializer.Deserialize("up_gr 81 1 3 1");

            Assert.AreEqual(UpgradePacketType.ApplyTattoo, packet.UpgradeType);
            Assert.AreEqual(PocketType.Main, packet.InventoryType);
            Assert.AreEqual((short)3, packet.Slot);
        }

        [TestMethod]
        public void UpgradingATattooNamesItsSkill()
        {
            var packet = (UpgradePacket)Deserializer.Deserialize("up_gr 82 1 671");

            Assert.AreEqual(UpgradePacketType.UpgradeTattoo, packet.UpgradeType);
            Assert.AreEqual((PocketType)1, packet.InventoryType);
            Assert.AreEqual((short)671, packet.Slot);
        }

        [TestMethod]
        public void RemovingATattooNamesItsSkill()
        {
            var packet = (UpgradePacket)Deserializer.Deserialize("up_gr 82 2 709");

            Assert.AreEqual((PocketType)2, packet.InventoryType);
            Assert.AreEqual((short)709, packet.Slot);
        }

        [TestMethod]
        public void TheTattooWindowsCanBeOpened()
        {
            foreach (var window in new[] { WindowType.ApplyTattoo, WindowType.UpgradeTattoo, WindowType.UpgradeTattooProtected })
            {
                Assert.IsTrue(new WopenPacket { Type = window }.IsValid);
            }
        }

        [TestMethod]
        public void AProtectedTattooUpgradeNamesItsSkill()
        {
            var packet = (UpgradePacket)Deserializer.Deserialize("up_gr 85 3 671");

            Assert.AreEqual(UpgradePacketType.UpgradeTattooProtected, packet.UpgradeType);
            Assert.AreEqual((short)671, packet.Slot);
        }

        [TestMethod]
        public void OnlyAnUpgradedTattooCarriesItsLevel()
        {
            var ski = new SkiPacket
            {
                PrimarySkillVnum = 200,
                SecondarySkillVnum = 201,
                Skills = [new() { SkillVnum = 200 }, new() { SkillVnum = 671, Level = 3 }]
            };

            Assert.AreEqual("ski 0 200 201 200 671|3", Serializer.Serialize(ski));
            var read = (SkiPacket)Deserializer.Deserialize("ski 0 200 201 200 671|3");
            Assert.AreEqual((short)671, read.Skills?[1]?.SkillVnum);
            Assert.AreEqual((byte)3, read.Skills?[1]?.Level);
            Assert.IsNull(read.Skills?[0]?.Level);
        }
    }
}
