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
    // The bazaar lists carry each item's e_info without its header, its fields joined with '^'; the client names a
    // filled pet or partner bead after the NosMate in fields 2 and 3.
    [TestClass]
    public class BazaarListItemInfoTests
    {
        private static readonly Serializer Serializer = new(new[]
        {
            typeof(RcbListPacket), typeof(RcsListPacket), typeof(EInfoNosMateHolderPacket), typeof(EInfoWeaponPacket)
        });

        private static readonly Deserializer Deserializer = new(new[]
        {
            typeof(RcbListPacket), typeof(RcbListPacket.RcbListElementPacket), typeof(EInfoNosMateHolderPacket)
        });

        private static RcbListPacket.RcbListElementPacket Listing(Interfaces.IPacket? info) => new()
        {
            AuctionId = 7, OwnerId = 2, OwnerName = "Seller", ItemId = 285, Amount = 1, IsPackage = false, Price = 2000,
            MinutesLeft = 1377, Unknown1 = 2, Unknown = 2, Rarity = 0, Upgrade = 0, EInfo = info
        };

        [TestMethod]
        public void AFilledBeadIsWrittenWithoutTheEInfoHeader()
        {
            var line = Serializer.Serialize(new RcbListPacket
            {
                PageIndex = 0,
                Items = new List<RcbListPacket.RcbListElementPacket?>
                {
                    Listing(new EInfoNosMateHolderPacket
                    {
                        ItemVNum = 285, IsFull = true, HoldingVNum = 2105, Level = 35, Xp = 0, XpMaximum = 1000,
                        AttackLevel = 3, DefenceLevel = 2, StarRating = 4
                    })
                }
            });

            Assert.AreEqual("rc_blist 0 7|2|Seller|285|1|0|2000|1377|2|2|0|0|0|0|7^285^1^2105^35^0^1000^3^2^4", line);
        }

        [TestMethod]
        public void AnyItemInfoCanBeCarried()
        {
            var line = Serializer.Serialize(new RcsListPacket
            {
                PageNumber = 0,
                Filter = BazaarStatusType.Default,
                Items = new List<RcsListPacket.RcsListElementPacket?>
                {
                    new()
                    {
                        AuctionId = 3, OwnerId = 1, ItemId = 1, SoldAmount = 0, Amount = 1, IsPackage = false, Price = 50,
                        Status = BazaarStatusType.OnSale, MinutesLeft = 60, IsSellerUsingMedal = false, Unknown = 0,
                        Rarity = 2, Upgrade = 5, EInfo = new EInfoWeaponPacket { ItemVNum = 1, Rare = 2, Upgrade = 5, LevelMinimum = 1 }
                    }
                }
            });

            StringAssert.EndsWith(line, "|2|5|0|0|0^1^2^5^0^1^0^0^0^0^0^0^0^0^-1^0^0^0^0^0");
        }

        [TestMethod]
        public void AShelledWeaponStaysOneToken()
        {
            var line = Serializer.Serialize(new RcsListPacket
            {
                PageNumber = 0,
                Filter = BazaarStatusType.Default,
                Items = new List<RcsListPacket.RcsListElementPacket?>
                {
                    new()
                    {
                        AuctionId = 3, OwnerId = 1, ItemId = 1, Amount = 1, Price = 50, Status = BazaarStatusType.OnSale,
                        MinutesLeft = 60, EInfo = new EInfoWeaponPacket
                        {
                            ItemVNum = 1, ShellOptions =
                            [
                                new EInfoShellOptionSubPacket { Level = 1, Type = 1, Value = 50 },
                                new EInfoShellOptionSubPacket { Level = 2, Type = 15, Value = 12 },
                            ]
                        }
                    }
                }
            });

            StringAssert.EndsWith(line, "^-1^0^0^0^0^1.1.50.0^2.15.12.0^0");
            Assert.AreEqual(4, line.Split(' ').Length);
        }

        [TestMethod]
        public void TheBeadIsReadBackAsItsEInfo()
        {
            var read = (RcbListPacket)Deserializer.Deserialize("rc_blist 0 7|2|Seller|285|1|0|2000|1377|2|2|0|0|0|0|7^285^1^2105^35^0^1000^3^2^4");

            var info = (EInfoNosMateHolderPacket?)read.Items.NotNull()[0].NotNull().EInfo;
            Assert.IsNotNull(info);
            Assert.IsTrue(info.IsFull);
            Assert.AreEqual((short)2105, info.HoldingVNum);
            Assert.AreEqual((byte)4, info.StarRating);
        }

        [TestMethod]
        public void AShelledWeaponIsReadBackWithItsShells()
        {
            var deserializer = new Deserializer(new[]
            {
                typeof(RcsListPacket), typeof(RcsListPacket.RcsListElementPacket), typeof(EInfoWeaponPacket), typeof(EInfoShellOptionSubPacket)
            });

            var read = (RcsListPacket)deserializer.Deserialize(
                "rc_slist 0 0 3|1|1|0|1|0|50|1|60|0|0|0|0|0|0|0^1^0^0^0^0^0^0^0^0^0^0^0^0^-1^0^0^0^0^1.1.50.0^2.15.12.0^0");

            var info = (EInfoWeaponPacket?)read.Items.NotNull()[0].NotNull().EInfo;
            Assert.IsNotNull(info);
            Assert.AreEqual(2, info.ShellOptions.NotNull().Count);
            Assert.AreEqual(12, info.ShellOptions[1].Value);
        }

        [TestMethod]
        public void AShelledWeaponRowRoundTrips()
        {
            var types = new[]
            {
                typeof(RcbListPacket), typeof(RcbListPacket.RcbListElementPacket), typeof(EInfoWeaponPacket), typeof(EInfoShellOptionSubPacket)
            };
            var line = new Serializer(types).Serialize(new RcbListPacket
            {
                PageIndex = 0,
                Items = new List<RcbListPacket.RcbListElementPacket?>
                {
                    Listing(new EInfoWeaponPacket
                    {
                        ItemVNum = 1, ShellOptions =
                        [
                            new EInfoShellOptionSubPacket { Level = 1, Type = 1, Value = 50 },
                            new EInfoShellOptionSubPacket { Level = 2, Type = 15, Value = 12 },
                        ]
                    }),
                    Listing(null)
                }
            });

            var read = (RcbListPacket)new Deserializer(types).Deserialize(line);

            Assert.AreEqual(2, read.Items.NotNull().Count);
            var info = (EInfoWeaponPacket?)read.Items[0].NotNull().EInfo;
            Assert.IsNotNull(info);
            Assert.AreEqual(2, info.ShellOptions.NotNull().Count);
            Assert.AreEqual((byte)15, info.ShellOptions[1].Type);
            Assert.IsNull(read.Items[1].NotNull().EInfo);
        }

        [TestMethod]
        public void AShelledWeaponSaleRowRoundTrips()
        {
            var types = new[]
            {
                typeof(RcsListPacket), typeof(RcsListPacket.RcsListElementPacket), typeof(EInfoWeaponPacket), typeof(EInfoShellOptionSubPacket)
            };
            var line = new Serializer(types).Serialize(new RcsListPacket
            {
                PageNumber = 0,
                Filter = BazaarStatusType.Default,
                Items = new List<RcsListPacket.RcsListElementPacket?>
                {
                    new()
                    {
                        AuctionId = 3, OwnerId = 1, ItemId = 1, Amount = 1, Price = 50, Status = BazaarStatusType.OnSale,
                        MinutesLeft = 60, EInfo = new EInfoWeaponPacket
                        {
                            ItemVNum = 1, ShellOptions =
                            [
                                new EInfoShellOptionSubPacket { Level = 1, Type = 1, Value = 50 },
                                new EInfoShellOptionSubPacket { Level = 2, Type = 15, Value = 12 },
                            ]
                        }
                    },
                    new() { AuctionId = 4, OwnerId = 1, ItemId = 1012, Amount = 5, Price = 10, Status = BazaarStatusType.OnSale, MinutesLeft = 60 }
                }
            });

            var read = (RcsListPacket)new Deserializer(types).Deserialize(line);

            Assert.AreEqual(2, read.Items.NotNull().Count);
            Assert.AreEqual(2, ((EInfoWeaponPacket?)read.Items[0].NotNull().EInfo).NotNull().ShellOptions.NotNull().Count);
            Assert.AreEqual(4, read.Items[1].NotNull().AuctionId);
            Assert.AreEqual(line, new Serializer(types).Serialize(read));
        }

        [TestMethod]
        public void AFilledCardHolderIsReadBackAsACardHolderBesideTheBeadShape()
        {
            var deserializer = new Deserializer(new[]
            {
                typeof(RcbListPacket), typeof(RcbListPacket.RcbListElementPacket), typeof(EInfoNosMateHolderPacket),
                typeof(EInfoSpecialistHolderPacket)
            });

            const string line = "rc_blist 0 7|2|Seller|287|1|0|2000|1377|0|2|0|0|0|0|7^287^1^901^35^0^1000^3^2^4^5";
            var read = (RcbListPacket)deserializer.Deserialize(line);

            var info = read.Items.NotNull()[0].NotNull().EInfo as EInfoSpecialistHolderPacket;
            Assert.IsNotNull(info);
            Assert.AreEqual(5, info.SlElement);
            Assert.AreEqual(line, new Serializer(new[] { typeof(RcbListPacket), typeof(EInfoSpecialistHolderPacket) }).Serialize(read));
        }

        [TestMethod]
        public void AnItemWithoutInfoIsReadBackAsNone()
        {
            var read = (RcbListPacket)Deserializer.Deserialize("rc_blist 0 7|2|Seller|1012|5|0|100|1377|0|2|0|0|0|0|-1");

            Assert.IsNull(read.Items.NotNull()[0].NotNull().EInfo);
        }
    }
}
