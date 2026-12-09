using System.Diagnostics;
using System.Text.Json;
using Bloodborne.Formats;
using Bloodborne.Modding;
using Bloodborne.Modding.Targets;

namespace GuidanceRuneFix.Deployment;

/// <summary>
/// A bbport install: its folder, the game it plays and its mods folder. Only the path keys of the launcher's settings
/// are read: that file also holds online credentials.
/// </summary>
internal sealed class BbportInstall
{
    private BbportInstall(string root, GameInstall game, string modsDir)
    {
        Root = root;
        Game = game;
        ModsDir = modsDir;
    }

    public string Root { get; }

    public GameInstall Game { get; }

    public string ModsDir { get; }

    public ModTarget Target => new BbportTarget(Root, ModsDir, Game);

    public static string LauncherSettingsPath =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "bbport-launcher", "settings.json");

    /// <summary>A bbport folder: its launcher and the script that loads its mods.</summary>
    public static bool IsBbport(string dir) =>
        File.Exists(Path.Combine(dir, "Bloodborne.exe")) && File.Exists(Path.Combine(dir, "scripts", "mods.py"));

    /// <summary>
    /// Opens bbport. Its folder: <paramref name="root"/>, else the nearest bbport folder above the launcher's game, else
    /// above this tool. Its game: <paramref name="gameDir"/>, else the launcher's, else <c>&lt;bbport&gt;\rom</c>. Its mods:
    /// <paramref name="modsDir"/>, else the launcher's <c>mods_dir</c>, else <c>&lt;bbport&gt;\mods</c>.
    /// </summary>
    /// <exception cref="ModException">No bbport folder was named or found.</exception>
    public static BbportInstall Open(string? root, string? gameDir, string? modsDir = null)
    {
        var launcher = LauncherPaths(LauncherSettingsPath);
        var launcherGame = launcher.GetValueOrDefault("game_dir");
        root ??= new[] { launcherGame, AppContext.BaseDirectory }
                     .OfType<string>()
                     .SelectMany(Ancestors)
                     .FirstOrDefault(IsBbport)
                 ?? throw new ModException("bbport introuvable : indique --bbport, ou \"bbportDir\" dans local.settings.json.");

        root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(root));
        if (!IsBbport(root))
        {
            throw new ModException($"{root} n'est pas un dossier bbport (Bloodborne.exe et scripts\\mods.py attendus).");
        }

        var game = GameInstall.Open(gameDir ?? launcherGame ?? Path.Combine(root, "rom"));
        modsDir ??= launcher.GetValueOrDefault("mods_dir") ?? Path.Combine(root, "mods");
        return new BbportInstall(root, game, Path.GetFullPath(modsDir));
    }

    /// <summary>The running processes started from bbport's folder: files must not change under a running game.</summary>
    public IReadOnlyList<string> RunningProcesses()
    {
        var running = new List<string>();
        foreach (var process in Process.GetProcesses())
        {
            using (process)
            {
                try
                {
                    if (process.MainModule?.FileName is { } file && file.StartsWith(Root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                    {
                        running.Add(Path.GetFileName(file));
                    }
                }
                catch (Exception e) when (e is System.ComponentModel.Win32Exception or InvalidOperationException or NotSupportedException)
                {
                    // Another user's or a protected process: not one bbport started.
                }
            }
        }

        return running;
    }

    /// <summary>The launcher's non-empty path settings, by key; nothing when the file is missing or unreadable.</summary>
    internal static Dictionary<string, string> LauncherPaths(string settingsPath)
    {
        var paths = new Dictionary<string, string>(StringComparer.Ordinal);
        if (!File.Exists(settingsPath))
        {
            return paths;
        }

        try
        {
            using var json = JsonDocument.Parse(File.ReadAllText(settingsPath));
            foreach (var key in (string[])["game_dir", "mods_dir"])
            {
                if (json.RootElement.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String &&
                    !string.IsNullOrWhiteSpace(value.GetString()))
                {
                    paths[key] = value.GetString()!;
                }
            }
        }
        catch (JsonException)
        {
            // An unreadable launcher file names nothing: the defaults apply.
        }

        return paths;
    }

    private static IEnumerable<string> Ancestors(string dir)
    {
        for (var folder = new DirectoryInfo(Path.GetFullPath(dir)); folder is not null; folder = folder.Parent)
        {
            yield return Path.TrimEndingDirectorySeparator(folder.FullName);
        }
    }
}
