//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Enumerations;
using NosCore.Packets.Attributes;

namespace NosCore.Packets.ServerPackets.Inventory
{
    public class IvnSubPacket : PacketBase
    {
        [PacketIndex(0)]
        public short Slot { get; set; }

        public short VNum { get; set; }

        public bool IsLimited { get; set; }

        [PacketIndex(1)]
        public short WireVNum
        {
            get => LimitedItem.ToWire(VNum, IsLimited);
            set
            {
                VNum = LimitedItem.VNum(value);
                IsLimited = LimitedItem.IsLimited(value);
            }
        }

        [PacketIndex(2)]
        public short RareAmount { get; set; }

        // Main, Etc and Raid items carry one more field after the amount; a mount carries none.
        [PacketIndex(3, IsOptional = true)]
        public short? UpgradeDesign { get; set; } = 0;

        // Specialist cards and costumes stop after this one; equipment carries the last two as well.
        [PacketIndex(4, IsOptional = true)]
        public byte? SecondUpgrade { get; set; } = 0;

        [PacketIndex(5, IsOptional = true)]
        public byte? RuneLevel { get; set; } = 0;

        [PacketIndex(6, IsOptional = true)]
        public short? ShellLevel { get; set; } = 0;

        // Equipment carries all seven fields, specialist cards and costumes five, and the other pockets four in a
        // one-slot ivn and three in a whole-pocket inv. The fields the pocket does not carry are cleared in place.
        internal IvnSubPacket ShapedFor(PocketType type, bool wholePocket)
        {
            var shaped = this;
            if (type == PocketType.Equipment)
            {
                return shaped;
            }

            shaped.RuneLevel = null;
            shaped.ShellLevel = null;
            if (type is PocketType.Specialist or PocketType.Costume)
            {
                return shaped;
            }

            shaped.SecondUpgrade = null;
            if (wholePocket)
            {
                shaped.UpgradeDesign = null;
            }

            return shaped;
        }
    }
}