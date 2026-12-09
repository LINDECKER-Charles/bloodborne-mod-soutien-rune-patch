using System.Reflection;
using Bloodborne.Formats;
using Bloodborne.Modding;
using GuidanceRuneFix.Events;

namespace GuidanceRuneFix.Packaging;

/// <summary>
/// Writes the fix as a bbmod package (<c>bbmod.json</c> and the files it cites), never a whole game file: fields of the
/// crow's lot (<c>param</c>), and the crow's event with the line that starts it (<c>emevd</c> fragment of m35). The
/// merger applies them to the files the game loads, other mods included.
/// </summary>
internal static class PackageBuilder
{
    public const string Name = "Guidance Rune Fix";

    /// <summary>
    /// The Wisdom's weight in the crow's lot, against the rune's <see cref="GameIds.CrowLotWeight"/>: alone in the draw
    /// it always drops, beside the open rune's slot it all but never does (<c>docs/SPEC.md</c> § 3.8).
    /// </summary>
    public const int ReplacementWeight = 1;

    /// <summary>
    /// The crow lot's fields the fix sets (<c>docs/SPEC.md</c> § 3.8), each empty in the game: the rune's slot gets P as
    /// its own flag, a second slot drops one Great One's Wisdom under Q. The lot's own flag stays the game's.
    /// </summary>
    public static IReadOnlyList<ParamFieldChange> LotChanges { get; } =
    [
        new(GameIds.CrowLot, "getItemFlagId01", ParamOperation.Set, ModIds.RuneObtained),
        new(GameIds.CrowLot, "lotItemId02", ParamOperation.Set, GameIds.Replacement),
        new(GameIds.CrowLot, "lotItemCategory02", ParamOperation.Set, GameIds.GoodsCategory),
        new(GameIds.CrowLot, "lotItemBasePoint02", ParamOperation.Set, ReplacementWeight),
        new(GameIds.CrowLot, "lotItemNum02", ParamOperation.Set, 1),
        new(GameIds.CrowLot, "getItemFlagId02", ParamOperation.Set, ModIds.WisdomSlotFlag),
    ];

    /// <summary>The m35 fragment, relative to the package's folder.</summary>
    public const string FragmentPath = "events/m35_00_00_00.emevd";

    public static string Version { get; } =
        typeof(PackageBuilder).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion.Split('+')[0]
        ?? throw new InvalidOperationException("Version de l'outil introuvable.");

    /// <summary>The package's manifest: the mod's reservations, the crow lot's fields, and the m35 fragment.</summary>
    public static ModManifest Manifest() => new(
        BbmodStandard.Version,
        ModIds.PackageId,
        Name,
        Version,
        0,
        ModIds.Reservations,
        [
            new ParamPatch("ItemLotParam", LotChanges),
            new EmevdPatch(GameIds.ResearchHallEvents, FragmentPath),
        ]);

    /// <summary>Builds the package from <paramref name="game"/> into <c>&lt;outRoot&gt;/guidance-rune-fix</c>, replaced if present.</summary>
    /// <returns>The package folder.</returns>
    /// <exception cref="ModException">The game is not the one the fix was made for, or the folder belongs to someone else.</exception>
    public static string Build(GameInstall game, string outRoot)
    {
        ArgumentNullException.ThrowIfNull(game);
        GameCheck.Check(game);
        return Write(outRoot, Manifest(), new Dictionary<string, byte[]> { [FragmentPath] = EventsFragment(game) });
    }

    /// <summary>
    /// The m35 EMEVD fragment (standard § 4.2): event 0 starts the crow's event, which follows. The layout comes from the
    /// map's own file, whose events are dropped: the merger ignores the fragment's strings and linked files.
    /// </summary>
    internal static byte[] EventsFragment(GameInstall game)
    {
        var template = GameFacts.ReadEvents(game, GameIds.ResearchHallEvents);
        template.Events.Clear();
        template.Events.Add(new EmevdEvent(0, 0, [StartLine]));
        template.Events.Add(CrowEvent.Build());
        return template.Write();
    }

    /// <summary>The line the fragment appends to m35 event 0: the crow's event, in slot 0, without arguments.</summary>
    internal static EmevdInstruction StartLine => EventCode.Start(0, ModIds.CrowEvent, 0);

    private static string Write(string outRoot, ModManifest manifest, IReadOnlyDictionary<string, byte[]> files)
    {
        var folder = Path.GetFullPath(Path.Combine(outRoot, manifest.Id));
        var staging = folder + ".new";
        if (Directory.Exists(staging))
        {
            Directory.Delete(staging, recursive: true);
        }

        foreach (var (relative, data) in files)
        {
            var path = Path.Combine(staging, relative.Replace('/', Path.DirectorySeparatorChar));
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllBytes(path, data);
        }

        File.WriteAllText(Path.Combine(staging, BbmodStandard.ManifestFileName), manifest.ToJson());

        // The written package must load as the merger will load it: a manifest it refuses never leaves the staging folder.
        ModPackage.Load(staging);
        if (Directory.Exists(folder))
        {
            // Only a package of this mod is replaced: any other folder of that name is the user's.
            if (!IsOwnPackage(folder))
            {
                Directory.Delete(staging, recursive: true);
                throw new ModException($"{folder} existe et n'est pas un paquet {manifest.Id} : rien n'est remplacé.");
            }

            Directory.Delete(folder, recursive: true);
        }

        Directory.Move(staging, folder);
        return folder;
    }

    private static bool IsOwnPackage(string folder)
    {
        try
        {
            return ModPackage.Load(folder).Id == ModIds.PackageId;
        }
        catch (Exception e) when (e is BbmodException or IOException)
        {
            return false;
        }
    }
}
