//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System.Linq;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Packets.Attributes;
using NosCore.Packets.ClientPackets.Bank;
using NosCore.Packets.ClientPackets.Event;
using NosCore.Packets.ClientPackets.Families;
using NosCore.Packets.ClientPackets.Groups;
using NosCore.Packets.ClientPackets.Miniland;
using NosCore.Packets.ClientPackets.Quest;
using NosCore.Packets.ClientPackets.Relations;
using NosCore.Packets.Enumerations;
using NosCore.Packets.ServerPackets.Groups;

namespace NosCore.Packets.Tests
{
    [TestClass]
    public class SendingRuleTests
    {
        [TestMethod]
        public void OnlyTheDeathScreenPacketsAreAcceptedWhileDead()
        {
            var headers = PacketCorpus.PacketTypes
                .Select(t => t.GetCustomAttribute<PacketHeaderAttribute>().NotNull())
                .Where(h => h.Scopes.HasFlag(Scope.WhileDead))
                .Select(h => h.Identification)
                .OrderBy(h => h, System.StringComparer.Ordinal)
                .ToArray();

            CollectionAssert.AreEqual(new[]
            {
                "/", "0", ":", ";", "bldel", "blins", "btk", "c_close", "eqinfo", "fdel", "fins", "fopt", "game_start",
                "hero", "ncif", "npinfo", "pjoin", "pleave", "pulse", "qset", "req_info", "revival", "rxit", "say", "script", "snap"
            }, headers);
        }

        [TestMethod]
        [DataRow(typeof(FinsPacket))]
        [DataRow(typeof(PjoinPacket))]
        [DataRow(typeof(PleavePacket))]
        [DataRow(typeof(JoinFamilyPacket))]
        [DataRow(typeof(MJoinPacket))]
        [DataRow(typeof(GboxPacket))]
        [DataRow(typeof(ScriptClientPacket))]
        public void APacketTheServerAnswersWhileTradingIsAccepted(System.Type packet)
        {
            var header = packet.GetCustomAttribute<PacketHeaderAttribute>().NotNull();
            Assert.IsTrue(header.Scopes.HasFlag(Scope.InTrade));
        }

        [TestMethod]
        public void RevivingIsRefusedWhileAlive()
        {
            var refusal = typeof(RevivalPacket).GetCustomAttribute<RefusedWhileAttribute>().NotNull();
            Assert.AreEqual(SenderState.Alive, refusal.States);
            Assert.IsNull(refusal.Message);
        }

        [TestMethod]
        public void ACodeWithNoNameMakesThePacketInvalid()
        {
            var packet = (RevivalPacket)new Deserializer(new[] { typeof(RevivalPacket) }).Deserialize("revival 3");
            Assert.IsFalse(packet.IsValid);
        }
    }
}
