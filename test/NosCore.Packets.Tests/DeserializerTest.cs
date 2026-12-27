//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.ClientPackets.Chat;
using NosCore.Packets.ClientPackets.Exchanges;
using NosCore.Packets.Attributes;
using System.Reflection;
using NosCore.Packets.ClientPackets.Inventory;
using NosCore.Packets.ClientPackets.Login;
using NosCore.Packets.ClientPackets.Movement;
using NosCore.Packets.ClientPackets.Shops;
using NosCore.Packets.Enumerations;
using NosCore.Packets.Interfaces;
using NosCore.Packets.ServerPackets.Entities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using NosCore.Packets.ClientPackets.Battle;
using NosCore.Packets.ClientPackets.Families;
using NosCore.Packets.ClientPackets.Npcs;
using NosCore.Packets.ClientPackets.Relations;
using NosCore.Packets.ServerPackets.UI;
using System.Collections.Generic;
using System.Linq;
using NosCore.Packets.ServerPackets.Relations;
using NosCore.Packets.ClientPackets.Bazaar;
using NosCore.Packets.ClientPackets.Commands;
using NosCore.Packets.ClientPackets.Warehouse;
using NosCore.Packets.ServerPackets.CharacterSelectionScreen;
using NosCore.Packets.ServerPackets.Login;
using NosCore.Shared.Enumerations;

namespace NosCore.Packets.Tests
{
    [TestClass]
    public class DeserializerTest
    {
        static readonly IDeserializer Deserializer = new Deserializer(
            new[] {
                typeof(NsTestPacket),
                typeof(NsTeStSubPacket),
                typeof(WorldCharacterCount),
                typeof(ClistPacket),
                typeof(MinilandInvitePacket),
                typeof(WhisperPacket),
                typeof(UseItemPacket),
                typeof(WearPacket),
                typeof(MShopPacket),
                typeof(SitPacket),
                typeof(SitSubPacket),
                typeof(MShopItemSubPacket),
                typeof(StPacket),
                typeof(ServerPackets.Parcel.PstBuffSubPacket),
                typeof(NoS0575Packet),
                typeof(NoS0577Packet),
                typeof(FamilyChatPacket),
                typeof(FStashEndPacket),
                typeof(RequestNpcPacket),
                typeof(NrunPacket),
                typeof(NcifPacket),
                typeof(FinsPacket),
                typeof(DlgPacket),
                typeof(GidxPacket),
                typeof(FinfoPacket),
                typeof(FinfoSubPackets),
                typeof(ClientVersionSubPacket),
                typeof(CBListPacket),
                typeof(CScalcPacket),
                typeof(CreateFamilyPacket),
                typeof(ExcListPacket),
                typeof(ExcListSubPacket),
                typeof(MultiTargetListPacket),
                typeof(MultiTargetListSubPacket),
                typeof(UnresolvedPacket)
            });

        [TestMethod]
        public void AllPacketsAreDeserializable()
        {
            var deserializer = new Deserializer(typeof(IPacket).Assembly.GetTypes()
                .Where(p => p.GetInterfaces().Contains(typeof(IPacket)) && p.IsClass && !p.IsAbstract).ToList());
            Assert.IsNotNull(deserializer);
        }

        [TestMethod]
        public void DeserializeMlistReadsEachListByItsType()
        {
            var deserializer = new Deserializer(new[]
            {
                typeof(ServerPackets.Production.MlistPacket), typeof(ServerPackets.Production.MlistMaterialsPacket),
                typeof(ServerPackets.Production.MlistExchangePacket), typeof(ServerPackets.Production.MlistExchangeCostPacket),
                typeof(ServerPackets.Production.MlistMaterialSubPacket), typeof(PdtsePacket)
            });

            var exchanges = (ServerPackets.Production.MlistExchangePacket)deserializer.Deserialize("m_list 4 4041 4042 4036 -100");
            CollectionAssert.AreEqual(new short[] { 4041, 4042, 4036 }, exchanges.ItemVNums);

            var cost = (ServerPackets.Production.MlistExchangeCostPacket)deserializer.Deserialize("m_list 5 1 1873 30 -1");
            Assert.AreEqual((short)1, cost.Amount);
            Assert.AreEqual((short)1873, cost.Materials.Single().VNum);
            Assert.AreEqual((short)30, cost.Materials.Single().Amount);

            Assert.AreEqual(PdtsePacketType.ShowExchange, ((PdtsePacket)deserializer.Deserialize("pdtse 2 4041")).Type);
        }

        [TestMethod]
        public void DeserializeFcReadsBothSidesFromAPacketTrace()
        {
            var deserializer = new Deserializer(new[] { typeof(ServerPackets.Families.FcPacket), typeof(ServerPackets.Families.FcSubPacket) });
            var packet = (ServerPackets.Families.FcPacket)deserializer.Deserialize("fc 1 9300 0 3 2132 3600 0 1 0 0 0 57 0 0 0 0 0 0 0 0");
            Assert.AreEqual(Act4WarMode.RaidOpen, packet.Angel?.Mode);
            Assert.AreEqual((short)2132, packet.Angel?.SecondsLeft);
            Assert.IsTrue(packet.Angel?.IsMorcos);
            Assert.AreEqual((byte)57, packet.Demon?.Percentage);

            var calvina = (ServerPackets.Families.FcPacket)deserializer.Deserialize("fc 2 24542 25 0 0 0 0 0 0 0 0 40 0 0 0 0 0 0 1 0");
            Assert.AreEqual((byte)25, calvina.Angel?.Percentage);
            Assert.AreEqual((byte)40, calvina.Demon?.Percentage);
            Assert.IsTrue(calvina.Demon?.IsCalvina);
            Assert.IsFalse(calvina.Demon?.IsBerios);
        }

        // Captured inside a Hatus raid (boss 577, dg 2) and a Calvina raid (boss 629, dg 3).
        [TestMethod]
        public void DeserializeFcPutsTheRaidFlagInTheSlotOfItsDgType()
        {
            var deserializer = new Deserializer(new[] { typeof(ServerPackets.Families.FcPacket), typeof(ServerPackets.Families.FcSubPacket) });
            var hatus = (ServerPackets.Families.FcPacket)deserializer.Deserialize("fc 1 11008 0 3 1426 3600 0 0 1 0 0 95 0 0 0 0 0 0 0 0");
            var calvina = (ServerPackets.Families.FcPacket)deserializer.Deserialize("fc 1 3453 0 3 1760 3600 0 0 0 1 0 26 0 0 0 0 0 0 0 0");

            Assert.IsTrue(hatus.Angel?.IsHatus);
            Assert.IsFalse(hatus.Angel?.IsMorcos);
            Assert.IsTrue(calvina.Angel?.IsCalvina);
            Assert.IsFalse(calvina.Angel?.IsBerios);
        }

        [TestMethod]
        public void UnresolvedPacketsAreValid()
        {
            var packet = (UnresolvedPacket)Deserializer.Deserialize("unresolved");
            Assert.IsTrue(packet.IsValid);
        }

        [TestMethod]
        public void PacketCBListTest()
        {
            var packet = (CBListPacket)Deserializer.Deserialize("c_blist  0 0 0 0 0 0 0 0 0");
            Assert.AreEqual(0, packet.Index);
            Assert.IsNull(packet.ItemVNumFilter);
        }

        [TestMethod]
        public void PacketCBListReadsEveryVNumOfANameSearch()
        {
            var packet = (CBListPacket)Deserializer.Deserialize("c_blist  0 0 0 0 0 0 0 7 4 1012 2004 5038 13603");
            Assert.AreEqual(7, packet.Unknown1);
            Assert.AreEqual(4, packet.Unknown2);
            CollectionAssert.AreEqual(new List<short> { 1012, 2004, 5038, 13603 }, packet.ItemVNumFilter);
        }

        [TestMethod]
        public void PacketClistTest()
        {
            var packet = (ClistPacket)Deserializer.Deserialize("clist 0 gorlik 0 1 0 9 0 0 1 0 -1.12.1.8.-1.-1.-1.-1.-1.-1 1  1 1 -1.-1.-1.-1.-1.-1.-1.-1.-1.-1.-1.-1.-1.-1.-1.-1.-1.-1.-1.-1.-1.-1.-1.-1.-1.-1. 0 0");
            Assert.AreEqual("gorlik", packet.Name);
        }

        [TestMethod]
        public void PacketNsTestLogin()
        {
            var packet = (NsTestPacket)Deserializer.Deserialize("NsTeST  4 gorlik 2 1 0 11 4 13 3 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 31135 79.110.84.132:4016:1:1.7.Feniks 79.110.84.132:4014:1:1.5.Feniks 79.110.84.132:4015:0:1.6.Feniks 79.110.84.132:4011:7:1.2.Feniks 79.110.84.132:4012:1:1.3.Feniks 79.110.84.132:4013:1:1.4.Feniks 79.110.84.132:4010:1:1.1.Feniks -1:-1:-1:10000.10000.1");
            Assert.AreEqual("gorlik", packet.AccountName);
            Assert.AreEqual(4, packet.ServerCharacters[1].CharacterCount);
            Assert.AreEqual(31135, packet.SessionId);
            Assert.HasCount(7, packet.SubPacket.NotNull());
        }

        [TestMethod]
        public void PacketEndingWithStringMakeItSerializedToEnd()
        {
            var packet = (WhisperPacket)Deserializer.Deserialize("/0Lucifer0 this is a long message");
            Assert.AreEqual("0Lucifer0 this is a long message", packet.Message);
        }


        [TestMethod]
        public void PacketEndingWithParenthesisShouldDeserialize()
        {
            var packet = (WhisperPacket)Deserializer.Deserialize("/0Lucifer0 this is a long (message)");
            Assert.AreEqual("0Lucifer0 this is a long (message)", packet.Message);
        }

        [TestMethod]
        public void PacketEndingWithCaretShouldDeserialize()
        {
            var packet = (WhisperPacket)Deserializer.Deserialize("/0Lucifer0 this is a long (message)^");
            Assert.AreEqual("0Lucifer0 this is a long (message)^", packet.Message);
        }

        [TestMethod]
        public void PacketEndingWithDotShouldDeserialize()
        {
            var packet = (WhisperPacket)Deserializer.Deserialize("/0Lucifer0 this is a long .");
            Assert.AreEqual("0Lucifer0 this is a long .", packet.Message);
        }

        [TestMethod]
        public void UnknownPacketAreUnresolved()
        {
            var packet = (UnresolvedPacket)Deserializer.Deserialize("unres 123");
            Assert.AreEqual("123", packet.Body);
            Assert.AreEqual("unres", packet.Header);
        }

        [TestMethod]
        public void PacketWithoutPropertiesAreDeserialized()
        {
            var packet = (FStashEndPacket)Deserializer.Deserialize("f_stash_end");
            Assert.AreEqual("f_stash_end", packet.Header);
        }

        [TestMethod]
        public void UnknownPacketAreUnresolvedWithoutBody()
        {
            var packet = (UnresolvedPacket)Deserializer.Deserialize("1234 0");
            Assert.AreEqual("", packet.Body);
            Assert.AreEqual("0", packet.Header);
            Assert.AreEqual((ushort)1234, packet.KeepAliveId);
        }

        [TestMethod]
        public void PacketWithAliasCanBeDeserialized()
        {
            var packet = (MinilandInvitePacket)Deserializer.Deserialize("$Inviter test");
            Assert.AreEqual("test", packet.CharacterName);
        }

        [TestMethod]
        public void PacketAreDeserializedWithHeaderAndKeepAliveId()
        {
            var packet = (WhisperPacket)Deserializer.Deserialize("1234 /0Lucifer0 this is a long message");
            Assert.AreEqual("0Lucifer0 this is a long message", packet.Message);
            Assert.AreEqual((ushort)1234, packet.KeepAliveId);
            Assert.AreEqual("/", packet.Header);
        }


        [TestMethod]
        public void DeserializationLastStringCanNotBeNull()
        {
            var serializedPacket = (FamilyChatPacket)Deserializer.Deserialize(":");
            Assert.AreEqual("", serializedPacket.Message);
        }

        [TestMethod]
        [DataRow("123 :gg^^ wp", "gg^^ wp")]
        [DataRow("123 :gg^wp", "gg^wp")]
        [DataRow("123 :^^ hi", "^^ hi")]
        [DataRow(":gg^^ wp", "gg^^ wp")]
        public void AChatLineKeepsACaretInItsFirstWord(string line, string message)
        {
            Assert.AreEqual(message, ((FamilyChatPacket)Deserializer.Deserialize(line)).Message);
        }

        [TestMethod]
        public void PacketEndingWithNullableMakeItOptional()
        {
            var packet = Deserializer.Deserialize("npc_req 2 2075");
            Assert.IsNotNull(packet);
            Assert.IsFalse(packet is UnresolvedPacket);
        }

        [TestMethod]
        public void DeserializeListSeparator()
        {
            var packet = (GidxPacket)Deserializer.Deserialize("gidx 0 1 2 familyname customrank 3 1|1|1|0");
            Assert.AreEqual(VisualType.Map, packet.VisualType);
            Assert.AreEqual(1, packet.VisualId);
            Assert.AreEqual(2, packet.FamilyId);
            Assert.AreEqual("familyname", packet.FamilyName);
            Assert.AreEqual("customrank", packet.FamilyCustomRank);
            Assert.AreEqual(3, packet.FamilyLevel);
            Assert.AreEqual(3, packet.FamilyIcons.Count(s => s));
            Assert.AreEqual(1, packet.FamilyIcons.Count(s => !s));
        }

        [TestMethod]
        public void PacketEndingWithNullableMakeItOptionalWithKeepalive()
        {
            var packet = Deserializer.Deserialize("12345 npc_req 2");
            Assert.IsNotNull(packet);
            Assert.IsFalse(packet is UnresolvedPacket);
        }

        [TestMethod]
        public void DeserializeSpecial()
        {
            var packet = (UseItemPacket)Deserializer.Deserialize("u_i 2 3 4 5 6");
            Assert.AreEqual(6, packet.Mode);
        }

        [TestMethod]
        public void DeserializeSpecialWithKeepalive()
        {
            var packet = (UseItemPacket)Deserializer.Deserialize("12345 u_i 2 3 4 5 6");
            Assert.AreEqual(6, packet.Mode);
        }

        [TestMethod]
        public void DeserializeWearOnAPartner()
        {
            var packet = (WearPacket)Deserializer.Deserialize("wear 4 2");
            Assert.AreEqual((byte)4, packet.InventorySlot);
            Assert.AreEqual((byte)2, packet.PartnerSlot);
        }

        [TestMethod]
        public void DeserializeUseItemOnAnotherItem()
        {
            var packet = (UseItemPacket)Deserializer.Deserialize("u_i 1 1 1 0 0 1 0 3");
            Assert.AreEqual(PocketType.Main, packet.Type);
            Assert.AreEqual(PocketType.Equipment, packet.TargetType);
            Assert.AreEqual((short)3, packet.TargetSlot);
        }

        [TestMethod]
        public void DeserializeUseItemWithoutTarget()
        {
            var packet = (UseItemPacket)Deserializer.Deserialize("u_i 1 1 1 0 0 1");
            Assert.IsNull(packet.TargetType);
            Assert.IsNull(packet.TargetSlot);
        }

        [TestMethod]
        public void DeserializeUseItemEndingWithASeparator()
        {
            var packet = (UseItemPacket)Deserializer.Deserialize("u_i 1 1 1 0 0 0 ");
            Assert.AreEqual(PocketType.Main, packet.Type);
            Assert.IsNull(packet.TargetType);
            Assert.IsNull(packet.TargetSlot);
        }

        [TestMethod]
        public void DeserializeOptionalListPacket()
        {
            var packet = (MShopPacket)Deserializer.Deserialize("m_shop 1");
            Assert.AreEqual(CreateShopPacketType.Close, packet.Type);
        }

        [TestMethod]
        public void DeserializeListSubPacketWithoutSeparator()
        {
            var packet = (MShopPacket)Deserializer.Deserialize(
                "m_shop 0 0 20 1 2400 0 21 1 10692 2 0 8 2500 2 3 2 480 0 0 0 0 0 0 0 0 0 0 0 0 0 0" +
                " 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 admin Stand"
                );
            Assert.AreEqual(CreateShopPacketType.Open, packet.Type);
            Assert.AreEqual(PocketType.Equipment, packet.ItemList.NotNull()[1].NotNull().Type);
            Assert.AreEqual(21, packet.ItemList[1].NotNull().Slot);
            Assert.AreEqual(1, packet.ItemList[1].NotNull().Amount);
            Assert.AreEqual(10692, packet.ItemList[1].NotNull().Price);
            Assert.AreEqual("admin Stand", packet.Name);
        }

        [TestMethod]
        public void DeserializeistSubPacketWithoutSeparator()
        {
            var packet = (SitPacket)Deserializer.Deserialize(
                "rest 1 2 3"
                );
            Assert.AreEqual(1, packet.Amount);
            Assert.AreEqual(VisualType.Npc, packet.Users.NotNull()[0].NotNull().VisualType);
            Assert.AreEqual(3, packet.Users[0].NotNull().VisualId);
        }

        [TestMethod]
        public void DeserializeSimpleListWithoutSpaceSeparator()
        {
            var packet = (StPacket)Deserializer.Deserialize(
                "st 1 2 3 4 5 6 7 8 9 10 11 153.76 154.1"
                );
            Assert.HasCount(2, packet.Buffs.NotNull());
            Assert.AreEqual((short)153, packet.Buffs.NotNull()[0].NotNull().CardId);
            Assert.AreEqual((byte)76, packet.Buffs[0].NotNull().Level);
        }

        [TestMethod]
        public void DeserializeSpecialPacket()
        {
            var packet = (FinsPacket)Deserializer.Deserialize(
                "#fins^-1^2"
            );
            Assert.AreEqual(FinsPacketType.Accepted, packet.Type);
            Assert.AreEqual(2, packet.CharacterId);
        }

        [TestMethod]
        public void DeserializeSpecialPacketAndKeepaliveId()
        {
            var packet = (FinsPacket)Deserializer.Deserialize(
                "123 #fins^-1^2"
            );
            Assert.AreEqual(FinsPacketType.Accepted, packet.Type);
            Assert.AreEqual(2, packet.CharacterId);
        }

        [TestMethod]
        public void DeserializeSpecialPacketSubpacket()
        {
            var packet = (FinfoPacket)Deserializer.Deserialize(
                "finfo 2.1.Friend1 3.0.Friend2"
            );
            Assert.HasCount(2, packet.FriendList.NotNull());
            Assert.AreEqual(2, packet.FriendList.NotNull().First().NotNull().CharacterId);
            Assert.IsTrue(packet.FriendList.NotNull().First().NotNull().IsConnected);
            Assert.AreEqual("Friend1", packet.FriendList.NotNull().First().NotNull().CharacterName);
            Assert.AreEqual(3, packet.FriendList.NotNull().Skip(1).First().NotNull().CharacterId);
            Assert.IsFalse(packet.FriendList.NotNull().Skip(1).First().NotNull().IsConnected);
            Assert.AreEqual("Friend2", packet.FriendList.NotNull().Skip(1).First().NotNull().CharacterName);
        }

        [TestMethod]
        public void DeserializeListWithAmountIndex()
        {
            var packet = (SitPacket)Deserializer.Deserialize(
                "rest 2 1 5 1 4"
            );
            Assert.HasCount(2, packet.Users.NotNull());
            Assert.AreEqual(VisualType.Player, packet.Users.NotNull().First().NotNull().VisualType);
            Assert.AreEqual(5, packet.Users.NotNull().First().NotNull().VisualId);
            Assert.AreEqual(VisualType.Player, packet.Users.NotNull().Skip(1).First().NotNull().VisualType);
            Assert.AreEqual(4, packet.Users.NotNull().Skip(1).First().NotNull().VisualId);
        }

        [TestMethod]
        public void MtlistReadsVisualTypeIdPairsAndIgnoresTheTrailingSpace()
        {
            var packet = (MultiTargetListPacket)Deserializer.Deserialize("mtlist 2 3 990001 3 990002 ");
            Assert.AreEqual(2, packet.TargetsAmount);
            Assert.HasCount(2, packet.Targets.NotNull());
            Assert.AreEqual(VisualType.Monster, packet.Targets.NotNull()[0].NotNull().VisualType);
            Assert.AreEqual(990001, packet.Targets[0].NotNull().VisualId);
            Assert.AreEqual(VisualType.Monster, packet.Targets[1].NotNull().VisualType);
            Assert.AreEqual(990002, packet.Targets[1].NotNull().VisualId);
        }

        [TestMethod]
        public void DeserializeInjectedSpecialPacket()
        {
            var packet = (DlgPacket)Deserializer.Deserialize(
                "dlg #fins^-1^2 #fins^-99^2 test"
            );
            Assert.AreEqual(FinsPacketType.Accepted, ((FinsPacket)packet.YesPacket.NotNull()).Type);
            Assert.AreEqual(2, ((FinsPacket)packet.YesPacket.NotNull()).CharacterId);
            Assert.AreEqual(FinsPacketType.Rejected, ((FinsPacket)packet.NoPacket.NotNull()).Type);
            Assert.AreEqual(2, ((FinsPacket)packet.NoPacket).CharacterId);
            Assert.AreEqual("test", packet.Question);
        }


        [TestMethod]
        public void DeserializeNullStringPacket()
        {
            var packet = (CreateFamilyPacket)Deserializer.Deserialize(
                "glmk"
            );
            Assert.IsNull(packet.FamilyName);
            Assert.IsFalse(packet.IsValid);
        }

        
        [TestMethod]
        public void DeserializeInvalidValidationIsNotValidAndValidationResultIsFilled()
        {
            var packet = (CScalcPacket)Deserializer.Deserialize("c_scalc 11 1012 -1 99 10");
            Assert.IsNotNull(packet.ValidationResult);
            Assert.IsFalse(packet.IsValid);
        }

        [TestMethod]
        public void DeserializeInvalidValidationIsNotValid()
        {
            var packet = (NcifPacket)Deserializer.Deserialize("ncif 1 -10");
            Assert.IsFalse(packet.IsValid);
        }

        [TestMethod]
        public void DeserializeValidValidationIsValid()
        {
            var packet = (NcifPacket)Deserializer.Deserialize("ncif 1 1");
            Assert.IsTrue(packet.IsValid);
        }

        [TestMethod]
        public void DeserializeInvalidEnumIsNotValid()
        {
            var packet = (NcifPacket)Deserializer.Deserialize("ncif 5 1");
            Assert.IsFalse(packet.IsValid);
        }

        [TestMethod]
        public void DeserializeNullableEnum()
        {
            var packet = (NrunPacket)Deserializer.Deserialize(
                "n_run 1"
            );
            Assert.AreEqual(NrunRunnerType.ChangeClass, packet.Runner);
        }

        [TestMethod]
        [DataRow("n_run 346 0 2 2001")]
        [DataRow("n_run  346 0 2 2001")]
        [DataRow("50441 n_run  346 0 2 2001")]
        public void DeserializeTheNrunOfTheBigfootQuest(string line)
        {
            var packet = (NrunPacket)Deserializer.Deserialize(line);
            Assert.IsTrue(packet.IsValid);
            Assert.AreEqual(NrunRunnerType.GetQuestTheSearchForBigfoot, packet.Runner);
            Assert.AreEqual((short)0, packet.Type);
            Assert.AreEqual(2001L, packet.VisualId);
        }

        [TestMethod]
        public void DeserializeNrunCarryingAQuestId()
        {
            var packet = (NrunPacket)Deserializer.Deserialize("n_run 347 6807 2 2001");
            Assert.IsTrue(packet.IsValid);
            Assert.AreEqual(NrunRunnerType.GetQuestTheMerlingsCurse, packet.Runner);
            Assert.AreEqual((short)6807, packet.Type);
        }

        [TestMethod]
        public void DeserializeWithDoubleSpace()
        {
            var packet = (NoS0577Packet)Deserializer.Deserialize(
                "NoS0577 37633936363633662D633332352D346461612D383933612D373031346639653063646463  c437f3f4-06cb-405d-b3c8-73e5c7772c80 0034F3E8 00.9.3.3123 0 BC4AE02D9759A1C83532D7B5C861D2D2"
            );
            Assert.AreEqual("NoS0577", packet.Header);
            Assert.AreEqual("37633936363633662D633332352D346461612D383933612D373031346639653063646463", packet.AuthToken);
            Assert.AreEqual(Guid.Parse("c437f3f4-06cb-405d-b3c8-73e5c7772c80"), packet.ClientId);
            Assert.AreEqual("0034F3E8", packet.UnknownYet);
            Assert.AreEqual(0, packet.ClientVersion.NotNull().Major);
            Assert.AreEqual(9, packet.ClientVersion.Minor);
            Assert.AreEqual(3, packet.ClientVersion.Fix);
            Assert.AreEqual(RegionType.EN, packet.RegionType);
            Assert.AreEqual(3123, packet.ClientVersion.SubFix);
            Assert.AreEqual(0, packet.UnknownConstant);
            Assert.AreEqual("BC4AE02D9759A1C83532D7B5C861D2D2", packet.Md5String);
        }

        [TestMethod]
        public void DeserializeWithGuid()
        {
            var packet = (NoS0575Packet)Deserializer.Deserialize(
                "NoS0575 1468578 admin EE26B0DD4AF7E749AA1A8EE3C10AE9923F618980772E473F8819A5D4940E0DB27AC185F8A0E1D5F84F88BC887FD67B143732C304CC5FA9AD8E6F57F50028A8FF c437f3f4-06cb-405d-b3c8-73e5c7772c80 006548C6 00.9.3.3125 0 458E0876581FA9A6EFE00A28AA8E75F2"
                );
            Assert.AreEqual("NoS0575", packet.Header);
            Assert.AreEqual(1468578, packet.SessionId);
            Assert.AreEqual("admin", packet.Username);
            Assert.AreEqual("EE26B0DD4AF7E749AA1A8EE3C10AE9923F618980772E473F8819A5D4940E0DB27AC185F8A0E1D5F84F88BC887FD67B143732C304CC5FA9AD8E6F57F50028A8FF", packet.Password);
            Assert.AreEqual(Guid.Parse("c437f3f4-06cb-405d-b3c8-73e5c7772c80"), packet.ClientId);
            Assert.AreEqual("006548C6", packet.UnknownYet);
            Assert.AreEqual(0, packet.Unknown2);
            Assert.AreEqual(0, packet.ClientVersion.NotNull().Major);
            Assert.AreEqual(9, packet.ClientVersion.Minor);
            Assert.AreEqual(3, packet.ClientVersion.Fix);
            Assert.AreEqual(3125, packet.ClientVersion.SubFix);
            Assert.AreEqual(RegionType.EN, packet.RegionType);
            Assert.AreEqual("458E0876581FA9A6EFE00A28AA8E75F2", packet.Md5String);
        }

        [TestMethod]
        public void PacketWithListOfSubPacketsWithoutPerPropertySeparatorsSplitsCorrectly()
        {
            // ClinitPacket is `[PacketIndex(0, SpecialSeparator = "|")]` over
            // ClinitSubPacket whose five properties don't decorate their own
            // SpecialSeparator. Prior to 17.1.0 the list-of-sub-packets path
            // fell back to "." when looking for each field boundary, which
            // wasn't present, so the full sub-packet was appended once per
            // property — yielding "X|..X|..X|..X|..X|.." that then failed to parse.
            var deserializer = new Deserializer(new[]
            {
                typeof(ClinitPacket),
                typeof(ClinitSubPacket),
            });

            var packet = (ClinitPacket)deserializer.Deserialize(
                "clinit 5130502|99|68|547|Trippybell 7170218|99|94|325|Hamu");

            Assert.IsNotNull(packet.SubPackets);
            Assert.HasCount(2, packet.SubPackets.NotNull());
            Assert.AreEqual(5130502L, packet.SubPackets[0].NotNull().CharacterId);
            Assert.AreEqual((byte)99, packet.SubPackets[0].NotNull().Level);
            Assert.AreEqual((byte)68, packet.SubPackets[0].NotNull().HeroLevel);
            Assert.AreEqual(547, packet.SubPackets[0].NotNull().Compliment);
            Assert.AreEqual("Trippybell", packet.SubPackets[0].NotNull().CharacterName);
            Assert.AreEqual(7170218L, packet.SubPackets[1].NotNull().CharacterId);
            Assert.AreEqual("Hamu", packet.SubPackets[1].NotNull().CharacterName);
        }

        [TestMethod]
        [DataRow("u_pet 4 3 2073 664", (short)664, null, null)]
        [DataRow("u_pet 4 3 2073 0", (short)0, null, null)]
        [DataRow("u_pet 4 3 2073 664 144 124", (short)664, (short)144, (short)124)]
        public void PetOrderCarriesTheSkillAndSometimesACell(string wire, short skill, short? x, short? y)
        {
            var deserializer = new Deserializer(new[] { typeof(ClientPackets.Mates.UpetPacket) });

            var packet = (ClientPackets.Mates.UpetPacket)deserializer.Deserialize(wire);

            Assert.AreEqual(4L, packet.MateTransportId);
            Assert.AreEqual(2073L, packet.TargetId);
            Assert.AreEqual(skill, packet.SkillVNum);
            Assert.AreEqual(x, packet.MapX);
            Assert.AreEqual(y, packet.MapY);
            Assert.IsTrue(packet.IsValid);
        }

        [TestMethod]
        public void PacketWithSubPacketShorterThanSchemaLeavesTrailingFieldsDefault()
        {
            // IvnSubPacket has seven [PacketIndex] properties, but `inv 1` packets
            // only carry `<slot>.<vnum>.<amount>` (three tokens). Prior to 17.2.0
            // the inner field-split loop kept iterating seven times — once the
            // separator was exhausted it appended the tail onto every remaining
            // iteration, producing "1 9023 33333" that overflowed RareAmount
            // (short). Break on first exhausted separator.
            var deserializer = new Deserializer(new[]
            {
                typeof(ServerPackets.Inventory.InvPacket),
                typeof(ServerPackets.Inventory.IvnSubPacket),
            });

            var packet = (ServerPackets.Inventory.InvPacket)deserializer.Deserialize("inv 1 0.5110.1 1.9023.3");

            Assert.IsNotNull(packet.IvnSubPackets);
            Assert.HasCount(2, packet.IvnSubPackets.NotNull());
            Assert.AreEqual((short)0, packet.IvnSubPackets[0].Slot);
            Assert.AreEqual((short)5110, packet.IvnSubPackets[0].VNum);
            Assert.AreEqual((short)1, packet.IvnSubPackets[0].RareAmount);
            Assert.AreEqual((short)1, packet.IvnSubPackets[1].Slot);
            Assert.AreEqual((short)9023, packet.IvnSubPackets[1].VNum);
            Assert.AreEqual((short)3, packet.IvnSubPackets[1].RareAmount);
        }

        [TestMethod]
        public void UpgradeAndRareAreSplitFromOneNumberLikeTheClient()
        {
            var deserializer = new Deserializer(new[]
            {
                typeof(ServerPackets.Inventory.EquipPacket),
                typeof(ServerPackets.Inventory.UpgradeRareSubPacket),
                typeof(ServerPackets.Inventory.EquipmentSubPacket),
            });

            var packet = (ServerPackets.Inventory.EquipPacket)deserializer.Deserialize("equip 108 -2");

            Assert.AreEqual((byte)10, packet.WeaponUpgradeRareSubPacket.NotNull().Upgrade);
            Assert.AreEqual((sbyte)8, packet.WeaponUpgradeRareSubPacket.Rare);
            Assert.AreEqual((byte)0, packet.ArmorUpgradeRareSubPacket.NotNull().Upgrade);
            Assert.AreEqual((sbyte)-2, packet.ArmorUpgradeRareSubPacket.Rare);
        }

        [TestMethod]
        public void DeserializeSpaceSeparatedSubPacketListYieldsOneItemPerSubPacket()
        {
            var packet = (ExcListPacket)Deserializer.Deserialize("exc_list 21 44 10 53 21 2 87 55");
            Assert.AreEqual(21, packet.Gold);
            Assert.AreEqual(44, packet.BankGold);
            Assert.HasCount(2, packet.SubPackets.NotNull());
            Assert.AreEqual(PocketType.Raid, packet.SubPackets.NotNull()[0].NotNull().PocketType);
            Assert.AreEqual(53, packet.SubPackets[0].NotNull().Slot);
            Assert.AreEqual(21, packet.SubPackets[0].NotNull().Amount);
            Assert.AreEqual(PocketType.Etc, packet.SubPackets[1].NotNull().PocketType);
            Assert.AreEqual(87, packet.SubPackets[1].NotNull().Slot);
            Assert.AreEqual(55, packet.SubPackets[1].NotNull().Amount);
        }

        [TestMethod]
        public void DeserializeSpaceSeparatedSubPacketListWithASingleSubPacket()
        {
            var packet = (ExcListPacket)Deserializer.Deserialize("exc_list 5000 0 0 3 2");
            Assert.HasCount(1, packet.SubPackets.NotNull());
            Assert.AreEqual(3, packet.SubPackets.NotNull()[0].NotNull().Slot);
            Assert.AreEqual(2, packet.SubPackets[0].NotNull().Amount);
        }

        [TestMethod]
        public void UseItemWithTrailingSpaceLeavesOptionalTargetEmpty()
        {
            var packet = (UseItemPacket)Deserializer.Deserialize("u_i 1 1 1 5 0 0 ");
            Assert.AreEqual(PocketType.Main, packet.Type);
            Assert.AreEqual(5, packet.Slot);
            Assert.IsNull(packet.TargetType);
            Assert.IsNull(packet.TargetSlot);
        }

        [TestMethod]
        public void PacketWithEmptyFieldsKeepsDefaults()
        {
            var deserializer = new Deserializer(new[] { typeof(NosCore.Packets.ClientPackets.Bank.GboxPacket) });
            var packet = (NosCore.Packets.ClientPackets.Bank.GboxPacket)deserializer.Deserialize("gbox  ");
            Assert.AreEqual(0, packet.Amount);
            Assert.IsFalse(packet.Mode);
        }

        [TestMethod]
        public void SpecialistPointsReadTheTransportIdAfterTwoLeadingFields()
        {
            var deserializer = new Deserializer(new[] { typeof(NosCore.Packets.ClientPackets.Specialists.SpTransformPacket) });
            var packet = (NosCore.Packets.ClientPackets.Specialists.SpTransformPacket)deserializer.Deserialize("sl 10 0 0 1728643072 25 1 2 3");
            Assert.AreEqual(SlPacketType.ChangePoints, packet.Type);
            Assert.AreEqual(1728643072, packet.TransportId);
            Assert.AreEqual((short)25, packet.SpecialistDamage);
            Assert.AreEqual((short)1, packet.SpecialistDefense);
            Assert.AreEqual((short)2, packet.SpecialistElement);
            Assert.AreEqual((short)3, packet.SpecialistHP);
        }

        [TestMethod]
        public void SpecialistTransformCarriesOnlyItsType()
        {
            var deserializer = new Deserializer(new[] { typeof(NosCore.Packets.ClientPackets.Specialists.SpTransformPacket) });
            var packet = (NosCore.Packets.ClientPackets.Specialists.SpTransformPacket)deserializer.Deserialize("sl 0");
            Assert.AreEqual(SlPacketType.WearSp, packet.Type);
            Assert.IsNull(packet.TransportId);
        }

        [TestMethod]
        public void ExchangeRequestIsAcceptedWhileTrading()
        {
            var scopes = typeof(ExchangeRequestPacket).GetCustomAttribute<PacketHeaderAttribute>().NotNull().Scopes;
            Assert.IsTrue(scopes.HasFlag(Scope.InTrade));
        }

        [TestMethod]
        public void MallRequestKeepsItsUnknownValue()
        {
            var deserializer = new Deserializer(new[] { typeof(NosCore.Packets.ClientPackets.UI.MallPacket) });
            var packet = (NosCore.Packets.ClientPackets.UI.MallPacket)deserializer.Deserialize("mall 50");
            Assert.AreEqual((byte)50, packet.Unknown);
        }
    }
}
