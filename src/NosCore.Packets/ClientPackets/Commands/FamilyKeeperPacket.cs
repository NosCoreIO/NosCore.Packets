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
            ["Reddet"] = FamilyKeeperAction.Dismiss,
            ["Zamítnout"] = FamilyKeeperAction.Dismiss,
        };

        [PacketIndex(0)]
        public required string ActionWord { get; set; }

        [PacketIndex(1, IsOptional = true)]
        public string? CharacterName { get; set; }

        public FamilyKeeperAction? Action => Actions.TryGetValue(ActionWord, out var action) ? action : null;
    }
}