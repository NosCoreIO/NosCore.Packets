//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System.ComponentModel.DataAnnotations;
using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;
using NosCore.Shared.Enumerations;

namespace NosCore.Packets.ServerPackets.Groups
{
    [PacketHeader("pinit_sub_packet", Scope.InGame)]
    public class PinitSubPacket : PacketBase
    {
        [PacketIndex(0)]
        public VisualType VisualType { get; set; }

        [PacketIndex(1)]
        [Range(0, long.MaxValue)]
        public long VisualId { get; set; }

        [PacketIndex(2)]
        public int GroupPosition { get; set; }

        [PacketIndex(3)]
        public byte Level { get; set; }

        [PacketIndex(4)]
        public string? Name { get; set; }

        [PacketIndex(5)]
        public int Unknown { get; set; } //TODO: Find what this is made for

        [PacketIndex(6)]
        public int VNum { get; set; }

        public GenderType Gender { get; set; }

        public bool IsPartner { get; set; }

        // A player's gender; a mate entry carries 1 for a partner and 0 for a pet instead.
        [PacketIndex(7)]
        public byte WireGender
        {
            get => VisualType == VisualType.Player ? (byte)Gender : (byte)(IsPartner ? 1 : 0);
            set
            {
                Gender = (GenderType)value;
                IsPartner = VisualType != VisualType.Player && value == 1;
            }
        }

        [PacketIndex(8)]
        public short Race { get; set; }

        [PacketIndex(9)]
        public short Morph { get; set; }

        [PacketIndex(10)]
        public byte HeroLevel { get; set; }
        // A player's entry carries two more fields than a pet's or a partner's, 0 on every traced line.
        [PacketIndex(11, IsOptional = true)]
        public int? Unknown2 { get; set; }
        [PacketIndex(12, IsOptional = true)]
        public int? Unknown3 { get; set; }
    }
}