using System.Xml.Linq;
using Barotrauma.EventTracker.Core.World;
using Barotrauma.EventTracker.Core.Utils;

namespace Barotrauma_Event_Tracker_CLI;

internal static class Program
{
    public static int Main(string[] args)
    {

        if (args.Contains("--init") || args.Contains("-i"))
        {
            RunInit();
            return 0;
        }

        var filepath = ResolveFilepath(args);
        if (filepath is null)
        {
            Console.WriteLine("Usage: dotnet run -- <gamesession.xml> [current_location_index]");
            return 1;
        }

        int? manualIndex = null;

        Console.WriteLine($"Parsing: {filepath}");
        Console.WriteLine();

        var doc = XDocument.Load(filepath);
        var root = doc.Root ?? throw new InvalidDataException("Missing XML root element.");

        var locations = WorldParser.ParseLocations(root);
        var outposts = WorldParser.ParseOutposts(root);

        var currentIndex = manualIndex ?? WorldParser.ParseCurrentLocationIndex(root);
        var currentLocation = currentIndex.HasValue && locations.TryGetValue(currentIndex.Value, out var loc)
            ? loc
            : null;

        if (currentLocation is not null)
        {
            Console.WriteLine("=== Current Location ===");
            Console.WriteLine($"  {currentLocation.Name}  (index {currentLocation.Index}, pos {currentLocation.Position?.X:0}, {currentLocation.Position?.Y:0})");
            Console.WriteLine();
        }
        else
        {
            Console.WriteLine("=== Current Location ===");
            Console.WriteLine("  Could not detect current location.");
            Console.WriteLine("  Pass your location's 'i' index as a second argument to enable distance sorting.");
            Console.WriteLine("  e.g.  dotnet run -- gamesession.xml 53");
            Console.WriteLine();
        }

        // questline runners go here
        Console.WriteLine($"Loaded {locations.Count} locations, {outposts.Count} outposts.");

        return 0;
    }

    private static string? ResolveFilepath(string[] args)
    {
        if (args.Length == 0 || args.Contains("--help") || args.Contains("-h"))
        {
            PrintHelp();
            return null;
        }

        if (args.Contains("--xml") || args.Contains("-x"))
        {
            var localPath = Path.GetFullPath(Path.Combine(
                AppContext.BaseDirectory,
                "..", "..", "..", "..",
                "Game-Session",
                "gamesession.xml"));

            if (!File.Exists(localPath))
            {
                Console.WriteLine("[ERROR] No gamesession.xml found in Game-Session folder.");
                Console.WriteLine($"  Expected: {localPath}");
                return null;
            }

            Console.WriteLine($"Using Game-Session folder: {localPath}");
            Console.WriteLine();
            return localPath;
        }

        if (args.Contains("--auto") || args.Contains("-a"))
        {
            string saveDir;

            if (args.Contains("--mp") || args.Contains("-m"))
                saveDir = SaveDecompressor.MultiplayerSaveDirectory();
            else if (args.Contains("--sp") || args.Contains("-s"))
                saveDir = SaveDecompressor.SingleplayerSaveDirectory();
            else
            {
                Console.WriteLine("[ERROR] --auto requires --mp or --sp to know which save folder to use.");
                Console.WriteLine();
                PrintHelp();
                return null;
            }

            var saveName = args.FirstOrDefault(a => !a.StartsWith('-'));
            if (saveName is null)
            {
                Console.WriteLine("[ERROR] --auto requires a save name.");
                Console.WriteLine("  e.g.  --auto --mp MySave");
                return null;
            }

            if (!saveName.EndsWith(".save", StringComparison.OrdinalIgnoreCase))
                saveName += ".save";

            var savePath = Path.IsPathRooted(saveName)
                ? saveName
                : Path.Combine(saveDir, saveName);

            return DecompressSave(savePath);
        }

        PrintHelp();
        return null;
    }

    private static void PrintHelp()
    {
        Console.WriteLine("Usage:");
        Console.WriteLine("  --xml  -x              Use gamesession.xml placed in the Game-Session folder");
        Console.WriteLine("  --auto -a  --mp -m  <save>   Decompress a multiplayer save by name");
        Console.WriteLine("  --auto -a  --sp -s  <save>   Decompress a singleplayer save by name");
        Console.WriteLine("  --help -h              Show this help");
        Console.WriteLine();
        Console.WriteLine("Examples:");
        Console.WriteLine("  -x");
        Console.WriteLine("  -a -m MySave");
        Console.WriteLine("  -a -s MySave.save");
        Console.WriteLine();
        Console.WriteLine("Note: --auto requires Barotrauma-Save-Decompressor-CLI.exe");
        Console.WriteLine("  Download at: https://github.com/Jlobblet/Barotrauma-Save-Decompressor/releases/latest");
        Console.WriteLine("  Then run with --init -i to configure the path to the decompressor.");
    }

    private static string? DecompressSave(string savePath)
    {
        if (!File.Exists(savePath))
        {
            Console.WriteLine($"[ERROR] Save file not found: {savePath}");
            return null;
        }

        var outputDir = Path.GetFullPath(Path.Combine(
            AppContext.BaseDirectory,
            "..", "..", "..", "..",
            "Game-Session"));

        Console.WriteLine($"Decompressing: {savePath}");
        Console.WriteLine($"          to : {outputDir}");
        Console.WriteLine();

        return SaveDecompressor.Decompress(savePath, outputDir);
    }

    private static void RunInit()
    {
        Console.WriteLine("=== Init ===");
        Console.WriteLine("Enter the full path to Barotrauma-Save-Decompressor-CLI.exe:");
        Console.Write("  > ");

        var input = Console.ReadLine()?.Trim().Trim('"');

        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("[ERROR] No path entered.");
            return;
        }

        if (!File.Exists(input))
        {
            Console.WriteLine($"[ERROR] File not found: {input}");
            return;
        }

        if (!input.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("[WARN] Path does not end in .exe — saving anyway.");
        }

        Config.SetDecompressorPath(input);
        Console.WriteLine("[OK] Decompressor path saved.");
        Console.WriteLine($"  {input}");
    }
}
