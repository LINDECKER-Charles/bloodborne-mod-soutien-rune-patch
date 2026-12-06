using System.Text.Json;

namespace GuidanceRuneFix;

/// <summary>Machine-specific folders (<c>local.settings.json</c>, not versioned); the command line overrides them.</summary>
/// <param name="GameDir">The dumped game (holds <c>dvdroot_ps4</c>).</param>
/// <param name="BbportDir">bbport's folder (holds <c>Bloodborne.exe</c>).</param>
/// <param name="Shadps4GameDir">The game shadPS4 runs (holds <c>eboot.bin</c>), never deduced from <paramref name="GameDir"/>.</param>
internal sealed record LocalSettings(string? GameDir, string? BbportDir, string? Shadps4GameDir)
{
    public const string FileName = "local.settings.json";

    public static LocalSettings None { get; } = new(null, null, null);

    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    /// <summary>The first settings file beside the tool, else in the working folder; none means no folder set.</summary>
    public static LocalSettings Load() =>
        new[] { AppContext.BaseDirectory, Environment.CurrentDirectory }
            .Select(dir => Path.Combine(dir, FileName))
            .FirstOrDefault(File.Exists) is { } path
            ? Load(path)
            : None;

    /// <exception cref="ModException">The file is not valid JSON.</exception>
    public static LocalSettings Load(string path)
    {
        try
        {
            var read = JsonSerializer.Deserialize<LocalSettings>(File.ReadAllText(path), Options) ?? None;
            return new LocalSettings(Folder(read.GameDir), Folder(read.BbportDir), Folder(read.Shadps4GameDir));
        }
        catch (JsonException e)
        {
            throw new ModException($"{path} n'est pas un JSON valide : {e.Message}", e);
        }
    }

    private static string? Folder(string? value) => string.IsNullOrWhiteSpace(value) ? null : value;
}
