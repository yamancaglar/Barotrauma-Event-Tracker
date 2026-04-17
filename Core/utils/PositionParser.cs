using System.Globalization;

namespace Barotrauma.EventTracker.Core.Utils;

public static class PositionParser
{
    public static (double X, double Y)? TryParse(string? value)
    {
        if (value is null)
            return null;

        var parts = value.Split(',');
        if (parts.Length != 2)
            return null;

        if (!double.TryParse(parts[0].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var x))
            return null;
        if (!double.TryParse(parts[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var y))
            return null;

        return (x, y);
    }
}