//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Packets.Enumerations;
using NosCore.Packets.Interfaces;
using NosCore.Packets.ServerPackets.Groups;
using NosCore.Packets.ServerPackets.Inventory;
using NosCore.Packets.ServerPackets.Shop;
using NosCore.Packets.ServerPackets.UI;
using NosCore.Shared.Enumerations;
using System.Linq;

namespace NosCore.Packets.Tests
{
    [TestClass]
    public class ShopAndMateFieldTests
    {
        private static readonly IDeserializer Deserializer = new Deserializer(PacketCorpus.SerializableTypes.ToList());
        private static readonly ISerializer Serializer = new Serializer(PacketCorpus.SerializableTypes.ToList());

        [TestMethod]
        public void AWindowCarriesAFourthField()
        {
            Assert.AreEqual("wopen 28 9 1361 0",
                Serializer.Serialize(new WopenPacket { Type = WindowType.Production2, Argument = 9, Argument2 = 1361 }));
        }

        [TestMethod]
        public void TheBazaarWindowHasNoFourthField()
        {
            Assert.AreEqual("wopen 32 1 136",
                Serializer.Serialize(new WopenPacket { Type = WindowType.NosBazaar, Argument = 1, Argument2 = 136, Argument3 = null }));
        }

        [TestMethod]
        public void AClosingPlayerShopClearsItsOpenFlag()
        {
            Assert.AreEqual("shop 1 42 0 0",
                Serializer.Serialize(new ShopPacket { VisualType = VisualType.Player, VisualId = 42, IsOpen = false }));
            var read = (ShopPacket)Deserializer.Deserialize("shop 2 900 1 0 0 Market");
            Assert.IsTrue(read.IsOpen);
        }

        [TestMethod]
        public void ThePocketDecidesHowManyFieldsAnItemCarries()
        {
            static IvnSubPacket Item() => new() { Slot = 2, VNum = 1012, RareAmount = 5 };
            Assert.AreEqual("ivn 2 2.1012.5.0", Serializer.Serialize(new IvnPacket { Type = PocketType.Etc, IvnSubPackets = [Item()] }));
            Assert.AreEqual("inv 2 2.1012.5", Serializer.Serialize(new InvPacket { Type = PocketType.Etc, IvnSubPackets = [Item()] }));
            Assert.AreEqual("inv 6 2.1012.5.0.0", Serializer.Serialize(new InvPacket { Type = PocketType.Specialist, IvnSubPackets = [Item()] }));
            Assert.AreEqual("inv 0 2.1012.5.0.0.0.0", Serializer.Serialize(new InvPacket { Type = PocketType.Equipment, IvnSubPackets = [Item()] }));
        }

        [TestMethod]
        public void AMateEntryMarksAPartnerWhereAPlayerHasItsGender()
        {
            var partner = new PinitSubPacket
            {
                VisualType = VisualType.Npc, VisualId = 7, GroupPosition = 1, Level = 30, Name = "Partner", VNum = 317,
                IsPartner = true
            };
            Assert.AreEqual("pinit_sub_packet 2 7 1 30 Partner 0 317 1 0 0 0", Serializer.Serialize(partner));

            var pet = (PinitSubPacket)Deserializer.Deserialize("pinit_sub_packet 2 8 0 20 Pet 0 333 0 0 0 0");
            Assert.IsFalse(pet.IsPartner);
            var player = (PinitSubPacket)Deserializer.Deserialize("pinit_sub_packet 1 9 1 50 Player 0 1 2 0 0 0 0 0");
            Assert.AreEqual(GenderType.Female, player.Gender);
            Assert.IsFalse(player.IsPartner);
        }

        [TestMethod]
        public void APlayerEntryHasNoVnumAndEndsWithThreeZeros()
        {
            var player = new PinitSubPacket
            {
                VisualType = VisualType.Player, VisualId = 9, GroupPosition = 1, Level = 60, Name = "Player",
                Gender = GenderType.Female, Race = 2, Morph = 13, HeroLevel = 3
            };
            Assert.AreEqual("pinit_sub_packet 1 9 1 60 Player 0 1 2 13 3 0 0 0", Serializer.Serialize(player));

            var read = (PinitSubPacket)Deserializer.Deserialize("pinit_sub_packet 1 9 1 60 Player 0 1 2 13 3 0 0 0");
            Assert.AreEqual(GenderType.Female, read.Gender);
            Assert.AreEqual(2, read.Race);
            Assert.AreEqual(13, read.Morph);
            Assert.AreEqual(3, read.HeroLevel);
        }
    }
}
