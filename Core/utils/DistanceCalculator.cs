namespace Barotrauma.EventTracker.Core.Utils;

public static class DistanceCalculator
{
    public static double Between((double X, double Y) a, (double X, double Y) b)
    {
        var dx = a.X - b.X;
        var dy = a.Y - b.Y;
        return Math.Sqrt((dx * dx) + (dy * dy));
    }
}