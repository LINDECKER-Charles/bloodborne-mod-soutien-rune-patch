using Bloodborne.Formats;
using Bloodborne.Modding;
using Bloodborne.Modding.Merging;
using Bloodborne.Tests;
using GuidanceRuneFix.Events;
using GuidanceRuneFix.Packaging;

namespace GuidanceRuneFix.Tests;

/// <summary>
/// The package merged over the user's dumped game alone (skipped without one): the game's own events and params come
/// out untouched, but for the line that starts the crow's event and the crow lot's fields (<c>docs/SPEC.md</c> § 3.8).
/// </summary>
public sealed class MergedGameTests : IDisposable
{
    private readonly DirectoryInfo _out = Directory.CreateTempSubdirectory("bb-guidance-rune-fix-merge-");

    public void Dispose() => _out.Delete(recursive: true);

    [Fact]
    public void The_merge_writes_the_Research_Halls_events_and_gameparam_only()
    {
        var (_, merged) = Merge();

        Assert.Equal(
            new[] { GameIds.ResearchHallEvents, GamePaths.GameParam }.Order(StringComparer.OrdinalIgnoreCase),
            merged.Files.Keys.Order(StringComparer.OrdinalIgnoreCase));
    }

    [Fact]
    public void The_games_events_are_kept_and_event_0_gains_one_line()
    {
        var (game, merged) = Merge();
        var original = GameFacts.ReadEvents(game, GameIds.ResearchHallEvents);

        var events = Emevd.Read(Dcx.Decompress(merged.Files[GameIds.ResearchHallEvents]).Body);

        Assert.Equal([.. original.Events.Select(e => e.Id), ModIds.CrowEvent], events.Events.Select(e => e.Id));
        foreach (var before in original.Events.Where(e => e.Id != 0))
        {
            EventAssert.Same(before, events.Find(before.Id)!);
        }

        var constructor = events.Find(0)!.Instructions;
        Assert.Equal(original.Find(0)!.Instructions.Count + 1, constructor.Count);
        Assert.All(original.Find(0)!.Instructions.Zip(constructor), pair => Assert.True(pair.First.SameAs(pair.Second)));
        Assert.True(constructor[^1].SameAs(PackageBuilder.StartLine));
        EventAssert.Same(CrowEvent.Build(), events.Find(ModIds.CrowEvent)!);
    }

    [Fact]
    public void Gameparam_differs_from_the_game_by_the_crow_lots_set_fields_alone()
    {
        var (game, merged) = Merge();
        var before = GameParamArchive.Read(File.ReadAllBytes(game.Resolve(GamePaths.GameParam)));
        var after = GameParamArchive.Read(merged.Files[GamePaths.GameParam]);

        Assert.Equal(before.Archive.Entries.Select(e => (e.Id, e.Name, e.Size)), after.Archive.Entries.Select(e => (e.Id, e.Name, e.Size)));
        var changed = before.Archive.Entries
            .Where(e => !before.Archive.Open(e).Span.SequenceEqual(after.Archive.Open(after.Archive.Find(e.Name)).Span))
            .Select(e => e.Name)
            .ToList();
        Assert.Equal(["ItemLotParam.param"], changed);

        var defs = ParamDefCatalog.Load(game);
        var lotsBefore = before.Open("ItemLotParam.param", defs);
        var lotsAfter = after.Open("ItemLotParam.param", defs);
        var oldBytes = before.Archive.Open(before.Archive.Find("ItemLotParam.param")).ToArray();
        var newBytes = after.Archive.Open(after.Archive.Find("ItemLotParam.param")).ToArray();
        var row = lotsBefore.Find(GameIds.CrowLot)!;
        var fields = PackageBuilder.LotChanges.Select(change => (Change: change, Field: lotsBefore.Layout[change.Field])).ToList();
        var differing = Enumerable.Range(0, oldBytes.Length).Where(i => oldBytes[i] != newBytes[i]).ToList();

        Assert.NotEmpty(differing);
        Assert.All(differing, at => Assert.Contains(fields, f => at >= row.Offset + f.Field.Offset && at < row.Offset + f.Field.Offset + f.Field.Size));
        Assert.All(fields, f => Assert.Equal(0, row.GetInteger(f.Field)));
        Assert.All(fields, f => Assert.Equal(f.Change.Value, lotsAfter.Find(GameIds.CrowLot)!.GetInteger(f.Field)));
        Assert.Equal(GameIds.CrowLotFlag, lotsAfter.Find(GameIds.CrowLot)!.GetInteger(lotsBefore.Layout["getItemFlagId"]));
    }

    private (GameInstall Game, MergeResult Merged) Merge()
    {
        var game = TestGame.Require();
        var package = ModPackage.Load(PackageBuilder.Build(game, _out.FullName));
        return (game, Merger.Merge([package], new DumpBases(game)));
    }

    /// <summary>The dumped game alone as the merge's base, without bbport's layers or other mods.</summary>
    private sealed class DumpBases(GameInstall game) : IBaseFiles
    {
        public BaseFile? Find(string gamePath) =>
            game.Resolve(gamePath) is var path && File.Exists(path) ? new BaseFile(gamePath, "jeu", path) : null;
    }
}
