namespace Barotrauma.EventTracker.Core.World;

public sealed class Outpost
{
    public string Name 
    { 
        get; init; 
    } = "unknown";

    public string Biome 
    { 
        get; init; 
    } = "?";

    public string Faction 
    { 
        get; init; 
    } = "?";

    public int FactionReputation 
    { 
        get; init; 
    } = 0;

    public string SecondaryFaction 
    { 
        get; init; 
    } = "?";

    public int SecondaryFactionReputation 
    { 
        get; init; 
    } = 0;

    public (double X, double Y)? Position
    {
        get; init;
    }

    public int Reputation
    { 
        get; init; 
    } = 0;

    public IReadOnlyList<string> ExhaustedEventSets 
    { 
        get; init; 
    } = [];

    public IReadOnlyList<string> EventHistory 
    { 
        get; init; 
    } = [];

    public IReadOnlyList<string> FinishedEventSets 
    { 
        get; init; 
    } = [];
}