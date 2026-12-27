//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Packets.ClientPackets.Commands;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.Tests
{
    [TestClass]
    public class FamilyCommandAliasTests
    {
        private static readonly Deserializer Deserializer = new(new[]
        {
            typeof(FamilyHeadPacket),
            typeof(FamilyDeputyPacket),
            typeof(FamilyKeeperPacket),
            typeof(FamilyInvitePacket),
            typeof(FamilyLeavePacket),
            typeof(FamilyShoutPacket),
            typeof(FamilyDismissPacket),
            typeof(FamilyNoticePacket),
            typeof(FamilyTodayPacket),
            typeof(FamilyTitlePacket),
            typeof(FamilyGenderPacket),
        });

        [TestMethod]
        public void AKeeperCommandWithoutItsWordNamesNoAction()
        {
            var command = (FamilyKeeperPacket)Deserializer.Deserialize("%Familykeeper");

            Assert.IsNull(command.Action);
            Assert.IsFalse(command.IsValid);
        }

        [TestMethod]
        [DataRow("%Têtedefamille Buddy", typeof(FamilyHeadPacket))]
        [DataRow("%Capofamiglia Buddy", typeof(FamilyHeadPacket))]
        [DataRow("%Szef Buddy", typeof(FamilyHeadPacket))]
        [DataRow("%Ailereisi Buddy", typeof(FamilyHeadPacket))]
        [DataRow("%Familienvertreter Buddy", typeof(FamilyDeputyPacket))]
        [DataRow("%Ailetemsilcisi Buddy", typeof(FamilyDeputyPacket))]
        [DataRow("%Zarządca Buddy", typeof(FamilyKeeperPacket))]
        [DataRow("%Aileyöneticisi Buddy", typeof(FamilyKeeperPacket))]
        [DataRow("%Invitationdefamille Buddy", typeof(FamilyInvitePacket))]
        [DataRow("%Ailedaveti Buddy", typeof(FamilyInvitePacket))]
        [DataRow("%Congédefamille", typeof(FamilyLeavePacket))]
        [DataRow("%Esci", typeof(FamilyLeavePacket))]
        [DataRow("%Ailedençıkış", typeof(FamilyLeavePacket))]
        [DataRow("%Grido hello", typeof(FamilyShoutPacket))]
        [DataRow("%Aileçağrısı hello", typeof(FamilyShoutPacket))]
        [DataRow("%Caccia Buddy", typeof(FamilyDismissPacket))]
        [DataRow("%Ailedenatılma Buddy", typeof(FamilyDismissPacket))]
        [DataRow("%Familydismiss Buddy", typeof(FamilyDismissPacket))]
        [DataRow("%Avertissement hello", typeof(FamilyNoticePacket))]
        [DataRow("%Not hello", typeof(FamilyNoticePacket))]
        [DataRow("%Aujourd'hui hello", typeof(FamilyTodayPacket))]
        [DataRow("%Bugün hello", typeof(FamilyTodayPacket))]
        [DataRow("%Titre Buddy 2", typeof(FamilyTitlePacket))]
        [DataRow("%Tytuł Buddy 2", typeof(FamilyTitlePacket))]
        [DataRow("%Sexe 1", typeof(FamilyGenderPacket))]
        [DataRow("%Pohlaví 1", typeof(FamilyGenderPacket))]
        public void TheClientWordForEachLanguageReachesTheFamilyCommand(string packet, Type expected)
        {
            Assert.IsInstanceOfType(Deserializer.Deserialize(packet), expected);
        }
    

        [TestMethod]
        [DataRow("%Familykeeper Appointment Buddy", FamilyKeeperAction.Appointment)]
        [DataRow("%Familykeeper dismiss Buddy", FamilyKeeperAction.Dismiss)]
        [DataRow("%Gardiendefamille Nomination Buddy", FamilyKeeperAction.Appointment)]
        [DataRow("%Gardiendefamille Ecarter Buddy", FamilyKeeperAction.Dismiss)]
        [DataRow("%Familienverwalter Ernennung Buddy", FamilyKeeperAction.Appointment)]
        [DataRow("%Familienverwalter Ablehnen Buddy", FamilyKeeperAction.Dismiss)]
        [DataRow("%Guardiano nomina Buddy", FamilyKeeperAction.Appointment)]
        [DataRow("%Guardiano rifiuta Buddy", FamilyKeeperAction.Dismiss)]
        [DataRow("%Aileyöneticisi Atama Buddy", FamilyKeeperAction.Appointment)]
        [DataRow("%Aileyöneticisi Reddet Buddy", FamilyKeeperAction.Dismiss)]
        public void TheKeeperCommandCarriesTheActionAndTheMember(string line, FamilyKeeperAction action)
        {
            var packet = (FamilyKeeperPacket)Deserializer.Deserialize(line);
            Assert.AreEqual(action, packet.Action);
            Assert.AreEqual("Buddy", packet.CharacterName);
        }

        [TestMethod]
        public void AKeeperCommandWithoutAnActionNamesNone()
        {
            var packet = (FamilyKeeperPacket)Deserializer.Deserialize("%Familykeeper Buddy");
            Assert.IsNull(packet.Action);
            Assert.IsNull(packet.CharacterName);
        }

        [TestMethod]
        public void TheDeputyCommandCarriesTheMemberItReplaces()
        {
            var packet = (FamilyDeputyPacket)Deserializer.Deserialize("%Familydeputy Buddy Other");
            Assert.AreEqual("Buddy", packet.CharacterName);
            Assert.AreEqual("Other", packet.ReplacedCharacterName);
        }

        [TestMethod]
        public void TheFamilyNoticeKeepsEveryWord()
        {
            var packet = (FamilyNoticePacket)Deserializer.Deserialize("%Notice meet at the bank tonight");
            Assert.AreEqual("meet at the bank tonight", packet.Message);
        }

        [TestMethod]
        public void TheTitleCarriesTheMemberAndTheRank()
        {
            var packet = (FamilyTitlePacket)Deserializer.Deserialize("%Title Buddy 2");
            Assert.AreEqual("Buddy", packet.CharacterName);
            Assert.AreEqual((Enumerations.FamilyMemberRank)2, packet.Rank);
        }

        [TestMethod]
        public void TheGenderIsReadAsAGender()
        {
            var packet = (FamilyGenderPacket)Deserializer.Deserialize("%Gender 1");
            Assert.AreEqual(Enumerations.GenderType.Female, packet.Gender);
        }
    }
}
