//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System.Collections.Generic;
using System.Linq;
using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;
using NosCore.Shared.Enumerations;

namespace NosCore.Packets.ServerPackets.Login
{
    [PacketHeader("NsTeST", Scope.OnLoginScreen)]
    public class NsTestPacket : PacketBase
    {
        [PacketIndex(0)]
        public string LeadingBlank { get; set; } = string.Empty;

        [PacketIndex(1)]
        public RegionType RegionType { get; set; }

        [PacketIndex(2)]
        public string? AccountName { get; set; }

        [PacketIndex(3, IsOptional = true)]
        public int? Unknown { get; set; } = 2;

        //0-5 English / International
        //6-11 German
        //12-17 French
        //18-23 Italian
        //24-29 Polish
        //30-35 Spanish
        [PacketListIndex(4, Length = 60, SpecialSeparator = " ")]
        public List<WorldCharacterCount> ServerCharacters { get; set; } =
            Enumerable.Repeat(0, 60).Select(_ => new WorldCharacterCount()).ToList();

        [PacketIndex(5)]
        public int SessionId { get; set; }


        [PacketListIndex(6, IsOptional = true)]
        public List<NsTeStSubPacket?>? SubPacket { get; set; }

        // The client reads servers until this entry.
        [PacketListIndex(7)]
        public List<NsTeStSubPacket> EndOfServerList =>
        [
            new()
            {
                Host = "-1",
                WorldCount = 10000,
                WorldId = 10000,
                Name = EndOfServerListCode.ToString(System.Globalization.CultureInfo.InvariantCulture)
            }
        ];

        // The last field of the closing entry: 4 when the account signed in through the launcher API, 1 otherwise.
        public int EndOfServerListCode { get; set; } = 1;
    }
}
