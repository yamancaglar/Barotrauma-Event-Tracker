namespace Barotrauma.EventTracker.Core.World;

public sealed class Location
{
	public int Index
	{
		get; init;
	}
	public string Name { get; init; } = "?";
	public (double X, double Y)? Position
	{
		get; init;
	}
}