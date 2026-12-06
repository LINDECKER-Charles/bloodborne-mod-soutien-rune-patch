using Bloodborne.Modding;

namespace GuidanceRuneFix;

/// <summary>
/// The identifiers this mod owns, as registered for <c>guidance-rune-fix</c> in the bbmod registry
/// (<c>lib/bloodborne-formats/docs/bbmod/REGISTRE.md</c>), each free in the game 1.09 (<c>docs/SPEC.md</c> § 3.4 and § 4).
/// </summary>
internal static class ModIds
{
    public const string PackageId = "guidance-rune-fix";

    /// <summary>Events added to <c>event/m35_00_00_00.emevd.dcx</c>, the Research Hall.</summary>
    public static readonly IdRange ResearchHallEvents = new(13509990, 13509999);

    /// <summary>The crow's event, first of <see cref="ResearchHallEvents"/>.</summary>
    public const int CrowEvent = 13509990;

    /// <summary>
    /// Global event flags, in the range of the game's own lasting flags (6674 of Ludwig's Guidance, 6813 of the League):
    /// only <see cref="RuneObtained"/> is used, the rest of the ten is kept for the mod.
    /// </summary>
    public static readonly IdRange Flags = new(6730, 6739);

    /// <summary>
    /// P: on once the player picked up the crow's Guidance (1) in this save. It becomes the flag of the crow's item lot,
    /// so the engine sets it on pickup and never drops the rune again; the crow's event reads it.
    /// </summary>
    public const int RuneObtained = 6730;

    public static IReadOnlyList<IdRange> Events { get; } = [ResearchHallEvents];

    public static IReadOnlyList<IdRange> EventFlags { get; } = [Flags];

    public static Reservations Reservations { get; } = new(EventFlags, Events, []);
}
