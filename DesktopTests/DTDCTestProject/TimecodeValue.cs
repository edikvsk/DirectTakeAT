using System.Globalization;
using System.Text.RegularExpressions;

namespace DTDCTests
{
    /// <summary>Counter values, not embedded recording timecodes. Frame fractions need an explicit FPS.</summary>
    public static class TimecodeValue
    {
        static readonly Regex Format = new(
            @"^(?<h>\d{2,}):(?<m>\d{2}):(?<s>\d{2})(?:(?:\.(?<fraction>\d{1,7}))|(?::(?<frames>\d{2,3})))?$",
            RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

        public static bool TryParse(string? value, out double seconds, double? fps = null)
        {
            seconds = double.NaN;
            if (string.IsNullOrWhiteSpace(value)) return false;
            Match match = Format.Match(value.Trim());
            if (!match.Success ||
                !double.TryParse(match.Groups["h"].Value, NumberStyles.None, CultureInfo.InvariantCulture, out double hours) ||
                !int.TryParse(match.Groups["m"].Value, out int minutes) || minutes >= 60 ||
                !int.TryParse(match.Groups["s"].Value, out int wholeSeconds) || wholeSeconds >= 60)
                return false;
            double fraction = 0;
            if (match.Groups["fraction"].Success &&
                !double.TryParse("0." + match.Groups["fraction"].Value, NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture, out fraction))
                return false;
            if (match.Groups["frames"].Success)
            {
                int frames = int.Parse(match.Groups["frames"].Value, CultureInfo.InvariantCulture);
                if (frames != 0)
                {
                    if (!fps.HasValue || !double.IsFinite(fps.Value) || fps <= 0 || frames >= Math.Ceiling(fps.Value))
                        return false;
                    fraction = frames / fps.Value;
                }
                else if (fps.HasValue && (!double.IsFinite(fps.Value) || fps <= 0))
                    return false;
            }
            seconds = hours * 3600 + minutes * 60 + wholeSeconds + fraction;
            return double.IsFinite(seconds);
        }
    }
}
