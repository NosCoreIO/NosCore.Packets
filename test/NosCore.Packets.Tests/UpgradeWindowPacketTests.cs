//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Packets.ClientPackets.Player;
using NosCore.Packets.Enumerations;
using NosCore.Packets.ServerPackets.Inventory;
using NosCore.Packets.ServerPackets.Shop;

namespace NosCore.Packets.Tests
{
    [TestClass]
    public class UpgradeWindowPacketTests
    {
        private static readonly Deserializer Deserializer = new(new[] { typeof(UpgradePacket), typeof(PrgbPacket), typeof(PrfixPacket) });
        private static readonly Serializer Serializer = new(new[]
        {
            typeof(PaSucPacket), typeof(PaFixPacket), typeof(PaCompl2Packet), typeof(SuSucPacket), typeof(RuSucPacket), typeof(PrgbPacket), typeof(UpgradePacket),
            typeof(ZiSucPacket), typeof(ShopContPacket), typeof(RInfoPacket)
        });

        [TestMethod]
        [DataRow("up_gr 95 0 12 -1", UpgradePacketType.UpgradeFairy, -1)]
        [DataRow("up_gr 104 0 12 121", UpgradePacketType.UpgradeShell, 121)]
        [DataRow("up_gr 105 0 12 0", UpgradePacketType.EngraveShell, 0)]
        [DataRow("up_gr 41 0 12 1 0", UpgradePacketType.PerfectSp, 0)]
        [DataRow("up_gr 106 0 12 1 9", UpgradePacketType.PerfectSpDivine, 9)]
        public void AnUpgradeSendsBackTheArgumentOfItsWindow(string line, UpgradePacketType type, int argument)
        {
            var packet = (UpgradePacket)Deserializer.Deserialize(line);

            Assert.AreEqual((type, PocketType.Equipment, (short)12), (packet.UpgradeType, packet.InventoryType, packet.Slot));
            Assert.AreEqual((short)argument, packet.WindowArgument);
            Assert.IsNull(packet.InventoryType2);
            Assert.AreEqual(line, Serializer.Serialize(packet));
        }

        [TestMethod]
        [DataRow(PerfumeAnswer.Refused, null, "r_info 0 1")]
        [DataRow(PerfumeAnswer.Accepted, null, "r_info 0 2")]
        [DataRow(PerfumeAnswer.Accepted, 45, "r_info 0 2 45")]
        public void ThePerfumeWindowIsAnsweredWithTheItemsLevelWhenItDiffers(PerfumeAnswer answer, int? level, string line)
        {
            Assert.AreEqual(line, Serializer.Serialize(new RInfoPacket { Answer = answer, ItemLevel = (byte?)level }));
        }

        [TestMethod]
        [DataRow("up_gr 8 0 12 0 13 0", UpgradePacketType.SumResistance, 0)]
        [DataRow("up_gr 107 0 12 0 13 9", UpgradePacketType.SumResistanceBlessed, 9)]
        public void ACombinationNamesBothItemsBeforeTheArgument(string line, UpgradePacketType type, int argument)
        {
            var packet = (UpgradePacket)Deserializer.Deserialize(line);

            Assert.AreEqual((type, (short)12, (byte?)13, (short?)argument), (packet.UpgradeType, packet.Slot, packet.Slot2, packet.WindowArgument));
        }

        [TestMethod]
        public void AnEnchantmentNamesTheOptionItKeeps()
        {
            var packet = (UpgradePacket)Deserializer.Deserialize("up_gr 96 0 7 0 1002 3");

            Assert.AreEqual((short)1002, packet.WindowArgument);
            Assert.AreEqual((byte)3, packet.KeptOption);
        }

        [TestMethod]
        public void ARuneCarvingNamesItsActionThenTheGear()
        {
            var packet = (UpgradePacket)Deserializer.Deserialize("up_gr 86 4 0 9 1 0");

            Assert.AreEqual(RuneAction.CarveWithFortuneScroll, packet.RuneAction);
            Assert.AreEqual(PocketType.Equipment, packet.InventoryType);
            Assert.AreEqual((short)9, packet.Slot);
            Assert.AreEqual((short)0, packet.WindowArgument);
        }

        [TestMethod]
        [DataRow("up_gr 20 0 7 1 5 1", UpgradePacketType.UpgradeItemProtected, 5, true)]
        [DataRow("up_gr 43 0 7 1 0 0", UpgradePacketType.UpgradeItemGoldScroll, 0, false)]
        [DataRow("up_gr 25 0 7 1 0 1", UpgradePacketType.UpgradeSpProtected, 0, true)]
        public void AnUpgradeSaysWhetherItRepeats(string line, UpgradePacketType type, int argument, bool repeats)
        {
            var packet = (UpgradePacket)Deserializer.Deserialize(line);

            Assert.AreEqual((type, PocketType.Equipment, (short)7), (packet.UpgradeType, packet.InventoryType, packet.Slot));
            Assert.AreEqual(((short?)1, (short?)argument, (bool?)repeats), (packet.Amount, packet.WindowArgument, packet.RepeatUntilSuccess));
            Assert.IsNull(packet.InventoryType2);
            Assert.AreEqual(line, Serializer.Serialize(packet));
        }

        [TestMethod]
        public void AnEventCardUpgradeNamesOnlyTheCard()
        {
            var packet = (UpgradePacket)Deserializer.Deserialize("up_gr 35 0 1 1");

            Assert.AreEqual(((short)1, (short?)1), (packet.Slot, packet.Amount));
            Assert.IsNull(packet.RepeatUntilSuccess);
        }

        [TestMethod]
        public void ABetNamesTheRarityItStopsAt()
        {
            var packet = (UpgradePacket)Deserializer.Deserialize("up_gr 21 0 6 5 7");

            Assert.AreEqual((PocketType.Equipment, (short)6), (packet.InventoryType, packet.Slot));
            Assert.AreEqual(((short?)5, (byte?)7), (packet.WindowArgument, packet.TargetRarity));
            Assert.IsNull(packet.Slot2);
            Assert.AreEqual("up_gr 21 0 6 5 7", Serializer.Serialize(packet));
        }

        [TestMethod]
        public void TheBetWindowShowsTheOptions()
        {
            Assert.AreEqual("zi_suc 1 0 7 2 1.1.82.0 2.11.14.0", Serializer.Serialize(new ZiSucPacket
            {
                State = OptionWindowState.Current, IsArmor = false, Level = 7, OptionCount = 2,
                Options =
                [
                    new EInfoShellOptionSubPacket { Level = 1, Type = 1, Value = 82 },
                    new EInfoShellOptionSubPacket { Level = 2, Type = 11, Value = 14 }
                ]
            }));
            Assert.AreEqual("zi_suc -3", Serializer.Serialize(new ZiSucPacket { State = OptionWindowState.Unchanged }));
        }

        [TestMethod]
        public void AFailedCardUpgradeCanGoOn()
        {
            Assert.AreEqual("shop_cont 2", Serializer.Serialize(new ShopContPacket { Type = ShopContType.SpecialistUpgrade }));
        }

        [TestMethod]
        public void ASumStillNamesItsSecondItem()
        {
            var packet = (UpgradePacket)Deserializer.Deserialize("up_gr 8 0 1 0 2");

            Assert.AreEqual(PocketType.Equipment, packet.InventoryType2);
            Assert.AreEqual((byte)2, packet.Slot2);
            Assert.IsNull(packet.WindowArgument);
        }

        [TestMethod]
        public void ACellonNamesTheJewelThenTheStackItComesFrom()
        {
            var packet = (UpgradePacket)Deserializer.Deserialize("up_gr 3 0 0 4 1 1 7 29");

            Assert.AreEqual((PocketType.Equipment, (short)4), (packet.InventoryType, packet.Slot));
            Assert.AreEqual((PocketType.Main, (byte)7, (short)29), (packet.CellonInventoryType, packet.CellonSlot, packet.CellonAmount));
            Assert.AreEqual("up_gr 3 0 0 4 1 1 7 29", Serializer.Serialize(packet));
        }

        [TestMethod]
        public void TheEnchantmentChoiceAndTheLockNameTheFairy()
        {
            var choice = (PrgbPacket)Deserializer.Deserialize("prgb 0 7 1");
            var fixedOption = (PrfixPacket)Deserializer.Deserialize("prfix 7 0");

            Assert.AreEqual((PocketType.Equipment, (short)7, EnchantmentChoice.After), (choice.Pocket, choice.Slot, choice.Choice));
            Assert.AreEqual(((short)7, (byte)0), (fixedOption.Slot, fixedOption.OptionIndex));
        }

        [TestMethod]
        public void AFairyWindowShowsItsOptionsWithTheirTrend()
        {
            Assert.AreEqual("pa_suc 2 2 3.1.40.1 12.6.30.2", Serializer.Serialize(new PaSucPacket
            {
                State = OptionWindowState.Result,
                OptionCount = 2,
                Options =
                [
                    new FairyRollOptionSubPacket { Level = 3, Type = 1, Value = 400, Trend = OptionTrend.Higher },
                    new FairyRollOptionSubPacket { Level = 2, IsLocked = true, Type = 6, Value = 30, Trend = OptionTrend.Unchanged }
                ]
            }));
            Assert.AreEqual("pa_suc -1", Serializer.Serialize(new PaSucPacket { State = OptionWindowState.Reset }));
        }

        [TestMethod]
        public void AShellWindowEndsWithTheShareOfTheSuccessRateLeft()
        {
            Assert.AreEqual("su_suc 1 0 3 1 4.1.120.2 90", Serializer.Serialize(new SuSucPacket
            {
                State = OptionWindowState.Current,
                IsArmor = false,
                Level = 3,
                OptionCount = 1,
                Options = [new EInfoShellOptionSubPacket { Level = 4, Type = 1, Value = 120, UpgradeCount = 2 }],
                SuccessShare = 90
            }));
        }

        [TestMethod]
        public void ARuneIsWrittenDotted()
        {
            Assert.AreEqual("ru_suc 1 3.1.80.0.1 2653 2411 4", Serializer.Serialize(new RuSucPacket
            {
                IsUpgrade = true,
                Rune = new EInfoRuneSubPacket { Type = 3, SubType = 1, FirstData = 20, SecondData = 0, Level = 1 },
                Message = (Game18NConstString)2653,
                ItemVNum = 2411,
                Level = 4
            }));
        }

        [TestMethod]
        public void AQuestionCarriesThePacketOfItsYes()
        {
            Assert.AreEqual("pa_compl2 3 1 40 #prgb^0^7^1 2718", Serializer.Serialize(new PaCompl2Packet
            {
                OptionLevel = 3,
                OptionType = 1,
                OptionValue = 400,
                YesPacket = new PrgbPacket { Pocket = PocketType.Equipment, Slot = 7, Choice = EnchantmentChoice.After },
                Message = (Game18NConstString)2718
            }));
        }
    }
}
