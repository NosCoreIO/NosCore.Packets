//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Packets.Interfaces;
using NosCore.Packets.ServerPackets.Visibility;

namespace NosCore.Packets.Tests
{
    [TestClass]
    public class ReleaseBatchPacketTests
    {
        [TestMethod]
        public void ArgumentsAddedPastTheSizeAreKept()
        {
            var arguments = new Game18NArguments(1) { 7, "Bob" };

            CollectionAssert.AreEqual(new object[] { 7, "Bob" }, arguments.ToArray());
        }

        [TestMethod]
        public void MissingArgumentsArePaddedWithZero()
        {
            var arguments = new Game18NArguments(3) { 7 };

            var enumerated = new System.Collections.Generic.List<object>();
            foreach (var argument in arguments)
            {
                enumerated.Add(argument);
            }

            CollectionAssert.AreEqual(new object[] { 7, 0, 0 }, enumerated);
        }

        [TestMethod]
        public void ClientReinviteIsReadBack()
        {
            var deserializer = new Deserializer(new[] { typeof(ClientPackets.Event.ReinvitePacket) });

            var packet = (ClientPackets.Event.ReinvitePacket)deserializer.Deserialize("reinvite 0");

            Assert.AreEqual(0, packet.Type);
        }

        [TestMethod]
        public void ServerReinviteCarriesItsType()
        {
            ISerializer serializer = new Serializer(new[] { typeof(ServerPackets.Event.ReinvitePacket) });

            Assert.AreEqual("reinvite 0", serializer.Serialize(new ServerPackets.Event.ReinvitePacket()));
        }

        [TestMethod]
        public void RaidTargetFlagIsTheLastNonPlayerField()
        {
            var property = typeof(InNonPlayerSubPacket).GetProperty(nameof(InNonPlayerSubPacket.IsRaidTarget)).NotNull();
            var index = property.GetCustomAttributes(typeof(Attributes.PacketIndexAttribute), false)
                .Cast<Attributes.PacketIndexAttribute>().Single().Index;

            Assert.AreEqual(24, index);
        }
    }
}
