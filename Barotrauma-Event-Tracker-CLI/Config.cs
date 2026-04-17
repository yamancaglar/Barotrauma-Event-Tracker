using System.Text.Json;

namespace Barotrauma_Event_Tracker_CLI;

internal static class Config
{
    private static string ConfigPath => Path.Combine(AppContext.BaseDirectory, "config.json");

    private sealed class ConfigData
    {
        public string DecompressorPath { get; set; } = string.Empty;
    }

    public static string? GetDecompressorPath()
    {
        if (!File.Exists(ConfigPath))
            return null;

        try
        {
            var json = File.ReadAllText(ConfigPath);
            var data = JsonSerializer.Deserialize<ConfigData>(json);
            return string.IsNullOrWhiteSpace(data?.DecompressorPath) ? null : data.DecompressorPath;
        }
        catch
        {
            return null;
        }
    }

    public static void SetDecompressorPath(string path)
    {
        var data = new ConfigData { DecompressorPath = path };
        var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(ConfigPath, json);
    }
}