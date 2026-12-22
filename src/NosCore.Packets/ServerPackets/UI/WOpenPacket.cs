//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.UI
{
    [PacketHeader("wopen", Scope.InGame, AllowDuplicateHeader = true)]
    public class WopenPacket : PacketBase
    {
        [PacketIndex(0)]
        public WindowType Type { get; set; }

        // Negative when a limited scroll opened the window, which then only takes bound gear.
        [PacketIndex(1)]
        public short Argument { get; set; }

        [PacketIndex(2)]
        // The NosBazaar window puts the hours left on the merchant medal here, up to 720.
        public int Argument2 { get; set; }

        // Every window but the NosBazaar carries a fourth field, 0 on every traced line.
        [PacketIndex(3, IsOptional = true)]
        public int? Argument3 { get; set; } = 0;
    }
}