//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Packets.Attributes;
using NosCore.Packets.Enumerations;

namespace NosCore.Packets.Tests
{
    [TestClass]
    public class GeneratedWriterNamingTests
    {
        private static readonly Serializer Serializer = new(new[]
        {
            typeof(NamingProbe.InnerPacket), typeof(NamingProbe_InnerPacket), typeof(KeywordFieldPacket),
            typeof(Probe_._Packet), typeof(Probe.__Packet),
            typeof(NestingProbe.Outer.PacketWriters.InnerPacket), typeof(NestingProbe.PacketWriters.Outer.InnerPacket),
            typeof(DerivedAttributesPacket), typeof(Write), typeof(WriteValue), typeof(OuterPacket), typeof(OuterPacket.Write),
        });

        [TestMethod]
        public void ANestedPacketAndOneNamedLikeItHaveWritersOfTheirOwn()
        {
            Assert.AreEqual("nested_probe 1", Serializer.Serialize(new NamingProbe.InnerPacket { Value = 1 }));
            Assert.AreEqual("underscore_probe 2", Serializer.Serialize(new NamingProbe_InnerPacket { Value = 2 }));
        }

        [TestMethod]
        public void UnderscoresOnEitherSideOfANestingKeepTheWritersApart()
        {
            Assert.AreEqual("left_probe 4", Serializer.Serialize(new Probe_._Packet { Value = 4 }));
            Assert.AreEqual("right_probe 5", Serializer.Serialize(new Probe.__Packet { Value = 5 }));
        }

        [TestMethod]
        public void ATypeAndANamespaceOfTheSameShapeKeepTheWritersApart()
        {
            Assert.AreEqual("type_probe 6", Serializer.Serialize(new NestingProbe.Outer.PacketWriters.InnerPacket { Value = 6 }));
            Assert.AreEqual("namespace_probe 7", Serializer.Serialize(new NestingProbe.PacketWriters.Outer.InnerPacket { Value = 7 }));
        }

        [TestMethod]
        public void AttributesDerivedFromThePacketAttributesAreFollowedToTheirBase()
        {
            Assert.AreEqual("derived_probe 8 9|10", Serializer.Serialize(new DerivedAttributesPacket { First = 8, Second = 9, Third = 10 }));
        }

        [TestMethod]
        public void APacketNamedLikeAWriterMethodStillGetsOne()
        {
            Assert.AreEqual("write_probe 11", Serializer.Serialize(new Write { Value = 11 }));
            Assert.AreEqual("write_value_probe 12", Serializer.Serialize(new WriteValue { Value = { Value = 12 } }));
            Assert.AreEqual("outer_probe 13", Serializer.Serialize(new OuterPacket { Value = 13 }));
            Assert.AreEqual("outer_write_probe 14", Serializer.Serialize(new OuterPacket.Write { Value = 14 }));
        }

        [TestMethod]
        public void AFieldNamedAfterAKeywordIsWritten()
        {
            Assert.AreEqual("keyword_probe 3", Serializer.Serialize(new KeywordFieldPacket { @class = 3 }));
        }
    }

    public static class NamingProbe
    {
        [PacketHeader("nested_probe", Scope.InGame)]
        public class InnerPacket : PacketBase
        {
            [PacketIndex(0)]
            public int Value { get; set; }
        }
    }

    [PacketHeader("underscore_probe", Scope.InGame)]
    public class NamingProbe_InnerPacket : PacketBase
    {
        [PacketIndex(0)]
        public int Value { get; set; }
    }

    public static class Probe_
    {
        [PacketHeader("left_probe", Scope.InGame)]
        public class _Packet : PacketBase
        {
            [PacketIndex(0)]
            public int Value { get; set; }
        }
    }

    public static class Probe
    {
        [PacketHeader("right_probe", Scope.InGame)]
        public class __Packet : PacketBase
        {
            [PacketIndex(0)]
            public int Value { get; set; }
        }
    }

    public class ProbeHeaderAttribute(string identification, int unused) : PacketHeaderAttribute(identification, Scope.InGame)
    {
        public int Unused { get; } = unused;
    }

    public class ZeroIndexAttribute : PacketIndexAttribute
    {
        public ZeroIndexAttribute() : base(0)
        {
        }
    }

    public class PipeIndexAttribute : PacketIndexAttribute
    {
        public PipeIndexAttribute(int index, int unused = 0) : base(index, "|")
        {
        }
    }

    [ProbeHeader("derived_probe", 3)]
    public class DerivedAttributesPacket : PacketBase
    {
        [ZeroIndex]
        public int First { get; set; }

        [PacketIndex(1)]
        public int Second { get; set; }

        [PipeIndex(2)]
        public int Third { get; set; }
    }

    [PacketHeader("write_probe", Scope.InGame)]
    public class Write : PacketBase
    {
        [PacketIndex(0)]
        public int Value { get; set; }
    }

    [PacketHeader("outer_probe", Scope.InGame)]
    public class OuterPacket : PacketBase
    {
        [PacketIndex(0)]
        public int Value { get; set; }

        [PacketHeader("outer_write_probe", Scope.InGame)]
        public class Write : PacketBase
        {
            [PacketIndex(0)]
            public int Value { get; set; }
        }
    }

    [PacketHeader("write_value_probe", Scope.InGame)]
    public class WriteValue : PacketBase
    {
        [PacketIndex(0)]
        public WriteValueSubPacket Value { get; set; } = new();
    }

    public class WriteValueSubPacket : PacketBase
    {
        [PacketIndex(0)]
        public int Value { get; set; }
    }

    [PacketHeader("keyword_probe", Scope.InGame)]
    public class KeywordFieldPacket : PacketBase
    {
        [PacketIndex(0)]
        public int @class { get; set; }
    }
}

namespace NosCore.Packets.Tests.NestingProbe.Outer
{
    public static class PacketWriters
    {
        [PacketHeader("type_probe", Scope.InGame)]
        public class InnerPacket : PacketBase
        {
            [PacketIndex(0)]
            public int Value { get; set; }
        }
    }
}

namespace NosCore.Packets.Tests.NestingProbe.PacketWriters.Outer
{
    [PacketHeader("namespace_probe", Scope.InGame)]
    public class InnerPacket : PacketBase
    {
        [PacketIndex(0)]
        public int Value { get; set; }
    }
}
