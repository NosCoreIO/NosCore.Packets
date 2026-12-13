//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Packets.ServerPackets.Chats;
using NosCore.Packets.ServerPackets.Inventory;
using System;
using System.Linq;
using System.Threading;

namespace NosCore.Packets.Tests
{
    [TestClass]
    public class NestingDepthTests
    {
        private static readonly Deserializer Deserializer = new(PacketCorpus.SerializableTypes.ToList());

        [TestMethod]
        public void APacketChainedThousandsOfTimesIsRefusedWithoutExhaustingTheStack()
        {
            var line = string.Concat(Enumerable.Repeat("sayitemt 1 1 1 1 1 a ", 5000)) + "a";
            Exception? thrown = null;
            // A smaller stack than the thread pool's, so a reader that recursed once per link would fail here first.
            var reader = new Thread(() =>
            {
                try
                {
                    Deserializer.Deserialize(line);
                }
                catch (Exception ex)
                {
                    thrown = ex;
                }
            }, 1024 * 1024);

            reader.Start();
            reader.Join();

            Assert.IsInstanceOfType<ArgumentException>(thrown);
            Assert.AreEqual(line, thrown.Data["Packet"]);
        }

        [TestMethod]
        public void APacketCarryingAnotherIsStillRead()
        {
            var packet = (SayItemtPacket)Deserializer.Deserialize("sayitemt 1 1000005 17 1 4777 Anonymous {%s}|WTS e_info 0 4777 3 0 0 90 1309 1451 829 20 325 0 100 0 8628 0 0 0 0 0");

            Assert.IsNotNull(packet.ItemInfo);
        }

        [TestMethod]
        public void ADepthReachedByOneLineDoesNotCarryOverToTheNext()
        {
            var chained = string.Concat(Enumerable.Repeat("sayitemt 1 1 1 1 1 a ", 50)) + "a";
            Assert.ThrowsExactly<ArgumentException>(() => Deserializer.Deserialize(chained));

            Assert.IsInstanceOfType<SayItemtPacket>(Deserializer.Deserialize("sayitemt 1 1 1 1 1 a sayitemt 1 1 1 1 1 a"));
        }
    }
}
