namespace GuidanceRuneFix.Events;

/// <summary>
/// Identifiers of the game (1.09) the fix relies on, read in its params, event and map files (<c>docs/SPEC.md</c> § 2).
/// <see cref="GameCheck"/> verifies, before anything is written, that the game still uses them this way.
/// </summary>
internal static class GameIds
{
    /// <summary>The Research Hall's events (m35).</summary>
    public const string ResearchHallEvents = "event/m35_00_00_00.emevd.dcx";

    /// <summary>The Carrion Crow of the Research Hall that drops Guidance (1): part <c>c1170_0001</c> of m35.</summary>
    public const int Crow = 3500781;

    /// <summary>The crow's NpcParam row; its <c>itemLotId_1</c> is <see cref="CrowLot"/>, its other lots none.</summary>
    public const int CrowNpc = 117351;

    /// <summary>The crow's item lot: Guidance (1) alone, at full weight.</summary>
    public const int CrowLot = 11703510;

    /// <summary>
    /// The crow's lot flag in the game: a map flag, cleared by New Game+, which is why the rune comes back. The game's
    /// event <see cref="CrowEvent"/> waits on it to keep the crow away once its lot is taken.
    /// </summary>
    public const int CrowLotFlag = 53508100;

    /// <summary>
    /// The game's crow event, started by m35 event 0 (slot <see cref="CrowEventSlot"/>) with (<see cref="Crow"/>,
    /// <see cref="CrowLotFlag"/>): once over, it disables the crow; until then, for the host, it waits on the lot flag.
    /// </summary>
    public const int CrowEvent = 13500450;

    /// <summary>The slot m35 event 0 starts <see cref="CrowEvent"/> in.</summary>
    public const int CrowEventSlot = 3;

    /// <summary>Guidance (1), the rune of the crow's lot (GemGenParam).</summary>
    public const int GuidanceRune = 104000;

    /// <summary>The effect of <see cref="GuidanceRune"/> (GemeffectParam), and the type of its first effect slot.</summary>
    public const int GuidanceEffect = 1141000;

    /// <inheritdoc cref="GuidanceEffect"/>
    public const int GuidanceEffectType = 1;

    /// <summary>
    /// The SpEffect <see cref="GuidanceEffect"/> puts on the player while the rune is worn (its <c>speffectId</c>).
    /// Guidance (2) and (3) have their own, 141001 and 141002: this one is Guidance (1) alone.
    /// </summary>
    public const int GuidanceSpEffect = 141000;

    /// <summary>
    /// What the crow gives once the rune was obtained: a Great One's Wisdom (goods 1501), the user's choice. For Ludwig's
    /// Guidance (2), the game gives a Madman's Knowledge (1500).
    /// </summary>
    public const int Replacement = 1501;

    /// <summary>Item lot category of a gem (a rune), in ItemLotParam.</summary>
    public const int GemCategory = 8;

    /// <summary>Item lot category of goods, in ItemLotParam: that of the game's lots of <see cref="Replacement"/>.</summary>
    public const int GoodsCategory = 4;

    /// <summary>Weight of the rune in <see cref="CrowLot"/>: the only slot in the game, always drawn.</summary>
    public const int CrowLotWeight = 1000;

    /// <summary>Slots of an ItemLotParam row (<c>lotItemId01</c> to <c>lotItemId08</c>).</summary>
    public const int LotSlots = 8;

    /// <summary>Item lots of an NpcParam row (<c>itemLotId_1</c> to <c>itemLotId_6</c>).</summary>
    public const int NpcLots = 6;
}
