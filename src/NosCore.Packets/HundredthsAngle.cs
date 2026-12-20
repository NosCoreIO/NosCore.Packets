//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System;
using System.Globalization;

namespace NosCore.Packets
{
    // An angle in radians the way the client reads it: the whole radians, a dot, then the hundredths as a
    // number of their own, so 1.09 goes on the wire as 1.9 and 1.10 as 1.10.
    public readonly record struct HundredthsAngle : IFormattable
    {
        public HundredthsAngle(int hundredths) => Hundredths = hundredths;

        public static HundredthsAngle FromRadians(double radians) =>
            new((int)Math.Round(radians * 100, MidpointRounding.AwayFromZero));

        public int Hundredths { get; }

        public double Radians => Hundredths / 100d;

        public string ToString(string? format, IFormatProvider? formatProvider)
        {
            var magnitude = Math.Abs(Hundredths);
            return string.Create(CultureInfo.InvariantCulture,
                $"{(Hundredths < 0 ? "-" : "")}{magnitude / 100}.{magnitude % 100}");
        }

        public override string ToString() => ToString(null, CultureInfo.InvariantCulture);

        public static bool TryParse(string? text, out HundredthsAngle angle)
        {
            angle = default;
            if (string.IsNullOrEmpty(text))
            {
                return false;
            }

            var negative = text[0] == '-';
            var parts = (negative ? text[1..] : text).Split('.');
            if (parts.Length is < 1 or > 2
                || !int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out var whole))
            {
                return false;
            }

            var hundredths = 0;
            if (parts.Length == 2 && (!int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out hundredths)
                    || hundredths > 99))
            {
                return false;
            }

            var magnitude = whole * 100 + hundredths;
            angle = new HundredthsAngle(negative ? -magnitude : magnitude);
            return true;
        }
    }
}
