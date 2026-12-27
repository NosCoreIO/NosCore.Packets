//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------


using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Packets.Attributes;
using NosCore.Packets.ClientPackets.Commands;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.Tests
{
    // The commands each client language lists in its help window and in its family guide, as they are typed there.
    [TestClass]
    public class ClientCommandListTests
    {
        private static readonly Type[] Commands = typeof(GroupInvitePacket).Assembly.GetTypes()
            .Where(type => type.Namespace == typeof(GroupInvitePacket).Namespace && typeof(PacketBase).IsAssignableFrom(type) && !type.IsAbstract).ToArray();

        private static readonly Deserializer Deserializer = new(Commands);
        private static readonly Serializer Serializer = new(Commands);

        [TestMethod]
        [DataRow("$Accompany Buddy", typeof(TimeSpaceInvitePacket))]
        [DataRow("$Invite Buddy", typeof(MinilandInvitePacket))]
        [DataRow("$Adding Buddy", typeof(FriendInvitePacket))]
        [DataRow("$Partylocation", typeof(PartyLocationPacket))]
        [DataRow("$Party Invite Buddy", typeof(GroupInvitePacket))]
        [DataRow("%Family Deputy Buddy", typeof(FamilyDeputyPacket))]
        [DataRow("%Family Head Buddy", typeof(FamilyHeadPacket))]
        [DataRow("%Family Invite Buddy", typeof(FamilyInvitePacket))]
        [DataRow("%Dismiss Buddy", typeof(FamilyDismissPacket))]
        [DataRow("%Leave", typeof(FamilyLeavePacket))]
        [DataRow("$Begleiten Buddy", typeof(TimeSpaceInvitePacket))]
        [DataRow("$Einladung Buddy", typeof(MinilandInvitePacket))]
        [DataRow("$Hinzufügen Buddy", typeof(FriendInvitePacket))]
        [DataRow("$Gruppenstandort", typeof(PartyLocationPacket))]
        [DataRow("$Gruppeneinladung Buddy", typeof(GroupInvitePacket))]
        [DataRow("%Familienvertreter Buddy", typeof(FamilyDeputyPacket))]
        [DataRow("%Familienoberhaupt Buddy", typeof(FamilyHeadPacket))]
        [DataRow("%Familieneinladung Buddy", typeof(FamilyInvitePacket))]
        [DataRow("%Familienentlassung Buddy", typeof(FamilyDismissPacket))]
        [DataRow("%Familienaustritt", typeof(FamilyLeavePacket))]
        [DataRow("$Accompagner Buddy", typeof(TimeSpaceInvitePacket))]
        [DataRow("$Inviter Buddy", typeof(MinilandInvitePacket))]
        [DataRow("$Ajouter Buddy", typeof(FriendInvitePacket))]
        [DataRow("$RalliementGroupe", typeof(PartyLocationPacket))]
        [DataRow("$Invitation de groupe Buddy", typeof(GroupInvitePacket))]
        [DataRow("%Assistantdefamille Buddy", typeof(FamilyDeputyPacket))]
        [DataRow("%Tetedefamille Buddy", typeof(FamilyHeadPacket))]
        [DataRow("%Invitationdefamille Buddy", typeof(FamilyInvitePacket))]
        [DataRow("%Rejetdefamille Buddy", typeof(FamilyDismissPacket))]
        [DataRow("%Congédefamille", typeof(FamilyLeavePacket))]
        [DataRow("$Accompagna Buddy", typeof(TimeSpaceInvitePacket))]
        [DataRow("$Invita Buddy", typeof(MinilandInvitePacket))]
        [DataRow("$Aggiungi Buddy", typeof(FriendInvitePacket))]
        [DataRow("$Posizione gruppo", typeof(PartyLocationPacket))]
        [DataRow("$Invita nel gruppo Buddy", typeof(GroupInvitePacket))]
        [DataRow("%Vicecapo Buddy", typeof(FamilyDeputyPacket))]
        [DataRow("%capo famiglia Buddy", typeof(FamilyHeadPacket))]
        [DataRow("%Invita in famiglia Buddy", typeof(FamilyInvitePacket))]
        [DataRow("%Allontana dalla famiglia Buddy", typeof(FamilyDismissPacket))]
        [DataRow("%Uscita dalla famiglia", typeof(FamilyLeavePacket))]
        [DataRow("$Dodaj Buddy", typeof(FriendInvitePacket))]
        [DataRow("$Party Buddy", typeof(GroupInvitePacket))]
        [DataRow("%Reprezentant rodziny Buddy", typeof(FamilyDeputyPacket))]
        [DataRow("%Familyhead Buddy", typeof(FamilyHeadPacket))]
        [DataRow("%Familyinvite Buddy", typeof(FamilyInvitePacket))]
        [DataRow("%Familydismiss Buddy", typeof(FamilyDismissPacket))]
        [DataRow("%Familyleave", typeof(FamilyLeavePacket))]
        [DataRow("$Acompañar Buddy", typeof(TimeSpaceInvitePacket))]
        [DataRow("$Invitación Buddy", typeof(MinilandInvitePacket))]
        [DataRow("$Añadir Buddy", typeof(FriendInvitePacket))]
        [DataRow("$Posición Grupo", typeof(PartyLocationPacket))]
        [DataRow("$Invitación Grupo Buddy", typeof(GroupInvitePacket))]
        [DataRow("%Representante Familia Buddy", typeof(FamilyDeputyPacket))]
        [DataRow("%Patriarca de Familia Buddy", typeof(FamilyHeadPacket))]
        [DataRow("%Invitación Familia Buddy", typeof(FamilyInvitePacket))]
        [DataRow("%Expulsión Familia Buddy", typeof(FamilyDismissPacket))]
        [DataRow("%Salida Familia", typeof(FamilyLeavePacket))]
        [DataRow("$Doprovázet Buddy", typeof(TimeSpaceInvitePacket))]
        [DataRow("$Pozvi Buddy", typeof(MinilandInvitePacket))]
        [DataRow("$Přidat Buddy", typeof(FriendInvitePacket))]
        [DataRow("$Pozice skupiny", typeof(PartyLocationPacket))]
        [DataRow("$Skupina pozvání Buddy", typeof(GroupInvitePacket))]
        [DataRow("%Zástupce rodiny Buddy", typeof(FamilyDeputyPacket))]
        [DataRow("%Hlava rodiny Buddy", typeof(FamilyHeadPacket))]
        [DataRow("%Rodina pozvání Buddy", typeof(FamilyInvitePacket))]
        [DataRow("%Vyhození Buddy", typeof(FamilyDismissPacket))]
        [DataRow("%Opustit", typeof(FamilyLeavePacket))]
        [DataRow("$Eşlik et Buddy", typeof(TimeSpaceInvitePacket))]
        [DataRow("$Davet Buddy", typeof(MinilandInvitePacket))]
        [DataRow("$Ekle Buddy", typeof(FriendInvitePacket))]
        [DataRow("$Grup Konumu", typeof(PartyLocationPacket))]
        [DataRow("$Grup Daveti Buddy", typeof(GroupInvitePacket))]
        [DataRow("%Aile Temsilcisi Buddy", typeof(FamilyDeputyPacket))]
        [DataRow("%Aile Reisi Buddy", typeof(FamilyHeadPacket))]
        [DataRow("%Aile Daveti Buddy", typeof(FamilyInvitePacket))]
        [DataRow("%Aileden Çıkarma Buddy", typeof(FamilyDismissPacket))]
        [DataRow("%Aileden Çıkma", typeof(FamilyLeavePacket))]
        [DataRow("%Family Deputy Buddy Other", typeof(FamilyDeputyPacket))]
        [DataRow("%Leavefamily Buddy", typeof(FamilyLeavePacket))]
        [DataRow("%Vicecapo della Famiglia Buddy Other", typeof(FamilyDeputyPacket))]
        [DataRow("%Capo della Famiglia Buddy", typeof(FamilyHeadPacket))]
        [DataRow("%Invito nella Famiglia Buddy", typeof(FamilyInvitePacket))]
        [DataRow("%Uscita dalla Famiglia Buddy", typeof(FamilyLeavePacket))]
        [DataRow("%Representante de familia Buddy Other", typeof(FamilyDeputyPacket))]
        [DataRow("%patriarca Buddy", typeof(FamilyHeadPacket))]
        [DataRow("%Pozvání do rodiny Buddy", typeof(FamilyInvitePacket))]
        [DataRow("%Vystoupit z rodiny Buddy", typeof(FamilyLeavePacket))]
        public void ACommandReachesItsPacketWithTheNamesTypedAfterIt(string line, Type expected)
        {
            var packet = Deserializer.Deserialize(line);

            Assert.IsInstanceOfType(packet, expected);
            var names = string.Join(' ', line.Split(' ').Where(word => word is "Buddy" or "Other"));
            var header = expected.GetCustomAttributes(typeof(PacketHeaderAttribute), false).Cast<PacketHeaderAttribute>().Single().Identification;
            Assert.AreEqual(expected == typeof(FamilyLeavePacket) ? header : $"{header} {names}".TrimEnd(), Serializer.Serialize(packet));
        }

        [TestMethod]
        [DataRow("%Family Keeper Appointment Buddy", FamilyKeeperAction.Appointment)]
        [DataRow("%Family Keeper Dismiss Buddy", FamilyKeeperAction.Dismiss)]
        [DataRow("%Familienverwalter Ernennung Buddy", FamilyKeeperAction.Appointment)]
        [DataRow("%Familienverwalter Ablehnen Buddy", FamilyKeeperAction.Dismiss)]
        [DataRow("%Gardiendefamille Nomination Buddy", FamilyKeeperAction.Appointment)]
        [DataRow("%Assistantdefamille Ecarter Buddy", FamilyKeeperAction.Dismiss)]
        [DataRow("%Guardiano nomina Buddy", FamilyKeeperAction.Appointment)]
        [DataRow("%Guardiano rifiuta Buddy", FamilyKeeperAction.Dismiss)]
        [DataRow("%Familykeeper Appointment Buddy", FamilyKeeperAction.Appointment)]
        [DataRow("%Familykeeper Dismiss Buddy", FamilyKeeperAction.Dismiss)]
        [DataRow("%Nombrar Gestor Familia Buddy", FamilyKeeperAction.Appointment)]
        [DataRow("%Rechazar Gestor Familia Buddy", FamilyKeeperAction.Dismiss)]
        [DataRow("%Správce rodiny Buddy", FamilyKeeperAction.Appointment)]
        [DataRow("%Propustit správce Buddy", FamilyKeeperAction.Dismiss)]
        [DataRow("%Aile Babası Atama Buddy", FamilyKeeperAction.Appointment)]
        [DataRow("%Aile Babası Reddi Buddy", FamilyKeeperAction.Dismiss)]
        [DataRow("%Guardiano della Famiglia Nomina Buddy", FamilyKeeperAction.Appointment)]
        [DataRow("%Guardiano della Famiglia Rifiuta Buddy", FamilyKeeperAction.Dismiss)]
        [DataRow("%administrador nombramiento Buddy", FamilyKeeperAction.Appointment)]
        [DataRow("%administrador rechazar Buddy", FamilyKeeperAction.Dismiss)]
        [DataRow("%Správce rodiny Jmenování Buddy", FamilyKeeperAction.Appointment)]
        [DataRow("%Správce rodiny Zamítnout Buddy", FamilyKeeperAction.Dismiss)]
        public void AKeeperCommandCarriesTheActionItsWordsName(string line, FamilyKeeperAction action)
        {
            var packet = (FamilyKeeperPacket)Deserializer.Deserialize(line);

            Assert.AreEqual(action, packet.Action);
            Assert.AreEqual("Buddy", packet.CharacterName);
        }

        [TestMethod]
        [DataRow("%Familyshout hello there")]
        [DataRow("%Familienruf hello there")]
        [DataRow("%Cridefamille hello there")]
        [DataRow("%Chiamata famiglia hello there")]
        [DataRow("%Llamada Familia hello there")]
        [DataRow("%Rodinná zpráva hello there")]
        [DataRow("%Aile Çağrısı hello there")]
        [DataRow("%Chiamata della Famiglia hello there")]
        [DataRow("%Rodzinna wiadka hello there")]
        [DataRow("%Volání rodiny hello there")]
        public void AShoutKeepsOnlyItsText(string line)
        {
            Assert.AreEqual("hello there", ((FamilyShoutPacket)Deserializer.Deserialize(line)).Message);
        }

        [TestMethod]
        public void AShorterCommandIsNotTakenForTheLongerOneItBegins()
        {
            Assert.AreEqual("Grupos", ((MinilandInvitePacket)Deserializer.Deserialize("12 $Invitación Grupos")).CharacterName);
            Assert.AreEqual("Buddy", ((GroupInvitePacket)Deserializer.Deserialize("12 $Invitación Grupo Buddy")).CharacterName);
        }
    }
}
