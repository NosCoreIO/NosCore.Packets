//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Packets.ClientPackets.Parcel;
using NosCore.Packets.Enumerations;
using NosCore.Packets.ServerPackets.Parcel;

namespace NosCore.Packets.Tests
{
    [TestClass]
    public class NotePacketTests
    {
        private static readonly Serializer Serializer = new(new[] { typeof(PostPacket), typeof(PstClientPacket) });

        private static readonly Deserializer Deserializer = new(new[] { typeof(PostPacket), typeof(PstClientPacket) });

        [TestMethod]
        public void ASentNoteKeepsTheSpacesOfItsTitle()
        {
            var packet = (PstClientPacket)Deserializer.Deserialize("pst 1 2 0 0 0 Bob Good\vmorning See\vyou\vsoon");

            Assert.AreEqual(("Bob", "Good morning", "See you soon"), (packet.ReceiverName, packet.Title, packet.Text));
        }

        [TestMethod]
        public void ASentNoteWritesTheSpacesOfItsTitleAsTheClientDoes()
        {
            Assert.AreEqual("pst 1 2 0 0 0 Bob Good\vmorning See\vyou\vsoon", Serializer.Serialize(new PstClientPacket
            {
                ActionType = PostActionType.Send, Type = MailBoxType.Sent, Id = 0, Unknow1 = 0, Unknow2 = 0, ReceiverName = "Bob",
                Title = "Good morning", Text = "See you soon"
            }));
        }

        [TestMethod]
        public void AListedNoteWritesTheSpacesOfItsTitleAsVerticalTabs()
        {
            var listed = new PostPacket
            {
                Type = PostPacketType.Listed, PostType = MailBoxType.Received, Id = 7, DateTime = "2611150101", SenderName = "Alice",
                Title = "Good morning"
            };

            Assert.AreEqual("post 1 1 7 0 0 2611150101 Alice Good\vmorning", Serializer.Serialize(listed));
            Assert.AreEqual("Good morning", ((PostPacket)Deserializer.Deserialize(Serializer.Serialize(listed))).Title);
        }

        [TestMethod]
        public void AnOpenedNoteWritesTheSpacesOfItsTitleAndMessageAsVerticalTabs()
        {
            StringAssert.EndsWith(Serializer.Serialize(new PostPacket
            {
                Type = PostPacketType.Opened, PostType = MailBoxType.Received, Id = 7, SenderName = "Alice", Title = "Good morning",
                Message = "See you at noon", PostSubPacket = new PostSubPacket { Equipment = new() }
            }), " Alice Good\vmorning See\vyou\vat\vnoon");
        }
    }
}
