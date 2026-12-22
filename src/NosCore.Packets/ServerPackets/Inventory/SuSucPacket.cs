//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System.Collections.Generic;
using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.Inventory
{
    // Fills the shell upgrade and engraving windows.
    [PacketHeader("su_suc", Scope.InGame)]
    public class SuSucPacket : PacketBase
    {
        [PacketIndex(0)]
        public OptionWindowState State { get; set; }

        [PacketIndex(1, IsOptional = true)]
        public bool? IsArmor { get; set; }

        [PacketIndex(2, IsOptional = true)]
        public byte? Level { get; set; }

        [PacketIndex(3, IsOptional = true)]
        public byte? OptionCount { get; set; }

        [PacketIndex(4, IsOptional = true)]
        public List<EInfoShellOptionSubPacket>? Options { get; set; }

        // The part of the success rate the grades that can still rise hold: 100 while every one of them is open.
        [PacketIndex(5, IsOptional = true)]
        public byte? SuccessShare { get; set; }
    }
}
