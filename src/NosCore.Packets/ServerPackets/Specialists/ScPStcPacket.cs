//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.Specialists
{
    [PacketHeader("sc_p_stc", Scope.InGame)]
    public class ScPStcPacket : PacketBase
    {
        // Pet window pages beyond the first, ten pets a page.
        [PacketIndex(0)]
        public int ExtraPetPages { get; set; }

        // Partner slots beyond the base three.
        [PacketIndex(1)]
        public byte ExtraPartnerSlots { get; set; }
    }
}
