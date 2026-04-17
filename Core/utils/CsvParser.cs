namespace Barotrauma.EventTracker.Core.Utils;

public static class CsvParser
{
    public static List<string> Split(string? value) =>
        (value ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(p => p.Trim())
            .Where(p => p.Length > 0)
            .ToList();
}