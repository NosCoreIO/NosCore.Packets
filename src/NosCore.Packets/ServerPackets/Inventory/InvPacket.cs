//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System.Collections.Generic;
using System.Linq;
using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ServerPackets.Inventory
{
    [PacketHeader("inv", Scope.InGame)]
    public class InvPacket : PacketBase
    {
        [PacketIndex(0)]
        public PocketType Type { get; set; }

        public List<IvnSubPacket>? IvnSubPackets { get; set; }

        [PacketIndex(1)]
        public List<IvnSubPacket>? WireSubPackets
        {
            get => IvnSubPackets?.Select(item => item.ShapedFor(Type, true)).ToList();
            set => IvnSubPackets = value;
        }
    }
}