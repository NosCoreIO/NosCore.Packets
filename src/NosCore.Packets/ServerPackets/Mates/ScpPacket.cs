//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.Mates
{
    /// <summary>
    ///     Packets for pets
    /// </summary>
    [PacketHeader("sc_p", Scope.InGame)]
    public class ScpPacket : PacketBase
    {
        [PacketIndex(0)]
        public long PetId { get; set; }

        [PacketIndex(1)]
        public long NpcMonsterVNum { get; set; }

        [PacketIndex(2)]
        public long TransportId { get; set; }

        [PacketIndex(3)]
        public short Level { get; set; }

        [PacketIndex(4)]
        public short Loyalty { get; set; }

        [PacketIndex(5)]
        public long Experience { get; set; }

        [PacketIndex(6)]
        public AttackType AttackClass { get; set; }

        [PacketIndex(7)]
        public long AttackUpgrade { get; set; }

        [PacketIndex(8)]
        public long DamageMinimum { get; set; }

        [PacketIndex(9)]
        public long DamageMaximum { get; set; }

        [PacketIndex(10)]
        public long Concentrate { get; set; }

        [PacketIndex(11)]
        public long CriticalChance { get; set; }

        [PacketIndex(12)]
        public long CriticalRate { get; set; }

        [PacketIndex(13)]
        public long DefenceUpgrade { get; set; }

        [PacketIndex(14)]
        public long CloseDefence { get; set; }

        [PacketIndex(15)]
        public long DefenceDodge { get; set; }

        [PacketIndex(16)]
        public long DistanceDefence { get; set; }

        [PacketIndex(17)]
        public long DistanceDefenceDodge { get; set; }

        [PacketIndex(18)]
        public long MagicDefence { get; set; }

        [PacketIndex(19)]
        public long Element { get; set; }

        [PacketIndex(20)]
        public long FireResistance { get; set; }

        [PacketIndex(21)]
        public long WaterResistance { get; set; }

        [PacketIndex(22)]
        public long LightResistance { get; set; }

        [PacketIndex(23)]
        public long DarkResistance { get; set; }

        [PacketIndex(24)]
        public long Hp { get; set; }

        [PacketIndex(25)]
        public long MaxHp { get; set; }

        [PacketIndex(26)]
        public long Mp { get; set; }

        [PacketIndex(27)]
        public long MaxMp { get; set; }

        [PacketIndex(28)]
        public bool IsTeamMember { get; set; }

        [PacketIndex(29)]
        public long XpLoad { get; set; }

        [PacketIndex(30)]
        public bool CanPickUp { get; set; }

        [PacketIndex(31)]
        public string? Name { get; set; }

        [PacketIndex(32)]
        public bool IsSummonable { get; set; }

        // 33 to 39 are always sent; with only 33 fields the client's pet window shows no pictures.
        [PacketIndex(33)]
        public long Unknow2 { get; set; }

        // 1, 2 or 3 depending on the pet (the same value as the pet's in packet field after Unknow6).
        [PacketIndex(34)]
        public long Unknow3 { get; set; }

        [PacketIndex(35)]
        public long Unknow4 { get; set; }

        [PacketIndex(36)]
        public long Unknow5 { get; set; }

        [PacketIndex(37)]
        public long Unknow6 { get; set; }

        [PacketIndex(38)]
        public long Unknow7 { get; set; }

        // 1 for every pet seen so far.
        [PacketIndex(39)]
        public long Unknow8 { get; set; }
    }
}