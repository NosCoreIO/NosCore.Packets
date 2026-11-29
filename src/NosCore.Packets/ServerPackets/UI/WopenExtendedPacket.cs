//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.UI
{
    // The window form that leaves its first field empty: "wopen  27 0 0 0" after a production NPC's
    // m_list, "wopen  9 0 0 0" and "wopen  28 9 1361 0" (official EU traces, 2026-11-29). Only the window
    // type is known; the three numbers after it are 0 on every line but the two 28 ones.
    [PacketHeader("wopen", Scope.InGame, AllowDuplicateHeader = true)]
    public class WopenExtendedPacket : PacketBase
    {
        [PacketIndex(0)]
        public string ExtraSpace { get; set; } = string.Empty;

        [PacketIndex(1)]
        public WindowType Type { get; set; }

        [PacketIndex(2)]
        public int Unknown1 { get; set; }

        [PacketIndex(3)]
        public int Unknown2 { get; set; }

        [PacketIndex(4)]
        public int Unknown3 { get; set; }
    }
}
