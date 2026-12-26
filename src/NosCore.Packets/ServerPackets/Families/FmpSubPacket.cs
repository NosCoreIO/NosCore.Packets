//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;

namespace NosCore.Packets.ServerPackets.Families
{
    public class FmpSubPacket : PacketBase
    {
        [PacketIndex(0)]
        public short ItemVNum { get; set; }

        // A FamilyRewardState, except for the FXP Booster (9757): the hours it still runs, which the client
        // shows as days from 24 on.
        [PacketIndex(1)]
        public short Value { get; set; }
    }
}
