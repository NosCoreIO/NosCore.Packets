//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace NosCore.Packets.Tests
{
    [TestClass]
    public class HundredthsAngleTests
    {
        [TestMethod]
        [DataRow(-1.09, "-1.9")]
        [DataRow(1.10, "1.10")]
        [DataRow(-0.27, "-0.27")]
        [DataRow(3.04, "3.4")]
        [DataRow(0.0, "0.0")]
        public void HundredthsAreWrittenWithoutPadding(double radians, string wire)
        {
            Assert.AreEqual(wire, HundredthsAngle.FromRadians(radians).ToString());
        }

        [TestMethod]
        [DataRow("-1.9", -109)]
        [DataRow("2.30", 230)]
        [DataRow("-0.27", -27)]
        [DataRow("3", 300)]
        public void WireTextReadsBackToHundredths(string wire, int hundredths)
        {
            Assert.IsTrue(HundredthsAngle.TryParse(wire, out var angle));
            Assert.AreEqual(hundredths, angle.Hundredths);
        }

        [TestMethod]
        [DataRow("")]
        [DataRow("1.100")]
        [DataRow("a.1")]
        [DataRow("1.2.3")]
        public void MalformedTextIsRefused(string wire)
        {
            Assert.IsFalse(HundredthsAngle.TryParse(wire, out _));
        }
    }
}
