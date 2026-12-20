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

        public int VNum { get; set; }

        public GenderType Gender { get; set; }

        public bool IsPartner { get; set; }

        public short Race { get; set; }

        public short Morph { get; set; }

        public byte HeroLevel { get; set; }

        private bool IsPlayer => VisualType == VisualType.Player;

        // A player's entry has no vnum: its gender, class, morph and hero level take the fields a mate
        // uses for its vnum, partner flag, race and morph, and it ends with three 0 fields.
        [PacketIndex(6)]
        public int Field6
        {
            get => IsPlayer ? (int)Gender : VNum;
            set
            {
                if (IsPlayer)
                {
                    Gender = checked((GenderType)value);
                }
                else
                {
                    VNum = value;
                }
            }
        }

        [PacketIndex(7)]
        public short Field7
        {
            get => IsPlayer ? Race : (short)(IsPartner ? 1 : 0);
            set
            {
                if (IsPlayer)
                {
                    Race = value;
                }
                else
                {
                    IsPartner = value == 1;
                }
            }
        }

        [PacketIndex(8)]
        public short Field8
        {
            get => IsPlayer ? Morph : Race;
            set
            {
                if (IsPlayer)
                {
                    Morph = value;
                }
                else
                {
                    Race = value;
                }
            }
        }

        [PacketIndex(9)]
        public short Field9
        {
            get => IsPlayer ? HeroLevel : Morph;
            set
            {
                if (IsPlayer)
                {
                    HeroLevel = checked((byte)value);
                }
                else
                {
                    Morph = value;
                }
            }
        }

        [PacketIndex(10)]
        public byte Field10
        {
            get => IsPlayer ? (byte)0 : HeroLevel;
            set
            {
                if (!IsPlayer)
                {
                    HeroLevel = value;
                }
            }
        }

        [PacketIndex(11, IsOptional = true)]
        public int? Field11
        {
            get => IsPlayer ? 0 : null;
            set { }
        }

        [PacketIndex(12, IsOptional = true)]
        public int? Field12
        {
            get => IsPlayer ? 0 : null;
            set { }
        }
    }
}