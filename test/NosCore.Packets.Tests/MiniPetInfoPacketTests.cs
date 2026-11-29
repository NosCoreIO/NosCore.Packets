//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Packets.ServerPackets.Inventory;

namespace NosCore.Packets.Tests
{
    [TestClass]
    public class MiniPetInfoPacketTests
    {
        [TestMethod]
        public void AMiniPetInfoLineCarriesItsHoursLeftAfterItsLevel()
        {
            var serializer = new Serializer(new[] { typeof(EInfoAmuletPacket) });

            var line = serializer.Serialize(new EInfoAmuletPacket
            {
                ItemVNum = 8589,
                LevelMinimum = 1,
                RemainingHours = 168,
                Price = 500,
            });

            Assert.AreEqual("e_info 4 8589 1 168 0 0 500", line);
        }
    }
}
