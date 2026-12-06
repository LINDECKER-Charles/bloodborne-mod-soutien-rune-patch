using System.Buffers.Binary;
using System.Globalization;
using Bloodborne.Formats;
using Bloodborne.Modding;

namespace GuidanceRuneFix.Events;

/// <summary>A param row <see cref="GameCheck"/> relies on, and the integer fields it expects of it.</summary>
/// <param name="Table">The table's file name in <c>gameparam.parambnd</c>, without <c>.param</c>.</param>
/// <param name="What">What the row is, for the user.</param>
internal sealed record ExpectedRow(string Table, int Id, string What, IReadOnlyDictionary<string, long> Fields)
{
    public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"{Table}[{Id}] ({What})");
}

/// <summary>
/// What <see cref="GameCheck"/> judges, read once from the game: the expected rows as the game has them (absent when
/// the game lacks the row), where the game cites a flag of the mod, and the Research Hall's events. Kept apart from
/// the reading, so that the judgement runs in memory.
/// </summary>
/// <param name="Rows">Each expected row found, by (table, id), with the values of its expected fields.</param>
/// <param name="ModFlagUses">Each place where the game's events or params cite a flag of <see cref="ModIds.Flags"/>.</param>
/// <param name="ResearchHall">The events of <see cref="GameIds.ResearchHallEvents"/>.</param>
internal sealed record GameFacts(
    IReadOnlyDictionary<(string Table, int Id), IReadOnlyDictionary<string, long>> Rows,
    IReadOnlyList<string> ModFlagUses,
    IReadOnlyList<EmevdEvent> ResearchHall)
{
    private const string EventFolder = "event";
    private const string EventFilePattern = "*.emevd.dcx";

    /// <summary>Reads, in the files the game loads (the dump and its update, never a mod), what the check needs.</summary>
    public static GameFacts Read(GameInstall game, IReadOnlyList<ExpectedRow> expected)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(expected);
        var defs = ParamDefCatalog.Load(game);
        var gameParam = GameParamArchive.Read(File.ReadAllBytes(game.Resolve(GamePaths.GameParam)));

        var rows = new Dictionary<(string, int), IReadOnlyDictionary<string, long>>();
        foreach (var row in expected)
        {
            if (gameParam.Open(row.Table + ".param", defs).Find(row.Id) is { } found)
            {
                rows[(row.Table, row.Id)] = row.Fields.Keys.ToDictionary(field => field, found.GetInteger, StringComparer.Ordinal);
            }
        }

        var uses = new List<string>();
        foreach (var path in EventFiles(game))
        {
            uses.AddRange(FlagUses(path, ReadEvents(game, path).Events));
        }

        uses.AddRange(FlagUses(gameParam, defs));
        return new GameFacts(rows, uses, ReadEvents(game, GameIds.ResearchHallEvents).Events);
    }

    public static Emevd ReadEvents(GameInstall game, string gamePath)
    {
        ArgumentNullException.ThrowIfNull(game);
        return Emevd.Read(Dcx.Decompress(File.ReadAllBytes(game.Resolve(gamePath))).Body);
    }

    /// <summary>
    /// Where <paramref name="events"/> cite a flag of the mod: an event of that number (its flag), an argument of that
    /// value (arguments are 4-byte aligned), or an event started there (2000:0 sets the flag of its event plus its slot).
    /// </summary>
    internal static IEnumerable<string> FlagUses(string gamePath, IEnumerable<EmevdEvent> events)
    {
        ArgumentNullException.ThrowIfNull(events);
        foreach (var @event in events)
        {
            if (ModIds.Flags.Contains(@event.Id))
            {
                yield return $"{gamePath} : l'événement {@event.Id} porte un drapeau du mod.";
            }

            for (var line = 0; line < @event.Instructions.Count; line++)
            {
                var instruction = @event.Instructions[line];
                if (CitesModFlag(instruction.Arguments.Span))
                {
                    yield return $"{gamePath} : événement {@event.Id}, ligne {line} : {instruction}.";
                }

                if (instruction.Is(2000, 0) && StartsOnModFlag(instruction.Arguments.Span))
                {
                    yield return $"{gamePath} : événement {@event.Id}, ligne {line} : lance un événement sur un drapeau du mod ({instruction}).";
                }
            }
        }
    }

    private static bool CitesModFlag(ReadOnlySpan<byte> arguments)
    {
        for (var at = 0; at + 4 <= arguments.Length; at += 4)
        {
            if (ModIds.Flags.Contains(BinaryPrimitives.ReadInt32LittleEndian(arguments[at..])))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>2000:0 arguments: the slot, then the event's ID.</summary>
    private static bool StartsOnModFlag(ReadOnlySpan<byte> arguments) =>
        arguments.Length >= 8 &&
        ModIds.Flags.Contains((long)BinaryPrimitives.ReadInt32LittleEndian(arguments[4..]) + BinaryPrimitives.ReadInt32LittleEndian(arguments));

    /// <summary>The integer fields named after a flag, of every row of every table, that hold a flag of the mod.</summary>
    private static IEnumerable<string> FlagUses(GameParamArchive gameParam, ParamDefCatalog defs)
    {
        foreach (var entry in gameParam.Archive.Entries.Where(e => e.Name.EndsWith(".param", StringComparison.OrdinalIgnoreCase)))
        {
            var table = gameParam.Open(entry.Name, defs);
            var fields = table.Layout.Fields
                .Where(f => !f.IsBitField && f.Field.StorageType is ("s16" or "u16" or "s32" or "u32") &&
                            f.Field.Name.Contains("flag", StringComparison.OrdinalIgnoreCase))
                .ToList();
            foreach (var row in table.Rows)
            {
                foreach (var field in fields.Where(f => ModIds.Flags.Contains(row.GetInteger(f))))
                {
                    yield return $"{entry.Name}[{row.Id}].{field.Field.Name} = {row.GetInteger(field)}.";
                }
            }
        }
    }

    /// <summary>Every event file the game loads: those of the dump, and those its update adds.</summary>
    private static IEnumerable<string> EventFiles(GameInstall game) =>
        new[] { game.Root, game.UpdateRoot }
            .OfType<string>()
            .Select(root => Path.Combine(root, GamePaths.DataFolder, EventFolder))
            .Where(Directory.Exists)
            .SelectMany(folder => Directory.EnumerateFiles(folder, EventFilePattern))
            .Select(path => $"{EventFolder}/{Path.GetFileName(path)}")
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Order(StringComparer.OrdinalIgnoreCase);
}
