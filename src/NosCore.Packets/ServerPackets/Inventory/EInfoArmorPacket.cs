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
    // Answer to eqinfo for an armour.
    [PacketHeader("e_info", Scope.InGame, AllowDuplicateHeader = true)]
    public class EInfoArmorPacket : PacketBase
    {
        [PacketIndex(0)]
        public EInfoPacketType Type { get; set; } = EInfoPacketType.Armor;

        public short ItemVNum { get; set; }

        public bool IsLimited { get; set; }

        [PacketIndex(1)]
        public short WireItemVNum
        {
            get => LimitedItem.ToWire(ItemVNum, IsLimited);
            set
            {
                ItemVNum = LimitedItem.VNum(value);
                IsLimited = LimitedItem.IsLimited(value);
            }
        }

        [PacketIndex(2)]
        public short Rare { get; set; }

        [PacketIndex(3)]
        public byte Upgrade { get; set; }

        [PacketIndex(4)]
        public bool IsFixed { get; set; }

        [PacketIndex(5)]
        public byte LevelMinimum { get; set; }

        [PacketIndex(6)]
        public short CloseDefence { get; set; }

        [PacketIndex(7)]
        public short DistanceDefence { get; set; }

        [PacketIndex(8)]
        public short MagicDefence { get; set; }

        [PacketIndex(9)]
        public short DefenceDodge { get; set; }

        [PacketIndex(10)]
        public long Price { get; set; }

        // -1 on every traced line.
        [PacketIndex(11)]
        public short Unknown { get; set; } = -1;

        [PacketIndex(12)]
        public short ShellRarity { get; set; }

        [PacketIndex(13)]
        public long BoundCharacterId { get; set; }

        [PacketIndex(14)]
        public byte ShellOptionCount { get; set; }

        // The highest level the shell can reach times ten plus its level, negative once its last level was dissolved.
        [PacketIndex(15)]
        public short ShellLevel { get; set; }

        [PacketIndex(16, IsOptional = true)]
        public List<EInfoShellOptionSubPacket>? ShellOptions { get; set; }

        // The rune section is only on the line of an item with runes.
        [PacketIndex(17, IsOptional = true)]
        public byte? RuneUpgrade { get; set; }

        [PacketIndex(18, IsOptional = true)]
        public bool? IsRuneDamaged { get; set; }

        [PacketIndex(19, IsOptional = true)]
        public byte? RuneCount { get; set; }

        [PacketIndex(20, IsOptional = true)]
        public List<EInfoRuneSubPacket>? Runes { get; set; }

        // Out of 1000, drawn as the pity gauge bar in the window's top corner; 0 draws none.
        [PacketIndex(21)]
        public short PityGauge { get; set; }
    }
}
