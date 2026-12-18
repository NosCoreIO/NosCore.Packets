//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System.ComponentModel.DataAnnotations;
using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.ClientPackets.Bazaar
{
    [PacketHeader("c_mod", Scope.InGame)]
    public class CModPacket : PacketBase
    {
        // The current client sends two fields before the listing, "0 1" when a price is changed from the
        // Administration tab; what they carry is not known.
        [PacketIndex(0)]
        public byte Unknown { get; set; }

        [PacketIndex(1)]
        public byte Unknown2 { get; set; }

        [PacketIndex(2)]
        public long BazaarId { get; set; }

        [PacketIndex(3)]
        public short VNum { get; set; }

        [PacketIndex(4)]
        [Range(1, short.MaxValue)]
        public short Amount { get; set; }

        [PacketIndex(5)]
        [Range(1, long.MaxValue)]
        public long NewPrice { get; set; }
    }
}
