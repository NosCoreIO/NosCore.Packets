//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Packets.ServerPackets.Families;

namespace NosCore.Packets.Tests
{
    [TestClass]
    public class FamilyMemberUpdatePacketTests
    {
        private static readonly Serializer Serializer = new(new[]
        {
            typeof(GconPacket),
            typeof(GconSubPacket),
            typeof(GlvPacket),
            typeof(GlvSubPacket),
        });

        [TestMethod]
        public void TheConnectionUpdateListsMemberAndOnlineMark()
        {
            var packet = Serializer.Serialize(new GconPacket
            {
                Members = new List<GconSubPacket?>
                {
                    new() { CharacterId = 12, IsConnected = true },
                    new() { CharacterId = 34, IsConnected = false }
                }
            });

            Assert.AreEqual("gcon 12|1 34|0", packet);
        }

        [TestMethod]
        public void TheLevelUpdateListsMemberLevelAndChampionLevel()
        {
            var packet = Serializer.Serialize(new GlvPacket
            {
                Members = new List<GlvSubPacket?> { new() { CharacterId = 12, Level = 85, HeroLevel = 30 } }
            });

            Assert.AreEqual("glv 12|85|30", packet);
        }
    }
}
