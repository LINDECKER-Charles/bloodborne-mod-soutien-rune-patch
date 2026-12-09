using Bloodborne.Formats;

namespace GuidanceRuneFix.Events;

/// <summary>
/// The event the mod adds to the Research Hall (m35), beside the game's crow event <see cref="GameIds.CrowEvent"/>. The
/// crow's lot holds two slots, each under its own flag: the rune under <see cref="ModIds.RuneObtained"/> (P), a Great
/// One's Wisdom under <see cref="ModIds.WisdomSlotFlag"/> (Q). The engine drops a slot only while its flag is off. This
/// event opens one of them when it starts, the rune's on the first copy and the Wisdom's on the cycles after, and keeps
/// the game's map flag <see cref="GameIds.CrowLotFlag"/> as the game would, so the crow leaves for the rest of the cycle
/// once its drop is picked up (<c>docs/SPEC.md</c> § 3.8).
/// <para>
/// It writes only P, Q and the crow's lot flag, and gives nothing. A client does nothing: the host guard comes before
/// anything is read or written. The branch is chosen when the event starts, on P. The first copy turns into the Wisdom
/// only on Guidance (1) worn while the crow lives, a rune obtained on an earlier cycle before the mod: never after the
/// crow's death, when the engine has already chosen its drop.
/// </para>
/// </summary>
internal static class CrowEvent
{
    /// <summary>What resting at a lamp does to the event: it starts over, as the game's crow event does.</summary>
    public const uint RestartOnRest = 1;

    /// <summary>The condition group of the game's host guard.</summary>
    public const sbyte Host = 15;

    /// <summary>The condition group a single wait is on, in the game's crow event.</summary>
    public const sbyte Awaited = 1;

    /// <summary>The first copy's wait, an OR group: the rune picked up, or <see cref="RuneWorn"/>.</summary>
    public const sbyte Either = -1;

    /// <summary>The AND group of the worn rune: Guidance (1)'s SpEffect on the player, and the crow alive.</summary>
    public const sbyte RuneWorn = 2;

    /// <summary>The Wisdom's wait, an OR group: whichever flag the engine sets when the Wisdom is picked up.</summary>
    public const sbyte WisdomPicked = -2;

    /// <summary>The label of the Great One's Wisdom.</summary>
    public const byte Wisdom = 0;

    /// <summary>The label of a drop picked up.</summary>
    public const byte Taken = 1;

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

        // P off: the first copy. The Wisdom's slot is closed, so the engine can drop the rune alone, unless the player
        // wears Guidance (1) while the crow lives. The rune's effect is read only within the wait, as the game reads a
        // rune's: worn, it was obtained before the mod.
        EventCode.SetFlag(ModIds.WisdomSlotFlag, true),
        EventCode.IfFlag(Either, true, ModIds.RuneObtained),
        EventCode.IfFlag(Either, true, GameIds.CrowLotFlag),
        EventCode.IfCharacterHasSpEffect(RuneWorn, true, EventCode.Player, GameIds.GuidanceSpEffect),
        EventCode.IfCharacterDead(RuneWorn, false, GameIds.Crow),
        EventCode.IfGroup(Either, true, RuneWorn),
        EventCode.IfGroup(EventCode.Main, true, Either),
        EventCode.GotoIfFlag(Taken, true, ModIds.RuneObtained),
        EventCode.GotoIfFlag(Taken, true, GameIds.CrowLotFlag),

        // Worn: P closes the rune's slot before the crow's death, as on a later cycle.
        EventCode.SetFlag(ModIds.RuneObtained, true),

        // P on: the Wisdom's slot opens, the rune's stays closed by P. The engine drops the Wisdom at the crow's death.
        EventCode.Label(Wisdom),
        EventCode.SetFlag(ModIds.WisdomSlotFlag, false),
        EventCode.IfFlag(WisdomPicked, true, ModIds.WisdomSlotFlag),
        EventCode.IfFlag(WisdomPicked, true, GameIds.CrowLotFlag),
        EventCode.IfGroup(EventCode.Main, true, WisdomPicked),

        // Picked up: the engine set the slot's flag, the lot's, or both. Both are kept, so the rune counts as obtained and
        // the crow's lot is taken as the game counts it.
        EventCode.Label(Taken),
        EventCode.SetFlag(ModIds.RuneObtained, true),
        EventCode.SetFlag(GameIds.CrowLotFlag, true),
        EventCode.End(),
    ]);
}
