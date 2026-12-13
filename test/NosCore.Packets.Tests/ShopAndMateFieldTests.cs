//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Packets.Enumerations;
using NosCore.Packets.Interfaces;
using NosCore.Packets.ServerPackets.Groups;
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
            var player = (PinitSubPacket)Deserializer.Deserialize("pinit_sub_packet 1 9 1 50 Player 0 0 1 0 0 0 0 0");
            Assert.AreEqual(GenderType.Female, player.Gender);
            Assert.IsFalse(player.IsPartner);
        }
    }
}
