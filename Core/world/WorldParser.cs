using System.Globalization;
using System.Xml.Linq;
using Barotrauma.EventTracker.Core.Utils;

namespace Barotrauma.EventTracker.Core.World;

public static class WorldParser
{
    public static Dictionary<int, Location> ParseLocations(XElement root)
    {
        var result = new Dictionary<int, Location>();

        foreach (var el in root.Descendants("location"))
        {
            var idxStr = (string?)el.Attribute("i");
            if (idxStr is null)
                continue;
            if (!int.TryParse(idxStr, NumberStyles.Integer, CultureInfo.InvariantCulture, out var index))
                continue;

            var name = (string?)el.Attribute("name") ?? "?";
            var pos = PositionParser.TryParse((string?)el.Attribute("position"));

            result[index] = new Location
            {
                Index = index,
                Name = name,
                Position = pos
            };
        }

        return result;
    }

    public static List<Outpost> ParseOutposts(XElement root)
    {
        var result = new List<Outpost>();

        foreach (var el in root.Descendants("location"))
        {
            var name = (string?)el.Attribute("name") ?? "unknown";
            var biome = (string?)el.Attribute("biome") ?? "?";
            var faction = (string?)el.Attribute("faction") ?? "?";
            var factionReputation = int.TryParse(
                (string?)el.Attribute("reputation"),
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var rep) ? rep : 0;
            var secondaryFaction = (string?)el.Attribute("secondaryfaction") ?? "?";
            var secondaryFactionReputation = int.TryParse(
                (string?)el.Attribute("secondaryfactionreputation"),
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var secRep) ? secRep : 0;
            var pos = PositionParser.TryParse((string?)el.Attribute("position"));

            var level = el.Element("Level");
            var exhausted = CsvParser.Split((string?)level?.Attribute("exhaustedEventSets"));
            var eventHistory = CsvParser.Split((string?)level?.Attribute("eventhistory"));
            var finishedSets = new List<string>();

            if (level is not null)
            {
                foreach (var fe in level.Descendants("FinishedEvents"))
                {
                    var setValue = (string?)fe.Attribute("set") ?? string.Empty;
                    if (setValue.Length > 0)
                        finishedSets.Add(setValue);
                }
            }

            result.Add(new Outpost
            {
                Name = name,
                Biome = biome,
                Faction = faction,
                FactionReputation = factionReputation,
                SecondaryFaction = secondaryFaction,
                SecondaryFactionReputation = secondaryFactionReputation,
                Position = pos,
                ExhaustedEventSets = exhausted,
                EventHistory = eventHistory,
                FinishedEventSets = finishedSets
            });
        }

        return result;
    }

    public static int? ParseCurrentLocationIndex(XElement root)
    {
        var map = root.Descendants()
            .FirstOrDefault(el => string.Equals(el.Name.LocalName, "map", StringComparison.OrdinalIgnoreCase));

        if (map is null)
            return null;

        foreach (var attr in new[] { "currentlocation", "currentlocationindex", "currentLocation", "currentLocationIndex" })
        {
            var value = (string?)map.Attribute(attr);
            if (value is null)
                continue;
            if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var index))
                return index;
            break;
        }

        return null;
    }
}