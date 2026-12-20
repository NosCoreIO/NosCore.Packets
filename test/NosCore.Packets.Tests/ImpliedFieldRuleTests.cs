//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;
using NosCore.Packets.Tests.ImpliedRuleServerPackets;

namespace NosCore.Packets.Tests
{
    [TestClass]
    public class ImpliedFieldRuleTests
    {
        private static readonly System.Type[] Types =
        {
            typeof(ImpliedListPacket), typeof(ImpliedListItem), typeof(ImpliedPipeItem), typeof(ImpliedSpreadPacket),
            typeof(ImpliedSpreadPart), typeof(ImpliedHeaderedPacket), typeof(ImpliedInnerPacket), typeof(ImpliedPipeValuesPacket),
            typeof(ImpliedSpacedListPacket),
        };

        private static readonly Serializer Serializer = new(Types);
        private static readonly Deserializer Deserializer = new(Types);

        [TestMethod]
        public void ACollectionUnderPacketIndexIsAList()
        {
            var packet = new ImpliedListPacket
            {
                Values = new List<short> { 4, 5 },
                Items = new List<ImpliedListItem?> { new() { Id = 1, Amount = 2 }, new() { Id = 3, Amount = 4 } },
                PipeItems = new List<ImpliedPipeItem?> { new() { Id = 7, Level = 8 } },
            };

            var line = Serializer.Serialize(packet);
            var read = (ImpliedListPacket)Deserializer.Deserialize(line);

            Assert.AreEqual("implied_list 4.5 1.2 3.4 7|8", line);
            CollectionAssert.AreEqual(new List<short> { 4, 5 }, read.Values);
            Assert.AreEqual(3, read.Items.NotNull()[1].NotNull().Id);
            Assert.AreEqual(8, read.PipeItems.NotNull()[0].NotNull().Level);
        }

        [TestMethod]
        public void AValueListJoinsItsItemsWithItsSeparator()
        {
            var line = Serializer.Serialize(new ImpliedPipeValuesPacket { Values = new List<int> { 1, 2 } });
            var read = (ImpliedPipeValuesPacket)Deserializer.Deserialize(line);

            Assert.AreEqual("implied_pipe 1|2", line);
            CollectionAssert.AreEqual(new List<int> { 1, 2 }, read.Values);
        }

        [TestMethod]
        public void ASpacedOutListBeforeAnotherFieldIsCountedByItsItems()
        {
            var packet = new ImpliedSpacedListPacket
            {
                Pairs = new List<ImpliedListItem?> { new() { Id = 1, Amount = 2 } },
                Last = 3,
            };

            var line = Serializer.Serialize(packet);
            var read = (ImpliedSpacedListPacket)Deserializer.Deserialize(line);

            Assert.AreEqual("implied_spaced 1 2 3", line);
            Assert.AreEqual(2, read.Pairs.NotNull()[0].NotNull().Amount);
            Assert.AreEqual(3, read.Last);
        }

        [TestMethod]
        public void AHeaderLessSubPacketIsSpreadOverTheLine()
        {
            var packet = new ImpliedSpreadPacket { Part = new ImpliedSpreadPart { First = 1, Second = 2 }, Last = 3 };

            var line = Serializer.Serialize(packet);
            var read = (ImpliedSpreadPacket)Deserializer.Deserialize(line);

            Assert.AreEqual("implied_spread 1 2 3", line);
            Assert.AreEqual(2, read.Part.NotNull().Second);
            Assert.AreEqual(3, read.Last);
        }

        [TestMethod]
        public void ASubPacketWithAHeaderIsWrittenWithoutItsHash()
        {
            var packet = new ImpliedHeaderedPacket { Id = 9, Inner = new ImpliedInnerPacket { First = 1, Second = 2 } };

            Assert.AreEqual("implied_outer 9 implied_inner 1^2", Serializer.Serialize(packet));
        }
    }
}

// The deserializer only reads server packets from a namespace naming ServerPackets.
namespace NosCore.Packets.Tests.ImpliedRuleServerPackets
{
    [PacketHeader("implied_list", Scope.InGame)]
    public class ImpliedListPacket : PacketBase
    {
        [PacketIndex(0)]
        public List<short>? Values { get; set; }

        [PacketIndex(1)]
        public List<ImpliedListItem?>? Items { get; set; }

        [PacketIndex(2, SpecialSeparator = "|")]
        public List<ImpliedPipeItem?>? PipeItems { get; set; }
    }

    [PacketHeader("implied_pipe", Scope.InGame)]
    public class ImpliedPipeValuesPacket : PacketBase
    {
        [PacketIndex(0, SpecialSeparator = "|")]
        public List<int>? Values { get; set; }
    }

    [PacketHeader("implied_spaced", Scope.InGame)]
    public class ImpliedSpacedListPacket : PacketBase
    {
        [PacketIndex(0, SpecialSeparator = " ")]
        public List<ImpliedListItem?>? Pairs { get; set; }

        [PacketIndex(1)]
        public int Last { get; set; }
    }

    public class ImpliedListItem : PacketBase
    {
        [PacketIndex(0)]
        public int Id { get; set; }

        [PacketIndex(1)]
        public int Amount { get; set; }
    }

    public class ImpliedPipeItem : PacketBase
    {
        [PacketIndex(0)]
        public int Id { get; set; }

        [PacketIndex(1)]
        public int Level { get; set; }
    }

    [PacketHeader("implied_spread", Scope.InGame)]
    public class ImpliedSpreadPacket : PacketBase
    {
        [PacketIndex(0)]
        public ImpliedSpreadPart? Part { get; set; }

        [PacketIndex(1)]
        public int Last { get; set; }
    }

    public class ImpliedSpreadPart : PacketBase
    {
        [PacketIndex(0)]
        public int First { get; set; }

        [PacketIndex(1)]
        public int Second { get; set; }
    }

    [PacketHeader("implied_outer", Scope.InGame)]
    public class ImpliedHeaderedPacket : PacketBase
    {
        [PacketIndex(0)]
        public int Id { get; set; }

        [PacketIndex(1)]
        public ImpliedInnerPacket? Inner { get; set; }
    }

    [PacketHeader("implied_inner", Scope.InGame)]
    public class ImpliedInnerPacket : PacketBase
    {
        [PacketIndex(0)]
        public int First { get; set; }

        [PacketIndex(1)]
        public int Second { get; set; }
    }
}
