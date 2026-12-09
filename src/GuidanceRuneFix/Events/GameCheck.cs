using System.Globalization;
using Bloodborne.Formats;

namespace GuidanceRuneFix.Events;

/// <summary>
/// Verifies, before anything is written, that the game is the one the fix was made for (<c>docs/SPEC.md</c> § 6): the
/// crow's lot, the crow's NPC and its rune as the mod changes them, the rune's effect the mod reads, the replacement item, the game's crow event and the
/// line that starts it, and the mod's identifiers free in the game. Another version of the game, or a mod that changed
/// one of them, is refused rather than guessed at.
/// </summary>
internal static class GameCheck
{
    /// <summary>Bytes of <c>2000:0</c> before the started event's own arguments: the slot and the event's ID.</summary>
    private const int StartHeaderSize = 8;

    /// <summary>The multiplayer state in which the game's crow event leaves the lot flag out of its wait (1003:5).</summary>
    private const byte CrowEventSkippedState = 1;

    /// <summary>The rows the fix relies on, with the fields it expects (§ 6, points 1 to 4).</summary>
    public static IReadOnlyList<ExpectedRow> ExpectedRows { get; } =
    [
        new("ItemLotParam", GameIds.CrowLot, "butin du corbeau", CrowLotFields()),
        new("NpcParam", GameIds.CrowNpc, "corbeau", NpcLotFields()),
        new("GemGenParam", GameIds.GuidanceRune, "rune Soutien (1)", new Dictionary<string, long>(StringComparer.Ordinal)
        {
            ["gemeffectGenParam_0"] = GameIds.GuidanceEffect,
            ["gemeffectGenParamType_0"] = GameIds.GuidanceEffectType,
        }),
        new("GemeffectParam", GameIds.GuidanceEffect, "effet de Soutien (1)", new Dictionary<string, long>(StringComparer.Ordinal)
        {
            ["speffectId"] = GameIds.GuidanceSpEffect,
        }),
        new("EquipParamGoods", GameIds.Replacement, "Sagesse du Grand", new Dictionary<string, long>(StringComparer.Ordinal)),
    ];

    /// <summary>The line of m35 event 0 that starts the game's crow event.</summary>
    public static EmevdInstruction CrowEventStart { get; } =
        EventCode.Start(GameIds.CrowEventSlot, GameIds.CrowEvent, GameIds.Crow, GameIds.CrowLotFlag);

    /// <exception cref="ModException">Something differs; every difference is listed.</exception>
    public static void Check(GameInstall game)
    {
        ArgumentNullException.ThrowIfNull(game);
        var problems = Problems(GameFacts.Read(game, ExpectedRows));
        if (problems.Count > 0)
        {
            throw new ModException(
                $"Le jeu ne correspond pas à celui pour lequel le mod est fait (Bloodborne 1.09), rien n'est écrit :{Environment.NewLine}  " +
                string.Join($"{Environment.NewLine}  ", problems));
        }
    }

    /// <summary>Every difference between <paramref name="facts"/> and what the fix expects of the game.</summary>
    public static IReadOnlyList<string> Problems(GameFacts facts)
    {
        ArgumentNullException.ThrowIfNull(facts);
        var problems = new List<string>();
        foreach (var row in ExpectedRows)
        {
            if (!facts.Rows.TryGetValue((row.Table, row.Id), out var actual))
            {
                problems.Add($"{row} : ligne absente.");
                continue;
            }

            foreach (var (field, expected) in row.Fields)
            {
                var found = actual.TryGetValue(field, out var value);
                if (!found || value != expected)
                {
                    var shown = found ? value.ToString(CultureInfo.InvariantCulture) : "rien";
                    problems.Add(string.Create(CultureInfo.InvariantCulture, $"{row} : {field} vaut {shown} au lieu de {expected}."));
                }
            }
        }

        problems.AddRange(facts.ModFlagUses.Select(use => $"Un drapeau du mod ({ModIds.Flags}) sert déjà au jeu : {use}"));
        problems.AddRange(ResearchHallProblems(facts.ResearchHall));
        return problems;
    }

    /// <summary>What differs, in the Research Hall's events, from what the fix expects (§ 6, points 5 and 7).</summary>
    internal static IReadOnlyList<string> ResearchHallProblems(IReadOnlyList<EmevdEvent> events)
    {
        ArgumentNullException.ThrowIfNull(events);
        var where = $"Laboratoires ({GameIds.ResearchHallEvents})";
        var problems = events
            .Where(e => ModIds.ResearchHallEvents.Contains(e.Id))
            .Select(e => $"{where} : l'événement {e.Id} existe déjà ; il est réservé au mod ({ModIds.ResearchHallEvents}).")
            .ToList();
        if (events.SingleOrDefault(e => e.Id == 0) is not { } constructor)
        {
            problems.Add($"{where} : pas d'événement 0.");
            return problems;
        }

        if (!constructor.Instructions.Any(CrowEventStart.SameAs))
        {
            problems.Add($"{where} : l'événement 0 ne lance plus l'événement du corbeau ({CrowEventStart}).");
        }
        else if (events.SingleOrDefault(e => e.Id == GameIds.CrowEvent) is not { } crow)
        {
            problems.Add($"{where} : l'événement {GameIds.CrowEvent} (corbeau) n'existe plus.");
        }
        else if (crow.RestBehavior != CrowEvent.RestartOnRest)
        {
            problems.Add($"{where} : l'événement {GameIds.CrowEvent} ne repart plus au repos.");
        }
        else if (Started(crow, CrowEventStart.Arguments.Span[StartHeaderSize..]) is not { } instructions)
        {
            problems.Add($"{where} : les paramètres de l'événement {GameIds.CrowEvent} ne correspondent plus à ses instructions.");
        }
        else if (FirstDifference(instructions, GameCrowEvent()) is { } difference)
        {
            problems.Add($"{where} : l'événement {GameIds.CrowEvent} a changé ({difference}).");
        }

        return problems;
    }

    /// <summary>
    /// The game's crow event, as it runs once started with the crow and its lot flag: once over, it disables the crow;
    /// until then, for the host, it waits for the lot flag and ends.
    /// </summary>
    internal static IReadOnlyList<EmevdInstruction> GameCrowEvent() =>
    [
        EventCode.GotoIfFlag(0, false, 0, FlagReference.ThisEventInSlot),
        EventCode.SetCharacterEnabled(GameIds.Crow, false),
        EventCode.End(),
        EventCode.Label(0),
        EventCode.IfCharacterType(CrowEvent.Awaited, EventCode.Player, EventCode.HostType),
        EventCode.SkipIfMultiplayerState(1, CrowEventSkippedState),
        EventCode.IfFlag(CrowEvent.Awaited, true, GameIds.CrowLotFlag),
        EventCode.IfGroup(EventCode.Main, true, CrowEvent.Awaited),
        EventCode.WaitSeconds(0),
    ];

    /// <summary>
    /// The instructions of <paramref name="started"/> once its parameters copied <paramref name="arguments"/> into them;
    /// <see langword="null"/> when a parameter reaches outside of them.
    /// </summary>
    internal static IReadOnlyList<EmevdInstruction>? Started(EmevdEvent started, ReadOnlySpan<byte> arguments)
    {
        ArgumentNullException.ThrowIfNull(started);
        var bodies = started.Instructions.Select(i => i.Arguments.ToArray()).ToList();
        foreach (var parameter in started.Parameters)
        {
            if (parameter.InstructionIndex < 0 || parameter.InstructionIndex >= bodies.Count || parameter.ByteCount < 0 ||
                parameter.SourceStartByte < 0 || parameter.SourceStartByte + parameter.ByteCount > arguments.Length)
            {
                return null;
            }

            var body = bodies[(int)parameter.InstructionIndex];
            if (parameter.TargetStartByte < 0 || parameter.TargetStartByte + parameter.ByteCount > body.Length)
            {
                return null;
            }

            arguments.Slice((int)parameter.SourceStartByte, parameter.ByteCount).CopyTo(body.AsSpan((int)parameter.TargetStartByte));
        }

        return [.. started.Instructions.Select((instruction, index) => instruction with { Arguments = bodies[index] })];
    }

    /// <summary>
    /// Slot 1 holds the rune alone, at full weight, once; slots 2 to 8 hold nothing; no slot has a flag of its own; the
    /// lot flag is the map's.
    /// </summary>
    private static Dictionary<string, long> CrowLotFields()
    {
        var fields = new Dictionary<string, long>(StringComparer.Ordinal) { ["getItemFlagId"] = GameIds.CrowLotFlag };
        for (var slot = 1; slot <= GameIds.LotSlots; slot++)
        {
            var first = slot == 1;
            var suffix = slot.ToString("00", CultureInfo.InvariantCulture);
            fields["lotItemId" + suffix] = first ? GameIds.GuidanceRune : 0;
            fields["lotItemCategory" + suffix] = first ? GameIds.GemCategory : 0;
            fields["lotItemBasePoint" + suffix] = first ? GameIds.CrowLotWeight : 0;
            fields["lotItemNum" + suffix] = first ? 1 : 0;
            fields["getItemFlagId" + suffix] = 0;
        }

        return fields;
    }

    /// <summary>The crow drops its lot and nothing else.</summary>
    private static Dictionary<string, long> NpcLotFields()
    {
        var fields = new Dictionary<string, long>(StringComparer.Ordinal);
        for (var lot = 1; lot <= GameIds.NpcLots; lot++)
        {
            fields[$"itemLotId_{lot.ToString(CultureInfo.InvariantCulture)}"] = lot == 1 ? GameIds.CrowLot : -1;
        }

        return fields;
    }

    private static string? FirstDifference(IReadOnlyList<EmevdInstruction> actual, IReadOnlyList<EmevdInstruction> expected)
    {
        for (var index = 0; index < Math.Max(actual.Count, expected.Count); index++)
        {
            var found = index < actual.Count ? actual[index] : null;
            var wanted = index < expected.Count ? expected[index] : null;
            if (found is null || wanted is null || !found.SameAs(wanted))
            {
                return $"ligne {index} : {found?.ToString() ?? "absente"} au lieu de {wanted?.ToString() ?? "rien"}";
            }
        }

        return null;
    }
}
