//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Packets.ClientPackets.Miniland;
using NosCore.Packets.Enumerations;
using NosCore.Packets.ServerPackets.Miniland;

namespace NosCore.Packets.Tests
{
    [TestClass]
    public class MinilandWireTests
    {
        private static readonly Serializer Serializer = new(new[] { typeof(MlinfoPacket), typeof(MlobjPacket) });

        private static readonly Deserializer Deserializer = new(new[] { typeof(MLEditPacket) });

        [TestMethod]
        public void LeavingInstallModeIsAValidEdit()
        {
            var packet = (MLEditPacket)Deserializer.Deserialize("mledit 0");
            Assert.AreEqual(MinilandEditType.EndInstall, packet.Type);
            Assert.IsNull(packet.State);
            Assert.IsNull(packet.Introduction);
        }

        [TestMethod]
        public void MlinfoCarriesItsConstantFields()
        {
            Assert.AreEqual("mlinfo 3800 2000 100 0 3 10 0 3800 338",
                Serializer.Serialize(new MlinfoPacket { MinilandPoint = 2000, VisitCount = 3 }));
        }

        [TestMethod]
        public void MlobjPutsTheDurabilityBeforeTheMinilandValue()
        {
            Assert.AreEqual("mlobj 1 0 18 19 2 2 500 100 0 0", Serializer.Serialize(new MlobjPacket
            {
                InUse = true,
                Slot = 0,
                MlobjSubPacket = new MlobjSubPacket { MapX = 18, MapY = 19, Width = 2, Height = 2, DurabilityPoint = 500 }
            }));
        }

        [TestMethod]
        public void MlobjEndsWithTheSwitchAndWhetherTheObjectIsInUse()
        {
            Assert.AreEqual("mlobj 1 0 31 3 4 2 0 100 1 0", Serializer.Serialize(new MlobjPacket
            {
                InUse = true,
                MlobjSubPacket = new MlobjSubPacket { MapX = 31, MapY = 3, Width = 4, Height = 2, IsSwitchedOn = true }
            }));
            Assert.AreEqual("mlobj 1 0 31 3 4 2 0 100 0 1", Serializer.Serialize(new MlobjPacket
            {
                InUse = true,
                MlobjSubPacket = new MlobjSubPacket { MapX = 31, MapY = 3, Width = 4, Height = 2, IsInUse = true }
            }));
        }
    }
}
