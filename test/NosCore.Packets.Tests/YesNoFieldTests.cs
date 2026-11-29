//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Packets.Enumerations;
using NosCore.Packets.ServerPackets.CharacterSelectionScreen;
using NosCore.Packets.ServerPackets.Quest;
using NosCore.Packets.ServerPackets.TimeSpaces;

namespace NosCore.Packets.Tests
{
    [TestClass]
    public class YesNoFieldTests
    {
        private static readonly Serializer Serializer = new(new[] { typeof(RsfnPacket), typeof(ClistStartPacket), typeof(QstiPacket) });
        private static readonly Deserializer Deserializer = new(new[] { typeof(RsfnPacket), typeof(ClistStartPacket) });

        [TestMethod]
        public void AnUnvisitedRoomIsWrittenAsOne()
        {
            Assert.AreEqual("rsfn 2 9 1", Serializer.Serialize(new RsfnPacket { MapIndexX = 2, MapIndexY = 9, IsUnvisited = true }));
            Assert.AreEqual("rsfn 2 9 0", Serializer.Serialize(new RsfnPacket { MapIndexX = 2, MapIndexY = 9, IsUnvisited = false }));
        }

        [TestMethod]
        public void AVisitedRoomReadsBackAsVisited()
        {
            var packet = (RsfnPacket)Deserializer.Deserialize("rsfn 3 4 0");
            Assert.IsFalse(packet.IsUnvisited);
            Assert.IsTrue(((RsfnPacket)Deserializer.Deserialize("rsfn 3 4 1")).IsUnvisited);
        }

        [TestMethod]
        public void EveryClassAvailableIsWrittenAsOne()
        {
            Assert.AreEqual("clist_start 1", Serializer.Serialize(new ClistStartPacket { AllClassesAvailable = true }));
            Assert.AreEqual("clist_start 0", Serializer.Serialize(new ClistStartPacket { AllClassesAvailable = false }));
            Assert.IsTrue(((ClistStartPacket)Deserializer.Deserialize("clist_start 1")).AllClassesAvailable);
        }

        [TestMethod]
        public void ACompletedQuestIsWrittenWithOneAfterItsFirstObjective()
        {
            Assert.AreEqual("qsti 1.1500.1500.1.5.5.1.0.0.0.0.0.0.0.0.0", Serializer.Serialize(new QstiPacket(new QuestSubPacket
            {
                QuestSlot = 1,
                QuestId = 1500,
                QuestLineId = 1500,
                QuestType = QuestType.Hunt,
                Objective1Current = 5,
                Objective1Required = 5,
                ObjectivesCompleted = true,
            })));
        }
    }
}
