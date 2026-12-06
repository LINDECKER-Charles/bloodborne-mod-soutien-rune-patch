using Bloodborne.Formats;
using GuidanceRuneFix.Events;

namespace GuidanceRuneFix.Tests;

/// <summary>What the crow's event may and may not do, read from its instructions and run over each state (no game needed).</summary>
public sealed class CrowEventTests
{
    private const int P = ModIds.RuneObtained;
    private const int LotFlag = GameIds.CrowLotFlag;

    private static readonly EmevdEvent Built = CrowEvent.Build();

    private static readonly (int Type, int Item, long Count) OneWisdom = (EventCode.Goods, GameIds.Replacement, 1L);

    [Fact]
    public void It_is_the_first_event_of_the_mods_ten_and_restarts_on_rest_like_the_games()
    {
        Assert.Equal(ModIds.CrowEvent, Built.Id);
        Assert.Equal(ModIds.ResearchHallEvents.First, Built.Id);
        Assert.Equal(CrowEvent.RestartOnRest, Built.RestBehavior);
        Assert.Empty(Built.Parameters);
        Assert.True(ModIds.Flags.Contains(P));
        Assert.Empty(ModIds.Reservations.Texts);
    }

    [Fact]
    public void It_writes_only_P_and_the_crows_lot_flag_and_gives_only_one_Great_Ones_Wisdom_counted_on_P()
    {
        var writes = Built.Instructions.Where(i => i.Bank >= 2000).ToList();

        Assert.All(writes, w => Assert.True(w.Is(2003, 2) || w.Is(2003, 43), w.ToString()));
        var flagWrites = writes.Where(w => w.Is(2003, 2)).ToList();
        Assert.All(flagWrites, w => Assert.True(w.SameAs(EventCode.SetFlag(P, true)) || w.SameAs(EventCode.SetFlag(LotFlag, true)), w.ToString()));
        Assert.Equal([P, LotFlag], flagWrites.Select(w => BitConverter.ToInt32(w.Arguments.Span)).Distinct().Order());
        var give = Assert.Single(writes, w => w.Is(2003, 43));
        Assert.True(give.SameAs(EventCode.GiveItem(EventCode.Goods, GameIds.Replacement, P, 1)));
        Assert.Equal(1501, GameIds.Replacement);
    }

    [Fact]
    public void A_client_ends_before_reading_or_writing_anything()
    {
        Assert.True(Built.Instructions[0].SameAs(EventCode.IfCharacterType(CrowEvent.Host, EventCode.Player, EventCode.HostType)));
        Assert.True(Built.Instructions[1].SameAs(EventCode.EndIfGroup(false, CrowEvent.Host)));
    }

    [Fact]
    public void The_branch_is_chosen_on_P_before_any_wait()
    {
        var instructions = Built.Instructions;
        var branch = instructions.FindIndex(i => i.SameAs(EventCode.GotoIfFlag(CrowEvent.Wisdom, true, P)));
        var firstWait = instructions.FindIndex(i => i.Is(0, 0));

        Assert.InRange(branch, 0, firstWait - 1);
        Assert.Single(instructions, i => i.Is(1003, 101));
    }

    [Fact]
    public void The_worn_rune_is_read_only_with_the_crow_alive_within_the_first_copys_wait()
    {
        var instructions = Built.Instructions;
        var worn = Assert.Single(instructions, i => i.Is(4, 5));
        var at = instructions.IndexOf(worn);

        Assert.True(worn.SameAs(EventCode.IfCharacterHasSpEffect(CrowEvent.RuneWorn, true, EventCode.Player, GameIds.GuidanceSpEffect)));
        Assert.Equal(141000, GameIds.GuidanceSpEffect);
        Assert.Contains(instructions, i => i.SameAs(EventCode.IfCharacterDead(CrowEvent.RuneWorn, false, GameIds.Crow)));
        Assert.Contains(instructions, i => i.SameAs(EventCode.IfFlag(CrowEvent.Either, true, P)));
        Assert.Contains(instructions, i => i.SameAs(EventCode.IfGroup(CrowEvent.Either, true, CrowEvent.RuneWorn)));
        Assert.True(at > instructions.FindIndex(i => i.Is(1003, 101)));
        var wait = instructions.FindIndex(at, i => i.Is(0, 0) && i.Arguments.Span[0] == EventCode.Main);
        Assert.True(instructions[wait].SameAs(EventCode.IfGroup(EventCode.Main, true, CrowEvent.Either)));
    }

    [Fact]
    public void Every_path_ends_and_only_the_worn_rune_falls_through_to_the_Wisdom()
    {
        var label = Assert.Single(Built.Instructions.Select((instruction, index) => (instruction, index)), x => x.instruction.Is(1014, CrowEvent.Wisdom)).index;

        Assert.True(Built.Instructions[label - 1].SameAs(EventCode.SetFlag(P, true)));
        Assert.True(Built.Instructions[label - 2].SameAs(EventCode.End()));
        Assert.True(Built.Instructions[^1].SameAs(EventCode.End()));
        Assert.Equal(3, Built.Instructions.Count(i => i.SameAs(EventCode.End())));
    }

    public static TheoryData<bool, bool, Worn> EveryStart()
    {
        var data = new TheoryData<bool, bool, Worn>();
        foreach (var p in new[] { false, true })
        {
            foreach (var lotFlag in new[] { false, true })
            {
                foreach (var worn in Enum.GetValues<Worn>())
                {
                    data.Add(p, lotFlag, worn);
                }
            }
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(EveryStart))]
    public void A_client_does_nothing(bool p, bool lotFlag, Worn worn)
    {
        var run = EventRun.Of(Built, host: false, worn, Flags(p, lotFlag));

        Assert.Empty(run.Writes);
        Assert.Empty(run.Given);
        Assert.Empty(run.Steps);
        Assert.False(run.WaitsForever);
    }

    [Fact]
    public void First_copy_the_engine_drops_the_rune_and_its_pickup_takes_the_lot()
    {
        var run = EventRun.Of(Built, host: true);

        Assert.Equal(["kill", "pickup"], run.Steps);
        Assert.Equal([(LotFlag, true)], run.Writes);
        Assert.Empty(run.Given);
        Assert.Equal([P, LotFlag], run.Flags.Order());
    }

    [Fact]
    public void Rune_worn_before_the_kill_P_is_set_while_the_crow_lives_and_one_Great_Ones_Wisdom_replaces_the_rune()
    {
        var run = EventRun.Of(Built, host: true, Worn.BeforeTheKill);

        Assert.Equal(["kill"], run.Steps);
        Assert.Equal([(P, true), (LotFlag, true)], run.Writes);
        Assert.Equal([OneWisdom], run.Given);
        Assert.Equal([P, LotFlag], run.Flags.Order());
    }

    [Fact]
    public void Rune_worn_only_after_the_kill_the_dropped_rune_is_picked_up_and_no_Wisdom_is_given()
    {
        var run = EventRun.Of(Built, host: true, Worn.AfterTheKill);

        Assert.Equal(["kill", "wear", "pickup"], run.Steps);
        Assert.Equal([(LotFlag, true)], run.Writes);
        Assert.Empty(run.Given);
    }

    [Fact]
    public void Rune_taken_this_cycle_before_the_mod_the_bridge_sets_P()
    {
        foreach (var worn in Enum.GetValues<Worn>())
        {
            var run = EventRun.Of(Built, host: true, worn, LotFlag);

            Assert.Empty(run.Steps);
            Assert.Equal([(P, true)], run.Writes);
            Assert.Empty(run.Given);
        }
    }

    [Fact]
    public void Later_cycle_one_Great_Ones_Wisdom_when_the_crow_dies_then_the_lot_is_taken_worn_or_not()
    {
        foreach (var worn in Enum.GetValues<Worn>())
        {
            var run = EventRun.Of(Built, host: true, worn, P);

            Assert.Equal("kill", run.Steps[0]);
            Assert.DoesNotContain("pickup", run.Steps);
            Assert.Equal([OneWisdom], run.Given);
            Assert.Equal([(LotFlag, true)], run.Writes);
        }
    }

    [Fact]
    public void Already_handled_this_cycle_nothing_more()
    {
        var run = EventRun.Of(Built, host: true, Worn.BeforeTheKill, P, LotFlag);

        Assert.Empty(run.Steps);
        Assert.Empty(run.Given);
        Assert.All(run.Writes, w => Assert.Equal((P, true), w));
    }

    [Theory]
    [MemberData(nameof(EveryStart))]
    public void Running_again_after_any_start_gives_nothing_twice(bool p, bool lotFlag, Worn worn)
    {
        var first = EventRun.Of(Built, host: true, worn, Flags(p, lotFlag));
        var again = EventRun.Of(Built, host: true, worn, [.. first.Flags]);

        Assert.False(first.WaitsForever);
        Assert.InRange(first.Given.Count + first.Steps.Count(s => s == "pickup"), 0, 1);
        Assert.Empty(again.Given);
        Assert.Empty(again.Steps);
        Assert.Equal(first.Flags.Order(), again.Flags.Order());
    }

    private static int[] Flags(bool p, bool lotFlag) => [.. new[] { (On: p, Flag: P), (On: lotFlag, Flag: LotFlag) }.Where(x => x.On).Select(x => x.Flag)];
}
