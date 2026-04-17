using Barotrauma.EventTracker.Core.Utils;

namespace Barotrauma.EventTracker.Core.World;

public static class WorldAnalyzer
{
    public static IEnumerable<Outpost> FilterBySecondaryFaction(IEnumerable<Outpost> outposts, string faction) =>
        outposts.Where(o => string.Equals(o.SecondaryFaction, faction, StringComparison.OrdinalIgnoreCase));

    public static IEnumerable<Outpost> FilterByBiome(IEnumerable<Outpost> outposts, string biome) =>
        outposts.Where(o => string.Equals(o.Biome, biome, StringComparison.OrdinalIgnoreCase));

    public static bool IsActive(Outpost outpost, string eventSetKey) =>
        !outpost.ExhaustedEventSets.Contains(eventSetKey) &&
        !outpost.FinishedEventSets.Any(s => s.Contains(eventSetKey, StringComparison.Ordinal));

    public static IEnumerable<Outpost> SortByDistance(IEnumerable<Outpost> outposts, (double X, double Y) from) =>
        outposts.OrderBy(o => o.Position.HasValue
            ? DistanceCalculator.Between(from, o.Position.Value)
            : double.MaxValue);

    public static double? DistanceTo(Outpost outpost, (double X, double Y) from) =>
        outpost.Position.HasValue
            ? DistanceCalculator.Between(from, outpost.Position.Value)
            : null;

    public static Outpost? GetClosest(IEnumerable<Outpost> outposts, (double X, double Y) from) =>
        SortByDistance(outposts, from).FirstOrDefault();
    public static bool IsPrimaryHostile(Outpost outpost) =>
    outpost.FactionReputation <= -81;

    public static bool IsSecondaryHostile(Outpost outpost) =>
        outpost.SecondaryFactionReputation <= -81;

    public static IEnumerable<Outpost> FilterHostile(IEnumerable<Outpost> outposts) =>
        outposts.Where(o => IsPrimaryHostile(o) || IsSecondaryHostile(o));

    public static IEnumerable<Outpost> FilterFriendly(IEnumerable<Outpost> outposts) =>
        outposts.Where(o => !IsPrimaryHostile(o) && !IsSecondaryHostile(o));
}