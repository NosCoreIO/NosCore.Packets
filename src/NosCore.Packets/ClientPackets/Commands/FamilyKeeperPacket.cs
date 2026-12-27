//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;
using NosCore.Shared.Enumerations;
using System;
using System.Collections.Generic;

namespace NosCore.Packets.ClientPackets.Commands
{
    [PacketHeader("%Familykeeper", Scope.InGame | Scope.InTrade)]
    [PacketHeaderAlias("%Gardiendefamille", Flag = nameof(RegionType.FR))]
    [PacketHeaderAlias("%Familienverwalter", Flag = nameof(RegionType.DE))]
    [PacketHeaderAlias("%Guardiano", Flag = nameof(RegionType.IT))]
    [PacketHeaderAlias("%Familykeeper", Flag = nameof(RegionType.ES))]
    [PacketHeaderAlias("%Zarządca", Flag = nameof(RegionType.PL))]
    [PacketHeaderAlias("%Управляющий-назначить", Flag = nameof(RegionType.RU))]
    [PacketHeaderAlias("%Aileyöneticisi", Flag = nameof(RegionType.TR))]
    [PacketHeaderAlias("%Familykeeper", Flag = nameof(RegionType.CS))]
    [PacketHeaderAlias("%Family Keeper", Flag = nameof(RegionType.EN))]
    [PacketHeaderAlias("%Assistantdefamille Ecarter", Flag = nameof(RegionType.FR), FirstField = "Dismiss")]
    [PacketHeaderAlias("%Guardiano della Famiglia", Flag = nameof(RegionType.IT))]
    [PacketHeaderAlias("%administrador", Flag = nameof(RegionType.ES))]
    [PacketHeaderAlias("%Nombrar Gestor Familia", Flag = nameof(RegionType.ES), FirstField = "Appointment")]
    [PacketHeaderAlias("%Rechazar Gestor Familia", Flag = nameof(RegionType.ES), FirstField = "Dismiss")]
    [PacketHeaderAlias("%Aile Babası", Flag = nameof(RegionType.TR))]
    [PacketHeaderAlias("%Správce rodiny", Flag = nameof(RegionType.CS), FirstField = "Appointment")]
    [PacketHeaderAlias("%Správce rodiny Jmenování", Flag = nameof(RegionType.CS), FirstField = "Appointment")]
    [PacketHeaderAlias("%Správce rodiny Zamítnout", Flag = nameof(RegionType.CS), FirstField = "Dismiss")]
    [PacketHeaderAlias("%Propustit správce", Flag = nameof(RegionType.CS), FirstField = "Dismiss")]
    public class FamilyKeeperPacket : PacketBase
    {
        // The word each client language gives for the two actions, in its command list and in its family guide.
        private static readonly Dictionary<string, FamilyKeeperAction> Actions = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Appointment"] = FamilyKeeperAction.Appointment,
            ["Nomination"] = FamilyKeeperAction.Appointment,
            ["Ernennung"] = FamilyKeeperAction.Appointment,
            ["Nomina"] = FamilyKeeperAction.Appointment,
            ["Nombramiento"] = FamilyKeeperAction.Appointment,
            ["Atama"] = FamilyKeeperAction.Appointment,
            ["Jmenování"] = FamilyKeeperAction.Appointment,
            ["Dismiss"] = FamilyKeeperAction.Dismiss,
            ["Ecarter"] = FamilyKeeperAction.Dismiss,
            ["Ablehnen"] = FamilyKeeperAction.Dismiss,
            ["Caccia"] = FamilyKeeperAction.Dismiss,
            ["Rifiuta"] = FamilyKeeperAction.Dismiss,
            ["Rechazar"] = FamilyKeeperAction.Dismiss,
            ["Reddi"] = FamilyKeeperAction.Dismiss,
            ["Reddet"] = FamilyKeeperAction.Dismiss,
            ["Zamítnout"] = FamilyKeeperAction.Dismiss,
        };

        [PacketIndex(0)]
        public required string ActionWord { get; set; }

        [PacketIndex(1, IsOptional = true)]
        public string? CharacterName { get; set; }

        // A command typed without its words is read with none.
        public FamilyKeeperAction? Action => ActionWord is { } word && Actions.TryGetValue(word, out var action) ? action : null;
    }
}