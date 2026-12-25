//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.Player
{
    // The record box of the character window.
    [PacketHeader("scr", Scope.InGame)]
    public class ScrPacket : PacketBase
    {
        [PacketIndex(0)]
        public int Kills { get; set; }

        [PacketIndex(1)]
        public int Deaths { get; set; }

        [PacketIndex(2)]
        public int Compliments { get; set; }

        [PacketIndex(3)]
        public int MonthlyCombatPoints { get; set; }

        [PacketIndex(4)]
        public int CombatPointsLeft { get; set; }

        [PacketIndex(5)]
        public int Unknow { get; set; }
    }
}