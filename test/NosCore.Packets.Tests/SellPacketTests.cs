//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Packets.ClientPackets.Shops;
using NosCore.Shared.Enumerations;

namespace NosCore.Packets.Tests
{
    [TestClass]
    public class SellPacketTests
    {
        private static readonly Deserializer Deserializer = new(new[] { typeof(SellPacket) });

        [TestMethod]
        public void AnItemSoldToAnNpcAboveIdTwoHundredFiftyFiveIsRead()
        {
            var read = (SellPacket)Deserializer.Deserialize("sell 2 990302 1 0 10 0");

            Assert.AreEqual(VisualType.Npc, read.VisualType);
            Assert.AreEqual(990302, read.VisualId);
            Assert.AreEqual(1, read.Data);
            Assert.AreEqual((byte)0, read.Slot);
            Assert.AreEqual((short)10, read.Amount);
        }

        [TestMethod]
        public void ASkillDeletedAtATeacherHasNoSlotOrAmount()
        {
            var read = (SellPacket)Deserializer.Deserialize("sell 2 1897 220");

            Assert.AreEqual(VisualType.Npc, read.VisualType);
            Assert.AreEqual(1897, read.VisualId);
            Assert.AreEqual(220, read.Data);
            Assert.IsNull(read.Slot);
            Assert.IsNull(read.Amount);
        }
    }
}
