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

    [PacketHeader("keyword_probe", Scope.InGame)]
    public class KeywordFieldPacket : PacketBase
    {
        [PacketIndex(0)]
        public int @class { get; set; }
    }
}
