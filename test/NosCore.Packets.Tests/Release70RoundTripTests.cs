//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Packets.Attributes;
using NosCore.Packets.ClientPackets.Shops;
using NosCore.Packets.Enumerations;
using NosCore.Packets.Interfaces;
using NosCore.Packets.ServerPackets.Event;
using NosCore.Packets.ServerPackets.Exchanges;
using NosCore.Packets.ServerPackets.Groups;
using NosCore.Packets.ServerPackets.Inventory;
using NosCore.Packets.ServerPackets.Player;
using NosCore.Packets.ServerPackets.Production;
using NosCore.Packets.ServerPackets.Quest;
using NosCore.Packets.ServerPackets.UI;
using NosCore.Packets.ServerPackets.Visibility;
using NosCore.Shared.Enumerations;

namespace NosCore.Packets.Tests
{
    // Each packet added or reshaped in 70.x is built as an object, written, read back and written again.
    [TestClass]
    public class Release70RoundTripTests
    {
        private static readonly ISerializer Serializer = new Serializer(PacketCorpus.SerializableTypes.ToList());

        // Every packet type but the others sharing this one's header, so the line reads back as this type.
        private static Deserializer ReaderFor(System.Type type)
        {
            var header = type.GetCustomAttribute<PacketHeaderAttribute>()?.Identification;
            return new Deserializer(PacketCorpus.SerializableTypes
                .Where(t => t == type || t.GetCustomAttribute<PacketHeaderAttribute>()?.Identification != header));
        }

        private static T RoundTrip<T>(T packet) where T : PacketBase
        {
            var line = Serializer.Serialize(packet);

            var read = (T)ReaderFor(typeof(T)).Deserialize(line);

            var written = Serializer.Serialize(read);
            Assert.AreEqual(line, written, $"[{line}] read back as [{written}]");
            return read;
        }

        [TestMethod]
        public void EquipPlacesEachWornItemInTheSlotItsTypeNames()
        {
            var read = RoundTrip(new EquipPacket
            {
                WeaponUpgradeRareSubPacket = new UpgradeRareSubPacket { Upgrade = 7, Rare = 5 },
                ArmorUpgradeRareSubPacket = new UpgradeRareSubPacket { Upgrade = 0, Rare = -2 },
                MainWeapon = new EquipmentSubPacket { EquipmentType = EquipmentType.MainWeapon, VNum = 1, Rare = 5, Upgrade = 7 },
                Hat = new EquipmentSubPacket { EquipmentType = EquipmentType.Hat, VNum = 282 },
                Fairy = new EquipmentSubPacket { EquipmentType = EquipmentType.Fairy, VNum = 884, IsLimited = true },
            });

            Assert.AreEqual((byte)7, read.WeaponUpgradeRareSubPacket?.Upgrade);
            Assert.AreEqual((sbyte)5, read.WeaponUpgradeRareSubPacket?.Rare);
            Assert.AreEqual((sbyte)-2, read.ArmorUpgradeRareSubPacket?.Rare);
            Assert.AreEqual((short?)1, read.MainWeapon?.VNum);
            Assert.AreEqual((short)7, read.MainWeapon?.Upgrade);
            Assert.AreEqual((short?)282, read.Hat?.VNum);
            Assert.AreEqual((short?)884, read.Fairy?.VNum);
            Assert.IsTrue(read.Fairy?.IsLimited);
            Assert.IsNull(read.Armor);
            Assert.AreEqual(3, read.WornItems?.Count);
        }

        [TestMethod]
        public void EquipWithNothingWornReadsBackEmpty()
        {
            var read = RoundTrip(new EquipPacket
            {
                WeaponUpgradeRareSubPacket = new UpgradeRareSubPacket(),
                ArmorUpgradeRareSubPacket = new UpgradeRareSubPacket(),
            });

            Assert.IsNull(read.WornItems);
            Assert.IsNull(read.MainWeapon);
        }

        [TestMethod]
        public void MlistExchangeKeepsItsItems()
        {
            var read = RoundTrip(new MlistExchangePacket { ItemVNums = new List<short> { 1014, 2504, 5849 } });

            Assert.AreEqual(MlistType.Exchanges, read.Type);
            CollectionAssert.AreEqual(new short[] { 1014, 2504, 5849 }, read.ItemVNums);
            Assert.AreEqual((short)-100, read.EndOfList);
        }

        [TestMethod]
        public void MlistExchangeCostKeepsItsMaterials()
        {
            var read = RoundTrip(new MlistExchangeCostPacket
            {
                Amount = 10,
                Materials = new List<MlistMaterialSubPacket>
                {
                    new() { VNum = 1011, Amount = 40 },
                    new() { VNum = 2029, Amount = 20 },
                },
            });

            Assert.AreEqual(MlistType.ExchangeCost, read.Type);
            Assert.AreEqual((short)10, read.Amount);
            CollectionAssert.AreEqual(new[] { (1011, 40), (2029, 20) },
                read.Materials.Select(m => ((int)m.VNum, (int)m.Amount)).ToArray());
            Assert.AreEqual((short)-1, read.EndOfList);
        }

        [TestMethod]
        public void PdtseAsksForAnExchange()
        {
            var read = RoundTrip(new PdtsePacket { Type = PdtsePacketType.ShowExchange, VNum = 1014 });

            Assert.AreEqual(PdtsePacketType.ShowExchange, read.Type);
            Assert.AreEqual((short)1014, read.VNum);
        }

        [TestMethod]
        public void EInfoAmuletKeepsALimitedItem()
        {
            var read = RoundTrip(new EInfoAmuletPacket
            {
                ItemVNum = 347,
                IsLimited = true,
                LevelMinimum = 1,
                RemainingTime = 36000,
                Price = 120,
                Unknown3 = 2,
            });

            Assert.AreEqual(EInfoPacketType.Jewelery, read.Type);
            Assert.AreEqual((short)347, read.ItemVNum);
            Assert.IsTrue(read.IsLimited);
            Assert.AreEqual(36000L, read.RemainingHours);
            Assert.AreEqual(120L, read.Price);
            Assert.AreEqual((byte?)2, read.Unknown3);
        }

        [TestMethod]
        public void UmiKeepsEachBonusItem()
        {
            var read = RoundTrip(new UmiPacket
            {
                Items = new List<UmiSubPacket?>
                {
                    new() { ItemVNum = 5061, Time = 157 },
                    new() { ItemVNum = 5675, Time = -1 },
                },
            });

            CollectionAssert.AreEqual(new[] { (5061, 157), (5675, -1) },
                read.Items?.Select(i => ((int)(i?.ItemVNum ?? 0), i?.Time ?? 0)).ToArray());
        }

        [TestMethod]
        public void WopenExtendedKeepsItsWindow()
        {
            var read = RoundTrip(new WopenExtendedPacket { Type = WindowType.NosBazaar, Unknown1 = 9, Unknown2 = 1361 });

            Assert.AreEqual(WindowType.NosBazaar, read.Type);
            Assert.AreEqual((9, 1361, 0), (read.Unknown1, read.Unknown2, read.Unknown3));
        }

        [TestMethod]
        public void GbexKeepsTheBankAndTheGold()
        {
            var read = RoundTrip(new GbexPacket { BankGold = 25, Gold = 4397795, BankRank = BankRankType.Silver1, WithdrawalFee = 168000 });

            Assert.AreEqual((25L, 4397795L, BankRankType.Silver1, 168000L), (read.BankGold, read.Gold, read.BankRank, read.WithdrawalFee));
        }

        [TestMethod]
        public void EffSKeepsItsTarget()
        {
            var read = RoundTrip(new EffSPacket { EffectType = VisualType.Monster, VisualEntityId = 2895, Id = 256 });

            Assert.AreEqual((VisualType.Monster, 2895L, 256, 0), (read.EffectType, read.VisualEntityId, read.Id, read.Unknown));
        }

        [TestMethod]
        public void ComplKeepsTheCount()
        {
            var read = RoundTrip(new ServerComplPacket { VisualId = 1000001, Compliment = 9 });

            Assert.AreEqual((VisualType.Player, 1000001L, (short)9), (read.VisualType, read.VisualId, read.Compliment));
        }

        [TestMethod]
        public void ClientComplWritesThePlayerTypeBeforeTheId()
        {
            var packet = new NosCore.Packets.ClientPackets.Player.ComplPacket { CharacterId = 1000001 };

            Assert.AreEqual("compl 1 1000001", Serializer.Serialize(packet));
            Assert.AreEqual(1000001L, RoundTrip(packet).CharacterId);
        }

        [TestMethod]
        public void ServerQtHasNoField()
        {
            Assert.IsNotNull(RoundTrip(new ServerQtPacket()));
        }

        [TestMethod]
        public void FtptKeepsTheGauge()
        {
            var read = RoundTrip(new FtptPacket { Type = 7, Value = 12, Unknown = 101 });

            Assert.AreEqual((7, (int?)12, (int?)101), (read.Type, read.Value, read.Unknown));
        }

        [TestMethod]
        public void FtptHidingTheGaugeCarriesOnlyItsType()
        {
            var read = RoundTrip(new FtptPacket { Type = -1 });

            Assert.AreEqual((-1, (int?)null, (int?)null), (read.Type, read.Value, read.Unknown));
        }

        [TestMethod]
        public void Act6KeepsBothCamps()
        {
            var read = RoundTrip(new Act6Packet
            {
                Type = 2,
                Unknown = 0,
                FirstCampPercentage = 68,
                FirstCampMode = 0,
                FirstCampCurrentTime = 0,
                FirstCampTotalTime = 0,
                SecondCampPercentage = 100,
                SecondCampMode = 1,
                SecondCampCurrentTime = 3591,
                SecondCampTotalTime = 3600,
            });

            Assert.AreEqual(((byte?)68, (byte?)100, (byte?)1, (int?)3591, (int?)3600),
                (read.FirstCampPercentage, read.SecondCampPercentage, read.SecondCampMode, read.SecondCampCurrentTime, read.SecondCampTotalTime));
        }

        [TestMethod]
        public void BareAct6CarriesNothing()
        {
            var read = RoundTrip(new Act6Packet());

            Assert.IsNull(read.Type);
            Assert.IsNull(read.SecondCampTotalTime);
        }

        [TestMethod]
        public void RaidKeepsEveryMember()
        {
            var read = RoundTrip(new RaidPacket { Type = 0, Values = new List<long?> { 1000001, 1000002, 1000003 } });

            CollectionAssert.AreEqual(new long?[] { 1000001, 1000002, 1000003 }, read.Values);
        }

        [TestMethod]
        public void RaidWithOneValueReadsItBack()
        {
            var read = RoundTrip(new RaidPacket { Type = 2, Value = 1000001 });

            Assert.AreEqual((long?)1000001, read.Value);
        }

        [TestMethod]
        public void ClKeepsTheCamouflage()
        {
            var read = RoundTrip(new ClPacket { VisualId = 1000001, Camouflage = CamouflageType.Attacking, Invisible = true });

            Assert.AreEqual((1000001L, CamouflageType.Attacking, true), (read.VisualId, read.Camouflage, read.Invisible));
        }

        [TestMethod]
        public void EsfKeepsTheEvent()
        {
            Assert.AreEqual(EsfEventType.BushiKingDefence, RoundTrip(new EsfPacket { Event = EsfEventType.BushiKingDefence }).Event);
        }

        [TestMethod]
        public void ServerReinviteKeepsItsType()
        {
            Assert.AreEqual((byte)1, RoundTrip(new ServerPackets.Event.ReinvitePacket { Type = 1 }).Type);
        }

        [TestMethod]
        public void ClientReinviteKeepsItsType()
        {
            Assert.AreEqual((byte)1, RoundTrip(new ClientPackets.Event.ReinvitePacket { Type = 1 }).Type);
        }

        [TestMethod]
        public void ExchangeListKeepsEquipmentAndStacks()
        {
            var read = RoundTrip(new ServerExcListPacket
            {
                VisualType = VisualType.Player,
                VisualId = 1000001,
                Gold = 0,
                BankGold = 0,
                SubPackets = new List<ServerExcListSubPacket?>
                {
                    new() { ExchangeSlot = 0, PocketType = PocketType.Equipment, ItemVnum = 152, Unknown = 0, Unknown2 = 0 },
                    new() { ExchangeSlot = 8, PocketType = PocketType.Etc, ItemVnum = 2003, AmountOrRare = 20 },
                },
            });

            Assert.AreEqual(2, read.SubPackets?.Count);
            Assert.AreEqual((byte?)0, read.SubPackets?[0]?.Unknown2);
            Assert.AreEqual((short)20, read.SubPackets?[1]?.AmountOrRare);
            Assert.IsNull(read.SubPackets?[1]?.Unknown);
        }
    }
}
