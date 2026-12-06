using Bloodborne.Formats;
using GuidanceRuneFix.Events;

namespace GuidanceRuneFix.Tests;

/// <summary>What the crow's event may and may not do, read from its instructions and run over each state (no game needed).</summary>
public sealed class CrowEventTests
{
    private const int P = ModIds.RuneObtained;
    private const int LotFlag = GameIds.CrowLotFlag;

    private static readonly EmevdEvent Built = CrowEvent.Build();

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
        var branch = instructions.FindIndex(i => i.SameAs(EventCode.GotoIfFlag(CrowEvent.FirstCopy, false, P)));
        var firstWait = instructions.FindIndex(i => i.Is(0, 0));

        Assert.InRange(branch, 0, firstWait - 1);
        Assert.Single(instructions, i => i.Is(1003, 101));
    }

    [Fact]
    public void Each_branch_ends_on_its_own()
    {
        var labels = Built.Instructions.Select((instruction, index) => (instruction, index)).Where(x => x.instruction.Is(1014, CrowEvent.FirstCopy)).ToList();
        var label = Assert.Single(labels).index;

        Assert.True(Built.Instructions[label - 1].SameAs(EventCode.End()));
        Assert.True(Built.Instructions[^1].SameAs(EventCode.End()));
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void A_client_does_nothing(bool p, bool lotFlag)
    {
        var run = EventRun.Of(Built, host: false, Flags(p, lotFlag));

        Assert.Empty(run.Writes);
        Assert.Empty(run.Given);
        Assert.Empty(run.Waits);
        Assert.False(run.WaitsForever);
    }

    [Fact]
    public void First_copy_the_engine_drops_the_rune_and_its_pickup_takes_the_lot()
    {
        var run = EventRun.Of(Built, host: true);

        Assert.Equal(["pickup"], run.Waits);
        Assert.Equal([(LotFlag, true)], run.Writes);
        Assert.Empty(run.Given);
        Assert.Equal([P, LotFlag], run.Flags.Order());
    }

    [Fact]
    public void Rune_taken_this_cycle_before_the_mod_the_bridge_sets_P()
    {
        var run = EventRun.Of(Built, host: true, LotFlag);

        Assert.Empty(run.Waits);
        Assert.Equal([(P, true)], run.Writes);
        Assert.Empty(run.Given);
    }

    [Fact]
    public void Later_cycle_one_Great_Ones_Wisdom_when_the_crow_dies_then_the_lot_is_taken()
    {
        var run = EventRun.Of(Built, host: true, P);

        Assert.Equal(["dead"], run.Waits);
        Assert.Equal([(EventCode.Goods, GameIds.Replacement, 1L)], run.Given);
        Assert.Equal([(LotFlag, true)], run.Writes);
    }

    [Fact]
    public void Already_handled_this_cycle_nothing_more()
    {
        var run = EventRun.Of(Built, host: true, P, LotFlag);

        Assert.Empty(run.Waits);
        Assert.Empty(run.Given);
        Assert.All(run.Writes, w => Assert.Equal((P, true), w));
    }

    [Fact]
    public void Running_again_after_any_branch_gives_nothing_twice()
    {
        foreach (var start in new[] { Array.Empty<int>(), [LotFlag], [P] })
        {
            var first = EventRun.Of(Built, host: true, start);
            var again = EventRun.Of(Built, host: true, [.. first.Flags]);

            Assert.Empty(again.Given);
            Assert.Empty(again.Waits);
            Assert.Equal(first.Flags.Order(), again.Flags.Order());
        }
    }

    private static int[] Flags(bool p, bool lotFlag) => [.. new[] { (On: p, Flag: P), (On: lotFlag, Flag: LotFlag) }.Where(x => x.On).Select(x => x.Flag)];
}
