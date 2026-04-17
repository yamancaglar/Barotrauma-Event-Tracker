using System.Diagnostics;
using System.Net.NetworkInformation;

namespace Barotrauma_Event_Tracker_CLI;

internal static class SaveDecompressor
{
    private static string? DecompressorExe
    {
        get
        {
            var path = Config.GetDecompressorPath();
            if (path is not null)
                return path;

            Console.WriteLine("[ERROR] Decompressor path not configured.");
            Console.WriteLine("  Run with --init to set it up.");
            return null;
        }
    }

    public static string? Decompress(string savePath, string outputDir)
    {
        var exe = DecompressorExe;
        if (exe is null)
            return null;

        Directory.CreateDirectory(outputDir);

        var process = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = exe,
                Arguments = $"decompress \"{savePath}\" -o \"{outputDir}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            }
        };

        try
        {
            process.Start();
            process.WaitForExit();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] Could not run decompressor: {ex.Message}");
            Console.WriteLine("  Run with --init to reconfigure the decompressor path.");
            return null;
        }

        var saveName = Path.GetFileNameWithoutExtension(savePath);
        var xmlPath = Path.Combine(outputDir, saveName, "gamesession.xml");

        if (!File.Exists(xmlPath))
        {
            Console.WriteLine("[ERROR] Decompression succeeded but gamesession.xml not found at:");
            Console.WriteLine($"  {xmlPath}");
            return null;
        }

        return xmlPath;
    }

    public static string MultiplayerSaveDirectory()
    {
        var localAppData = Environment.GetEnvironmentVariable("LOCALAPPDATA") ?? string.Empty;
        return Path.Combine(localAppData, "Daedalic Entertainment GmbH", "Barotrauma", "Multiplayer");
    }

    public static string SingleplayerSaveDirectory()
    {
        var localAppData = Environment.GetEnvironmentVariable("LOCALAPPDATA") ?? string.Empty;
        return Path.Combine(localAppData, "Daedalic Entertainment GmbH", "Barotrauma");
    }
}