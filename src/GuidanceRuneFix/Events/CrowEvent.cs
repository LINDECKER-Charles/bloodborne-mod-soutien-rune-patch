using Bloodborne.Formats;

namespace GuidanceRuneFix.Events;

/// <summary>
/// The event the mod adds to the Research Hall (m35), beside the game's crow event <see cref="GameIds.CrowEvent"/>. The
/// crow's lot now carries the mod's lasting flag <see cref="ModIds.RuneObtained"/> (P) instead of the map flag
/// <see cref="GameIds.CrowLotFlag"/>: the engine sets P when the rune is picked up and drops the lot no more. This event
/// keeps the game's map flag as the game would, so the crow leaves for the rest of the cycle, and gives a Great One's
/// Wisdom in place of the rune on the cycles after the first (<c>docs/SPEC.md</c> § 3.2).
/// <para>
/// It writes only P and the crow's lot flag, and gives only <see cref="GameIds.Replacement"/>. A client does nothing:
/// the host guard comes before anything is read or written. The branch is chosen when the event starts, on P. The first
/// copy turns into the Wisdom only on Guidance (1) worn while the crow lives, a rune obtained on an earlier cycle before
/// the mod: never after the crow's death, when the engine has already chosen its drop.
/// </para>
/// </summary>
internal static class CrowEvent
{
    /// <summary>What resting at a lamp does to the event: it starts over, as the game's crow event does.</summary>
    public const uint RestartOnRest = 1;

    /// <summary>The condition group of the game's host guard.</summary>
    public const sbyte Host = 15;

    /// <summary>The condition group a single wait is on.</summary>
    public const sbyte Awaited = 1;

    /// <summary>The first copy's wait, an OR group: the rune picked up, or <see cref="RuneWorn"/>.</summary>
    public const sbyte Either = -1;

    /// <summary>The AND group of the worn rune: Guidance (1)'s SpEffect on the player, and the crow alive.</summary>
    public const sbyte RuneWorn = 2;

    /// <summary>The label of the Great One's Wisdom.</summary>
    public const byte Wisdom = 0;

    /// <summary>The number of flags holding the event value 2003:43 gives as many items as: P alone, on in its branch.</summary>
    public const int ReplacementBits = 1;

    public static EmevdEvent Build() => new(ModIds.CrowEvent, RestartOnRest,
    [
        // Host only: a client's world flags are never read nor written.
        EventCode.IfCharacterType(Host, EventCode.Player, EventCode.HostType),
        EventCode.EndIfGroup(false, Host),

        // Bridge: the lot was taken in this cycle before the mod. P catches up with the rune, and the game keeps the crow away.
        EventCode.SkipIfFlag(2, false, GameIds.CrowLotFlag),
        EventCode.SetFlag(ModIds.RuneObtained, true),
        EventCode.End(),

        // The branch, chosen now on P: on, the rune was obtained on an earlier cycle.
        EventCode.GotoIfFlag(Wisdom, true, ModIds.RuneObtained),

        // P off: the first copy, dropped by the engine, unless the player wears Guidance (1) while the crow lives. The
        // rune's effect is read only within the wait, as the game reads a rune's: worn, it was obtained before the mod.
        EventCode.IfFlag(Either, true, ModIds.RuneObtained),
        EventCode.IfCharacterHasSpEffect(RuneWorn, true, EventCode.Player, GameIds.GuidanceSpEffect),
        EventCode.IfCharacterDead(RuneWorn, false, GameIds.Crow),
        EventCode.IfGroup(Either, true, RuneWorn),
        EventCode.IfGroup(EventCode.Main, true, Either),

        // Picked up: the engine set P. The crow's lot is taken as the game counts it.
        EventCode.SkipIfFlag(2, false, ModIds.RuneObtained),
        EventCode.SetFlag(GameIds.CrowLotFlag, true),
        EventCode.End(),

        // Worn: P before the crow's death, so the engine drops nothing, as on a later cycle.
        EventCode.SetFlag(ModIds.RuneObtained, true),

        // P on: one Great One's Wisdom instead of the rune (as many as P holds, 1), then the crow's lot is taken as the game counts it.
        EventCode.Label(Wisdom),
        EventCode.IfCharacterDead(Awaited, true, GameIds.Crow),
        EventCode.IfGroup(EventCode.Main, true, Awaited),
        EventCode.GiveItem(EventCode.Goods, GameIds.Replacement, ModIds.RuneObtained, ReplacementBits),
        EventCode.SetFlag(GameIds.CrowLotFlag, true),
        EventCode.End(),
    ]);
}
