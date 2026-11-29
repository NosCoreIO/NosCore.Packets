//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Packets.Enumerations;
using NosCore.Packets.ServerPackets.Auction;
using NosCore.Packets.ServerPackets.Inventory;

namespace NosCore.Packets.Tests
{
    [TestClass]
    public class RcsListPacketTests
    {
        private static readonly Serializer Serializer = new(new[] { typeof(RcsListPacket) });

        [TestMethod]
        public void TheFilterComesBetweenThePageAndTheRows()
        {
            var packet = new RcsListPacket
            {
                PageNumber = 0,
                Filter = BazaarStatusType.Default,
                Items = new List<RcsListPacket.RcsListElementPacket?>
                {
                    new()
                    {
                        AuctionId = 28, OwnerId = 1, ItemId = 1012, SoldAmount = 0, Amount = 10, IsPackage = false,
                        Price = 100, Status = BazaarStatusType.OnSale, MinutesLeft = 1438, IsSellerUsingMedal = false,
                        Unknown = 0, Rarity = 0, Upgrade = 0, EInfo = new EInfoPacket()
                    }
                }
            };

            StringAssert.StartsWith(Serializer.Serialize(packet), "rc_slist 0 0 28|1|1012|0|10|0|100|1|1438|0|0|0|0|");
        }
    }
}
