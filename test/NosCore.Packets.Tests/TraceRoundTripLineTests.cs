//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;
using NosCore.Packets.Interfaces;
using NosCore.Packets.ServerPackets.Bazaar;
using NosCore.Packets.ServerPackets.Event;
using NosCore.Packets.ServerPackets.Groups;
using NosCore.Packets.ServerPackets.Inventory;
using NosCore.Packets.ServerPackets.Player;
using NosCore.Packets.ServerPackets.Quest;
using NosCore.Packets.ServerPackets.UI;
using NosCore.Packets.ServerPackets.Visibility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace NosCore.Packets.Tests
{
    // Server lines from the official EU traces of 2026-11-29 (and earlier ones) that read back differently from
    // how they were sent, read the way a client reads them and written back. Ids and names are replaced.
    [TestClass]
    public class TraceRoundTripLineTests
    {
        private static readonly ISerializer Serializer = new Serializer(PacketCorpus.SerializableTypes.ToList());

        private static readonly IDeserializer ClientSide = new Deserializer(PacketCorpus.SerializableTypes
            .Where(t => IsServerPacket(t) || !ServerHeaders.Contains(t.GetCustomAttribute<PacketHeaderAttribute>()?.Identification ?? string.Empty)));

        private static HashSet<string> ServerHeaders => PacketCorpus.PacketTypes.Where(IsServerPacket)
            .Select(t => t.GetCustomAttribute<PacketHeaderAttribute>().NotNull().Identification).ToHashSet();

        private static bool IsServerPacket(Type type) => type.Namespace?.Contains(".ServerPackets", StringComparison.Ordinal) == true;

        [TestMethod]
        [DataRow("umi 5061.157 5675.-1")]
        [DataRow("umi 5675.-1")]
        [DataRow("ftpt 7 12 101")]
        [DataRow("ftpt 7 0 101")]
        [DataRow("ftpt -1")]
        [DataRow("act6 2 0 68 0 0 0 100 1 3591 3600")]
        [DataRow("act6 2 0 100 1 3168 3600 100 1 2808 3600")]
        [DataRow("act6")]
        [DataRow("pinit 3 2|1000002|1|85|PetA|34|2105|0|0|0|0 1|1000003|2|76|PlayerB|34|0|1|11|0|0|0|0 1|1000001|3|90|PlayerA|34|0|3|19|1|0|0|0")]
        [DataRow("pinit 2 2|1000002|0|71|PetA|-1|2310|1|2123|0|0 1|1000001|1|27|PlayerA|8|1|3|0|0|0|0|0")]
        [DataRow("eff_s 3 2895 256 0")]
        [DataRow("eff_s 1 1000001 7688 0")]
        [DataRow("compl 1 1000001 9")]
        [DataRow("raid 0 1000001 1000002 1000003 1000004")]
        [DataRow("sinfo")]
        [DataRow("msg 0")]
        [DataRow("spk 1 1000001 3 PlayerA")]
        [DataRow("qt")]
        [DataRow("qr 8 914 1")]
        [DataRow("qr 7 1257 1 0 0 0 0 0 0 0 0 0 3249")]
        [DataRow("rc_scalc 1 80998 10 10 0 809980 1429")]
        [DataRow("rc_scalc 1 2000000 1 1 100000 2000000 1429")]
        [DataRow("cl 1000001 2 0")]
        [DataRow("e_info 10 2105 85 1 0 50 0 581 769 518 4 80 0 331 529 306 529 309 80 60 60 70 31811 12818 -1 PetA 0 0")]
        [DataRow("e_info 4 347 1 0 0 0 120 0")]
        [DataRow("sayitemt 1 1000001 17 1 -8910 PlayerA {%s} e_info 4 -8910 0 -1 0 0 0 2")]
        [DataRow("sayitemt 1 1000001 17 1 575 PlayerA {%s} e_info 9 575 74 7 500 7 1.11.7 1.23.7 2.28.8 2.26.7 3.12.14 3.29.12 4.30.8")]
        [DataRow("exc_list 1 1000001 0 0 0.0.152.0.0.0.0 1.0.74.0.0.0.0 2.0.115.-1.0.0.0 8.2.2003.20.0 9.2.2010.30.0")]
        [DataRow("dlgi2 #fins^-1^1000002 #fins^-99^1000002 243 1 PlayerB")]
        [DataRow("wopen  9 0 0 0")]
        [DataRow("wopen  27 0 0 0")]
        [DataRow("wopen  28 9 1361 0")]
        [DataRow("wopen 32 1 142")]
        [DataRow("m_list 2 1002 1003 1004 1006 1007 1009 1010 180 181 2127 2178 1242 1243 1244 2504 2505 5849 1014 -100")]
        [DataRow("m_list 2 2290 2288 2289 -200")]
        [DataRow("m_list 3 10 1011 40 2029 20 2097 20 2193 3 2195 3 0")]
        [DataRow("gbex  0 4397795 6 168000")]
        public void ATracedLineReadsBackUnchanged(string line)
        {
            var packet = ClientSide.Deserialize(line);

            Assert.IsNotInstanceOfType<UnresolvedPacket>(packet);
            Assert.AreEqual(line, Serializer.Serialize(packet));
        }

        [TestMethod]
        public void AFriendRequestAnswersMinusOneToAcceptAndMinusNinetyNineToRefuse()
        {
            var question = (Dlgi2Packet)ClientSide.Deserialize("dlgi2 #fins^-1^1000002 #fins^-99^1000002 243 1 PlayerB");

            Assert.AreEqual(FinsPacketType.Accepted, ((NosCore.Packets.ClientPackets.Relations.FinsPacket)question.YesPacket.NotNull()).Type);
            Assert.AreEqual(FinsPacketType.Rejected, ((NosCore.Packets.ClientPackets.Relations.FinsPacket)question.NoPacket.NotNull()).Type);
        }

        [TestMethod]
        public void TheFriendEntryOfThePlayerMenuAsksWithOne()
        {
            var ask = (NosCore.Packets.ClientPackets.Relations.FinsPacket)ClientSide.Deserialize("fins 1 1000002");

            Assert.AreEqual(FinsPacketType.Requested, ask.Type);
            Assert.AreEqual(1000002, ask.CharacterId);
            Assert.AreEqual("fins 1 1000002", Serializer.Serialize(ask));
        }

        [TestMethod]
        public void AWopenLineWithAnEmptyFirstFieldCarriesTheWindowSecond()
        {
            var production = (WopenExtendedPacket)ClientSide.Deserialize("wopen  27 0 0 0");
            var bazaar = (WopenPacket)ClientSide.Deserialize("wopen 32 1 142");

            Assert.AreEqual(WindowType.Production, production.Type);
            Assert.AreEqual(WindowType.NosBazaar, bazaar.Type);
        }

        [TestMethod]
        public void ABazaarWindowCarriesAThirtyDayMedal()
        {
            var bazaar = (WopenPacket)ClientSide.Deserialize("wopen 32 1 719");

            Assert.AreEqual(719, bazaar.Argument2);
        }

        [TestMethod]
        public void AGbexLineCarriesThePlayersGold()
        {
            var gbex = (NosCore.Packets.ServerPackets.Exchanges.GbexPacket)ClientSide.Deserialize("gbex  0 4397795 6 168000");

            Assert.AreEqual(4397795L, gbex.Gold);
        }

        [TestMethod]
        public void AnUmiLineListsEachItemWithItsTime()
        {
            var umi = (UmiPacket)ClientSide.Deserialize("umi 5061.157 5675.-1");

            CollectionAssert.AreEqual(new[] { (5061, 157), (5675, -1) },
                umi.Items.NotNull().Select(item => ((int)item.NotNull().ItemVNum, item.Time)).ToList());
        }

        [TestMethod]
        public void AnFtptLineCarriesTheGaugeOrHidesIt()
        {
            var gauge = (FtptPacket)ClientSide.Deserialize("ftpt 7 12 101");
            var hidden = (FtptPacket)ClientSide.Deserialize("ftpt -1");

            Assert.AreEqual((7, (int?)12, (int?)101), (gauge.Type, gauge.Value, gauge.Unknown));
            Assert.AreEqual((-1, (int?)null), (hidden.Type, hidden.Value));
        }

        [TestMethod]
        public void AnAct6LineCarriesBothCamps()
        {
            var act6 = (Act6Packet)ClientSide.Deserialize("act6 2 0 68 0 0 0 100 1 3591 3600");

            Assert.AreEqual(((byte?)68, (byte?)0), (act6.FirstCampPercentage, act6.FirstCampMode));
            Assert.AreEqual(((byte?)100, (byte?)1, (int?)3591, (int?)3600),
                (act6.SecondCampPercentage, act6.SecondCampMode, act6.SecondCampCurrentTime, act6.SecondCampTotalTime));
        }

        [TestMethod]
        public void ARaidZeroLineListsTheMembers()
        {
            var raid = (RaidPacket)ClientSide.Deserialize("raid 0 1000001 1000002 1000003");

            CollectionAssert.AreEqual(new long?[] { 1000001, 1000002, 1000003 }, raid.Values);
        }

        [TestMethod]
        public void AComplLineCarriesTheCount()
        {
            var compl = (ServerComplPacket)ClientSide.Deserialize("compl 1 1000001 838");

            Assert.AreEqual((1000001L, (short)838), (compl.VisualId, compl.Compliment));
        }

        [TestMethod]
        public void AShortRewardWindowLeavesTheOtherSlotsOut()
        {
            var reward = (QrPacket)ClientSide.Deserialize("qr 8 914 1");

            Assert.AreEqual((914, 1), (reward.Reward1Data, reward.Reward1Amount));
            Assert.IsNull(reward.Reward2Type);
            Assert.IsNull(reward.QuestId);
        }

        [TestMethod]
        public void ARewardWindowBuiltWithItsQuestStillWritesItsEmptySlots()
        {
            var reward = new QrPacket { Reward1Type = QuestRewardType.EtcMainItem, Reward1Data = 1257, Reward1Amount = 1, QuestId = 3249 };

            Assert.AreEqual("qr 7 1257 1 0 0 0 0 0 0 0 0 0 3249", Serializer.Serialize(reward));
        }

        [TestMethod]
        public void ACamouflageOfTwoReadsBack()
        {
            var cl = (ClPacket)ClientSide.Deserialize("cl 1000001 2 0");

            Assert.AreEqual(CamouflageType.Attacking, cl.Camouflage);
        }

        [TestMethod]
        public void ATradedEquipmentKeepsItsTwoLastFields()
        {
            var list = (ServerPackets.Exchanges.ServerExcListPacket)ClientSide.Deserialize("exc_list 1 1000001 0 0 2.0.115.-1.0.0.0 8.2.2003.20.0");

            Assert.AreEqual(((short)-1, (byte?)0), (list.SubPackets.NotNull()[0].NotNull().AmountOrRare, list.SubPackets[0].NotNull().Unknown2));
            Assert.AreEqual(((short)20, (byte?)null), (list.SubPackets[1].NotNull().AmountOrRare, list.SubPackets[1].NotNull().Unknown));
        }

        [TestMethod]
        public void AShellInAChatLinkReadsItsOptionsWithoutTheLastField()
        {
            var shell = (EInfoShellPacket)ClientSide.Deserialize("e_info 9 575 74 7 500 2 1.11.7 2.28.8");

            Assert.AreEqual(((byte)1, (byte)11, 7, (short?)null),
                (shell.ShellOptions.NotNull()[0].Level, shell.ShellOptions[0].Type, shell.ShellOptions[0].Value, shell.ShellOptions[0].UpgradeCount));
        }

        [TestMethod]
        public void AnRcScalcLineNamesTheItemSold()
        {
            var calc = (RCScalcPacket)ClientSide.Deserialize("rc_scalc 1 80998 10 10 0 809980 1429");

            Assert.AreEqual((short?)1429, calc.ItemVNum);
        }

        [TestMethod]
        public void AnRcScalcLineCarriesATaxAboveAShort()
        {
            var calc = (RCScalcPacket)ClientSide.Deserialize("rc_scalc 1 1000000 1 1 50000 1000000 1429");

            Assert.AreEqual(50000L, calc.Taxes);
        }

        [TestMethod]
        public void AnEffSLineReadsItsTarget()
        {
            var eff = (EffSPacket)ClientSide.Deserialize("eff_s 3 2895 256 0");

            Assert.AreEqual((2895L, 256), (eff.VisualEntityId, eff.Id));
        }

        [TestMethod]
        public void APetInfoLineReadsTheFieldsAfterItsName()
        {
            var info = (EInfoNpcMonsterPacket)ClientSide.Deserialize("e_info 10 1613 97 3 1 70 4 896 994 978 10 210 7 988 1136 1030 1136 931 94 108 111 92 53223 9170 3240 @ 2842 0");

            Assert.AreEqual(((short)3240, "@", (Game18NConstString?)2842), (info.Morph, info.Name, info.SpecialistName));
        }
    }
}
