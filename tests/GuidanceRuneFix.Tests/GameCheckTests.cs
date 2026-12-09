using Bloodborne.Formats;
using Bloodborne.Tests;
using GuidanceRuneFix.Events;

namespace GuidanceRuneFix.Tests;

/// <summary>
/// The game check over the facts it judges, built as the game 1.09 has them then altered one point at a time
/// (<c>docs/SPEC.md</c> § 6, no game needed), and over the user's dumped game (skipped without one).
/// </summary>
public sealed class GameCheckTests
{
    [Fact]
    public void The_game_as_the_fix_expects_it_passes()
    {
        Assert.Empty(GameCheck.Problems(Facts()));
    }

    public static TheoryData<string, string, string, long> RowAlterations => new()
    {
        { "lot flag", "ItemLotParam", "getItemFlagId", ModIds.RuneObtained },
        { "rune", "ItemLotParam", "lotItemId01", 104001 },
        { "category", "ItemLotParam", "lotItemCategory01", 4 },
        { "weight", "ItemLotParam", "lotItemBasePoint01", 100 },
        { "count", "ItemLotParam", "lotItemNum01", 2 },
        { "second slot", "ItemLotParam", "lotItemId02", 1501 },
        { "rune slot's own flag", "ItemLotParam", "getItemFlagId01", ModIds.RuneObtained },
        { "second slot's own flag", "ItemLotParam", "getItemFlagId02", ModIds.WisdomSlotFlag },
        { "last slot weight", "ItemLotParam", "lotItemBasePoint08", 10 },
        { "crow's lot", "NpcParam", "itemLotId_1", 11703500 },
        { "crow's second lot", "NpcParam", "itemLotId_2", 11703500 },
        { "rune's effect", "GemGenParam", "gemeffectGenParam_0", 1141001 },
        { "rune's effect type", "GemGenParam", "gemeffectGenParamType_0", 2 },
        { "SpEffect of the worn rune", "GemeffectParam", "speffectId", 141001 },
    };

    [Theory]
    [MemberData(nameof(RowAlterations))]
    public void A_changed_field_is_refused(string what, string table, string field, long value)
    {
        var facts = Facts();
        var key = facts.Rows.Keys.Single(k => k.Table == table);
        var rows = facts.Rows.ToDictionary();
        rows[key] = new Dictionary<string, long>(facts.Rows[key]) { [field] = value };

        var problems = GameCheck.Problems(facts with { Rows = rows });

        Assert.Contains(problems, p => p.Contains($"{table}[{key.Id}]", StringComparison.Ordinal) && p.Contains(field, StringComparison.Ordinal));
        Assert.False(string.IsNullOrEmpty(what));
    }

    [Theory]
    [InlineData("ItemLotParam")]
    [InlineData("NpcParam")]
    [InlineData("GemGenParam")]
    [InlineData("GemeffectParam")]
    [InlineData("EquipParamGoods")]
    public void A_missing_row_is_refused(string table)
    {
        var facts = Facts();
        var rows = facts.Rows.Where(r => r.Key.Table != table).ToDictionary();

        Assert.Contains(GameCheck.Problems(facts with { Rows = rows }), p => p.StartsWith(table, StringComparison.Ordinal) && p.EndsWith("ligne absente.", StringComparison.Ordinal));
    }

    [Fact]
    public void A_flag_of_the_mod_used_by_the_game_is_refused()
    {
        var facts = Facts() with { ModFlagUses = ["ItemLotParam.param[1].getItemFlagId = 6730."] };

        Assert.Contains(GameCheck.Problems(facts), p => p.Contains("6730-6739", StringComparison.Ordinal));
    }

    [Fact]
    public void An_event_of_the_game_citing_a_flag_of_the_mod_is_found()
    {
        EmevdEvent[] events =
        [
            new(100, 0, [EventCode.SetFlag(6735, true)]),
            new(101, 0, [EventCode.Start(4, 6730), EventCode.SetFlag(6740, true)]),
            new(6731, 0, []),
            new(102, 0, [EventCode.IfFlag(1, true, 6729), EventCode.Start(9, 6720)]),
        ];

        var uses = GameFacts.FlagUses("event/test.emevd.dcx", events).ToList();

        Assert.Equal(4, uses.Count);
        Assert.Contains(uses, u => u.Contains("événement 100, ligne 0", StringComparison.Ordinal));
        Assert.Contains(uses, u => u.Contains("événement 101, ligne 0", StringComparison.Ordinal) && u.Contains("lance", StringComparison.Ordinal));
        Assert.Contains(uses, u => u.Contains("l'événement 6731", StringComparison.Ordinal));
        Assert.DoesNotContain(uses, u => u.Contains("102", StringComparison.Ordinal));
    }

    [Fact]
    public void A_Research_Hall_that_no_longer_starts_the_crows_event_is_refused()
    {
        var events = ResearchHall();
        events[0].Instructions.RemoveAll(i => i.SameAs(GameCheck.CrowEventStart));

        Assert.Contains(GameCheck.ResearchHallProblems(events), p => p.Contains("ne lance plus", StringComparison.Ordinal));
    }

    [Fact]
    public void A_crow_event_started_with_other_arguments_is_refused()
    {
        var events = ResearchHall();
        var line = events[0].Instructions.FindIndex(i => i.SameAs(GameCheck.CrowEventStart));
        events[0].Instructions[line] = EventCode.Start(GameIds.CrowEventSlot, GameIds.CrowEvent, GameIds.Crow, 53508101);

        Assert.NotEmpty(GameCheck.ResearchHallProblems(events));
    }

    [Fact]
    public void A_missing_or_changed_crow_event_is_refused()
    {
        var missing = ResearchHall().Where(e => e.Id != GameIds.CrowEvent).ToList();
        Assert.Contains(GameCheck.ResearchHallProblems(missing), p => p.Contains("n'existe plus", StringComparison.Ordinal));

        var rest = ResearchHall();
        rest[1] = new EmevdEvent(GameIds.CrowEvent, 0, rest[1].Instructions, rest[1].Parameters);
        Assert.Contains(GameCheck.ResearchHallProblems(rest), p => p.Contains("ne repart plus", StringComparison.Ordinal));

        var changed = ResearchHall();
        changed[1].Instructions[1] = EventCode.SetCharacterEnabled(GameIds.Crow, true);
        Assert.Contains(GameCheck.ResearchHallProblems(changed), p => p.Contains("ligne 1", StringComparison.Ordinal));

        var shorter = ResearchHall();
        shorter[1].Instructions.RemoveAt(shorter[1].Instructions.Count - 1);
        Assert.Contains(GameCheck.ResearchHallProblems(shorter), p => p.Contains("absente", StringComparison.Ordinal));
    }

    [Fact]
    public void An_event_of_the_mods_ten_already_in_the_Research_Hall_is_refused()
    {
        var events = ResearchHall();
        events.Add(new EmevdEvent(13509995, 0, []));

        Assert.Contains(GameCheck.ResearchHallProblems(events), p => p.Contains("13509995", StringComparison.Ordinal));
    }

    [Fact]
    public void A_Research_Hall_without_event_0_is_refused()
    {
        Assert.NotEmpty(GameCheck.ResearchHallProblems([.. ResearchHall().Skip(1)]));
    }

    [Fact]
    public void Parameters_are_copied_into_the_started_instructions()
    {
        var started = new EmevdEvent(1, 0, [EventCode.SetFlag(0, true)], [new EmevdParameter(0, 0, 4, 4, 0)]);

        var instructions = GameCheck.Started(started, [0, 0, 0, 0, 0x04, 0x78, 0x30, 0x03]);

        Assert.True(Assert.Single(instructions!).SameAs(EventCode.SetFlag(GameIds.CrowLotFlag, true)));
    }

    [Theory]
    [InlineData(1, 0, 0, 4)]
    [InlineData(0, 0, 6, 4)]
    [InlineData(0, 6, 0, 4)]
    public void Parameters_reaching_outside_their_arguments_are_refused(long instruction, long target, long source, int count)
    {
        var started = new EmevdEvent(1, 0, [EventCode.SetFlag(0, true)], [new EmevdParameter(instruction, target, source, count, 0)]);

        Assert.Null(GameCheck.Started(started, new byte[8]));
    }

    [Fact]
    public void The_dumped_game_is_the_one_the_fix_was_made_for()
    {
        var facts = GameFacts.Read(TestGame.Require(), GameCheck.ExpectedRows);

        Assert.Empty(GameCheck.Problems(facts));
        Assert.Empty(facts.ModFlagUses);
        Assert.Equal(GameCheck.ExpectedRows.Count, facts.Rows.Count);
    }

    [Fact]
    public void The_dumped_crow_event_is_parameterised_as_the_check_reads_it()
    {
        var events = GameFacts.ReadEvents(TestGame.Require(), GameIds.ResearchHallEvents);
        var crow = events.Find(GameIds.CrowEvent)!;

        Assert.Equal(2, crow.Parameters.Count);
        Assert.Equal(GameCheck.GameCrowEvent().Count, crow.Instructions.Count);
        Assert.Empty(GameCheck.ResearchHallProblems(events.Events));
    }

    /// <summary>The facts of the game 1.09, as <see cref="GameFacts.Read"/> finds them there.</summary>
    private static GameFacts Facts() => new(
        GameCheck.ExpectedRows.ToDictionary(r => (r.Table, r.Id), r => (IReadOnlyDictionary<string, long>)new Dictionary<string, long>(r.Fields)),
        [],
        ResearchHall());

    /// <summary>Event 0 starting the crow's event, and the crow's event already started (no parameters left to copy).</summary>
    private static List<EmevdEvent> ResearchHall() =>
    [
        new(0, 0, [EventCode.Start(0, 13501810, 0), GameCheck.CrowEventStart]),
        new(GameIds.CrowEvent, CrowEvent.RestartOnRest, GameCheck.GameCrowEvent()),
    ];
}
