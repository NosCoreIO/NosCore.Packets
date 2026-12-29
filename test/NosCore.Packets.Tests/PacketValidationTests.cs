//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Packets.ClientPackets.Event;
using NosCore.Packets.ClientPackets.Miniland;
using NosCore.Packets.ClientPackets.Player;
using NosCore.Packets.ClientPackets.Shops;
using NosCore.Packets.Enumerations;
using NosCore.Packets.Interfaces;

namespace NosCore.Packets.Tests
{
    [TestClass]
    public class PacketValidationTests
    {
        private static readonly IDeserializer Deserializer = new Deserializer(typeof(IPacket).Assembly.GetTypes()
            .Where(p => p.GetInterfaces().Contains(typeof(IPacket)) && p.IsClass && !p.IsAbstract).ToList());

        [TestMethod]
        [DataRow("put 1 3 0")]
        [DataRow("put 1 3 -5")]
        [DataRow("mvi 1 -1 1 3")]
        [DataRow("mvi 1 2 0 3")]
        [DataRow("mve 0 -1 0 3")]
        [DataRow("mve 0 1 0 -3")]
        [DataRow("deposit 1 2 0 4 0")]
        [DataRow("f_deposit 1 2 -1 4")]
        [DataRow("repos 2 0 4 0")]
        [DataRow("f_repos 2 -3 4")]
        [DataRow("withdraw 2 -1 0")]
        [DataRow("withdraw -2 1 0")]
        [DataRow("f_withdraw 2 0")]
        [DataRow("u_i 1 1 1 -1 0")]
        [DataRow("buy 2 1 -1 1")]
        [DataRow("walk -1 4 0 11")]
        [DataRow("u_as 1 4 -1")]
        [DataRow("rmvobj -1")]
        [DataRow("glmk")]
        [DataRow("%Familyinvite")]
        [DataRow("$Party")]
        [DataRow("Char_REN 1")]
        public void ANegativeSlotOrAmountOrAMissingNameIsRejected(string packet)
        {
            Assert.IsFalse(Deserializer.Deserialize(packet).IsValid, packet);
        }

        [TestMethod]
        [DataRow("put 1 3 2")]
        [DataRow("mvi 1 0 1 3")]
        [DataRow("mve 0 0 0 3")]
        [DataRow("deposit 1 2 5 4 0")]
        [DataRow("withdraw 2 1 0")]
        [DataRow("f_withdraw 2 1")]
        [DataRow("walk 12 4 0 11")]
        [DataRow("%Familyinvite Bob")]
        public void AnOrdinaryRequestStaysValid(string packet)
        {
            Assert.IsTrue(Deserializer.Deserialize(packet).IsValid, packet);
        }

        [TestMethod]
        public void TheMinigameWindowSendsItsActionAsAType()
        {
            var packet = (MinigamePacket)Deserializer.Deserialize("mg 8 3 3117 2");
            Assert.AreEqual(MinigamePacketType.OpenGiftBatch, packet.Type);
            Assert.IsTrue(packet.IsValid);
        }

        [TestMethod]
        public void AnUnknownProductionRequestIsRejected()
        {
            Assert.AreEqual(PdtsePacketType.ShowRecipe, ((PdtsePacket)Deserializer.Deserialize("pdtse 1 1012 0 0 0")).Type);
            Assert.IsFalse(Deserializer.Deserialize("pdtse 5 1012 0 0 0").IsValid);
        }

        [TestMethod]
        public void CookingStartsWithTheListMarkerAndEndsWithTheStationId()
        {
            var preview = (PdtsePacket)Deserializer.Deserialize("pdtse 1 2288");
            Assert.IsTrue(preview.IsValid);
            Assert.AreEqual(PdtsePacketType.ShowRecipe, preview.Type);
            Assert.IsFalse(preview.StartsCooking);
            Assert.IsNull(preview.CookingStationId);

            var start = (PdtsePacket)Deserializer.Deserialize("pdtse 0 2288 -200");
            Assert.IsTrue(start.IsValid);
            Assert.IsTrue(start.StartsCooking);
            Assert.IsNull(start.EquipmentPocket);
            Assert.IsNull(start.CookingStationId);

            var finish = (PdtsePacket)Deserializer.Deserialize("#pdtse^0^2288^0^0^1234567^0");
            Assert.IsTrue(finish.IsValid);
            Assert.IsFalse(finish.StartsCooking);
            Assert.AreEqual(1234567L, finish.CookingStationId);
            Assert.AreEqual((short)2288, finish.VNum);
        }

        [TestMethod]
        [DataRow("pdtse 1 2288 -200")]
        [DataRow("pdtse 0 2288 -200 ")]
        [DataRow("pdtse 0 2288 -200 1")]
        [DataRow("pdtse 0 2288 -200 -1")]
        [DataRow("pdtse 0 2288 -200 -1 1")]
        [DataRow("pdtse 0 2288 -200  1")]
        [DataRow("pdtse 0 2288 0 0 1234567")]
        [DataRow("pdtse 0 2288 0 0 1234567 invalid")]
        [DataRow("pdtse 0 2288 0 0 1234567 2")]
        [DataRow("pdtse 0 2288 0 0 1234567 0 1")]
        [DataRow("pdtse 0 2288 0 0 1234567 1")]
        [DataRow("pdtse 0 2288 0 1 1234567 0")]
        [DataRow("pdtse 0 2288 1 0 1234567 0")]
        [DataRow("pdtse 0 2288 0 0 -2 0")]
        public void OnlyTheCookingShapesAcceptTheMarkerOrStationId(string line)
        {
            Assert.IsFalse(Deserializer.Deserialize(line).IsValid, line);
        }

        [TestMethod]
        [DataRow("1 ", true)]
        [DataRow("0  ", false)]
        [DataRow("-1 ", null)]
        public void EquipmentAllowsTrailingSpacesAfterTheMaterialChoice(string flag, bool? expected)
        {
            var request = (PdtsePacket)Deserializer.Deserialize($"pdtse 0 4449 0 5 KeepOptions {flag}");
            Assert.IsTrue(request.IsValid);
            Assert.AreEqual(expected, request.UseLimitedMaterials);
        }

        [TestMethod]
        public void EquipmentRejectsAnotherFieldAfterTheMaterialChoice()
        {
            Assert.IsFalse(Deserializer.Deserialize("pdtse 0 4449 0 5 KeepOptions 1 0 ").IsValid);
        }

        [TestMethod]
        [DataRow(83)]
        [DataRow(256)]
        public void EquipmentRejectsAnUndefinedPocket(int pocket)
        {
            var request = (PdtsePacket)Deserializer.Deserialize($"pdtse 0 4449 {pocket} 5 1 0");
            Assert.IsFalse(request.IsValid);
            Assert.IsNull(request.EquipmentPocket);
        }

        [TestMethod]
        public void AButtonNameCannotReplaceTheEquipmentSlot()
        {
            Assert.ThrowsExactly<ArgumentException>(() => Deserializer.Deserialize("pdtse 0 4449 0 KeepOptions 0"));
        }

        [TestMethod]
        public void EquipmentStillAcceptsPocketAndButtonNames()
        {
            var request = (PdtsePacket)Deserializer.Deserialize("pdtse 0 4449 Equipment 5 KeepOptions 0");
            Assert.IsTrue(request.IsValid);
            Assert.AreEqual(PocketType.Equipment, request.EquipmentPocket);
            Assert.AreEqual(PdtseOption.KeepOptions, request.Option);
            Assert.IsNull(request.CookingStationId);
        }

        [TestMethod]
        public void CombinedButtonNamesCannotStandInForAStationId()
        {
            Assert.ThrowsExactly<ArgumentException>(() => Deserializer.Deserialize("pdtse 0 2288 0 0 KeepOptions,RandomOptions 0"));

            var request = (PdtsePacket)Deserializer.Deserialize("pdtse 0 2288 0 0 3 0");
            Assert.IsTrue(request.IsValid);
            Assert.AreEqual(3L, request.CookingStationId);
        }

        [TestMethod]
        public void AStationCanHaveTheSameNumberAsAProductionButton()
        {
            var request = (PdtsePacket)Deserializer.Deserialize("pdtse 0 2288 0 0 1 0");
            Assert.AreEqual(1L, request.CookingStationId);
            Assert.AreEqual(PdtseOption.KeepOptions, request.Option);
            Assert.IsFalse(Deserializer.Deserialize("pdtse 0 4449 0 5 3").IsValid);
            Assert.IsFalse(Deserializer.Deserialize("pdtse 0 4449 -201").IsValid);
        }

        [TestMethod]
        [DataRow("pdtse 0 4449 0 5 KeepOptions ", PdtseOption.KeepOptions, null)]
        [DataRow("pdtse 0 4449 0 5 KeepOptions   ", PdtseOption.KeepOptions, null)]
        [DataRow("pdtse 0 1012 -1 -1 -1 0", PdtseOption.None, false)]
        [DataRow("pdtse 0 1012 -1 -1 -1", PdtseOption.None, null)]
        public void EquipmentAllowsAnAbsentOptionOrMaterialChoice(string line, PdtseOption option, bool? limited)
        {
            var request = (PdtsePacket)Deserializer.Deserialize(line);
            Assert.IsTrue(request.IsValid, line);
            Assert.AreEqual(option, request.Option);
            Assert.AreEqual(limited, request.UseLimitedMaterials);
        }

        [TestMethod]
        public void AProductionRequestNamesThePieceOfEquipmentPutInTheWindow()
        {
            var sword = (PdtsePacket)Deserializer.Deserialize("pdtse 0 1012 0 7 0 0");
            Assert.AreEqual((PocketType.Equipment, (short)7), (sword.EquipmentPocket, sword.EquipmentSlot));

            var none = (PdtsePacket)Deserializer.Deserialize("pdtse 0 1012 -1 -1 0 0");
            Assert.IsTrue(none.IsValid);
            Assert.AreEqual(((PocketType?)null, (short?)null), (none.EquipmentPocket, none.EquipmentSlot));
        }

        [TestMethod]
        [DataRow("pdtse 0 1012 0 7 0", null)]
        [DataRow("pdtse 0 1012 0 7 0 0", false)]
        [DataRow("pdtse 0 1012 -1 -1 0 1", true)]
        public void AProductionRequestTellsWhichMaterialsToUse(string line, bool? limited)
        {
            Assert.AreEqual(limited, ((PdtsePacket)Deserializer.Deserialize(line)).UseLimitedMaterials);
        }

        [TestMethod]
        [DataRow("pdtse 0 4449 0 5 0", PdtseOption.None)]
        [DataRow("pdtse 0 4449 0 5 1", PdtseOption.KeepOptions)]
        [DataRow("pdtse 0 4449 0 5 2", PdtseOption.RandomOptions)]
        public void AProductionRequestTellsWhatBecomesOfTheOptions(string line, PdtseOption option)
        {
            Assert.AreEqual(option, ((PdtsePacket)Deserializer.Deserialize(line)).Option);
        }

        [TestMethod]
        public void TheTitleWindowTellsVisibilityFromEffect()
        {
            Assert.AreEqual(TitEqPacketType.ToggleVisibility, ((TitEqPacket)Deserializer.Deserialize("tit_eq 1 9300")).Mode);
            Assert.AreEqual(TitEqPacketType.ToggleEffect, ((TitEqPacket)Deserializer.Deserialize("tit_eq 2 9300")).Mode);
        }

        [TestMethod]
        public void TheTimeSpaceEntranceSendsItsButtonsAsFlags()
        {
            var packet = (TreqPacket)Deserializer.Deserialize("treq 10 12 1 0");
            Assert.IsTrue(packet.StartPress);
            Assert.IsFalse(packet.RecordPress);
        }

        [TestMethod]
        public void EquipmentInfoNamesThePocketItLooksIn()
        {
            Assert.AreEqual(EquipmentInfoType.Specialist, ((EquipmentInfoPacket)Deserializer.Deserialize("eqinfo 10 3")).Type);
            Assert.AreEqual(EquipmentInfoType.PartnerEquipment, ((EquipmentInfoPacket)Deserializer.Deserialize("eqinfo 7 1 12")).Type);
            var exchange = (EquipmentInfoPacket)Deserializer.Deserialize("eqinfo 5 2 1 4242");
            Assert.AreEqual(EquipmentInfoType.Exchange, exchange.Type);
            Assert.AreEqual(4242, exchange.ShopOwnerId);
            Assert.IsTrue(exchange.IsValid);
            var personalShop = (EquipmentInfoPacket)Deserializer.Deserialize("eqinfo 6 0 1 4242");
            Assert.AreEqual(EquipmentInfoType.PersonalShop, personalShop.Type);
            Assert.IsTrue(personalShop.IsValid);
            Assert.AreEqual(EquipmentInfoType.Warehouse, ((EquipmentInfoPacket)Deserializer.Deserialize("eqinfo 8 4")).Type);
            Assert.AreEqual(EquipmentInfoType.PartnerWarehouse, ((EquipmentInfoPacket)Deserializer.Deserialize("eqinfo 9 4")).Type);
            Assert.AreEqual(EquipmentInfoType.FamilyWarehouse, ((EquipmentInfoPacket)Deserializer.Deserialize("eqinfo 12 4")).Type);
        }
    }
}
