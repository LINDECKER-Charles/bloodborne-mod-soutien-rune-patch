using Bloodborne.Formats;
using GuidanceRuneFix.Events;

namespace GuidanceRuneFix.Tests;

/// <summary>
/// What the crow's event may and may not do, read from its instructions and run over each state and each way the engine
/// may flag a pickup (no game needed).
/// </summary>
public sealed class CrowEventTests
{
    private const int P = ModIds.RuneObtained;
    private const int Q = ModIds.WisdomSlotFlag;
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
        Assert.True(ModIds.Flags.Contains(Q));
        Assert.NotEqual(P, Q);
        Assert.Empty(ModIds.Reservations.Texts);
    }

    [Fact]
    public void It_writes_only_P_Q_and_the_crows_lot_flag_and_gives_nothing()
    {
        var writes = Built.Instructions.Where(i => i.Bank >= 2000).ToList();

        Assert.All(writes, w => Assert.True(w.Is(2003, 2), w.ToString()));
        var flags = writes.Select(w => BitConverter.ToInt32(w.Arguments.Span)).ToList();
        Assert.Equal([P, Q, LotFlag], flags.Distinct().Order());
        Assert.All(
            writes.Where(w => BitConverter.ToInt32(w.Arguments.Span) != Q),
            w => Assert.True(w.SameAs(EventCode.SetFlag(P, true)) || w.SameAs(EventCode.SetFlag(LotFlag, true)), w.ToString()));
    }

    [Fact]
    public void A_client_ends_before_reading_or_writing_anything()
    {
        Assert.True(Built.Instructions[0].SameAs(EventCode.IfCharacterType(CrowEvent.Host, EventCode.Player, EventCode.HostType)));
        Assert.True(Built.Instructions[1].SameAs(EventCode.EndIfGroup(false, CrowEvent.Host)));
    }

    [Fact]
    public void The_branch_is_chosen_on_P_before_any_wait_and_later_jumps_only_reach_the_pickup()
    {
        var instructions = Built.Instructions;
        var branch = instructions.FindIndex(i => i.SameAs(EventCode.GotoIfFlag(CrowEvent.Wisdom, true, P)));
        var firstWait = instructions.FindIndex(i => i.Is(0, 0));

        Assert.InRange(branch, 0, firstWait - 1);
        Assert.Equal(branch, instructions.FindIndex(i => i.Is(1003, 101)));
        Assert.All(instructions.Skip(branch + 1).Where(i => i.Is(1003, 101)), jump => Assert.Equal(CrowEvent.Taken, jump.Arguments.Span[0]));
    }

    [Fact]
    public void The_Wisdoms_slot_is_closed_before_the_first_copys_wait_and_opened_only_under_the_Wisdom_label()
    {
        var instructions = Built.Instructions;
        var close = Assert.Single(instructions.Select((instruction, index) => (instruction, index)), x => x.instruction.SameAs(EventCode.SetFlag(Q, true))).index;
        var open = Assert.Single(instructions.Select((instruction, index) => (instruction, index)), x => x.instruction.SameAs(EventCode.SetFlag(Q, false))).index;
        var label = instructions.FindIndex(i => i.Is(1014, CrowEvent.Wisdom));

        Assert.True(close > instructions.FindIndex(i => i.Is(1003, 101)));
        Assert.True(close < instructions.FindIndex(i => i.Is(0, 0)));
        Assert.Equal(label + 1, open);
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
        Assert.True(wait < instructions.FindIndex(i => i.Is(1014, CrowEvent.Wisdom)));
    }

    [Fact]
    public void Every_path_ends_and_a_pickup_takes_the_rune_and_the_lot()
    {
        var instructions = Built.Instructions;
        var wisdom = instructions.FindIndex(i => i.Is(1014, CrowEvent.Wisdom));
        var taken = instructions.FindIndex(i => i.Is(1014, CrowEvent.Taken));

        Assert.True(instructions[wisdom - 1].SameAs(EventCode.SetFlag(P, true)));
        Assert.Equal(
            new[] { EventCode.SetFlag(P, true), EventCode.SetFlag(LotFlag, true), EventCode.End() },
            instructions.Skip(taken + 1),
            (expected, actual) => expected.SameAs(actual));
        Assert.Equal(2, instructions.Count(i => i.SameAs(EventCode.End())));
    }

    public static TheoryData<bool, bool, bool, Worn> EveryStart()
    {
        var data = new TheoryData<bool, bool, bool, Worn>();
        foreach (var p in new[] { false, true })
        {
            foreach (var q in new[] { false, true })
            {
                foreach (var lotFlag in new[] { false, true })
                {
                    foreach (var worn in Enum.GetValues<Worn>())
                    {
                        data.Add(p, q, lotFlag, worn);
                    }
                }
            }
        }

        return data;
    }

    public static TheoryData<PickupSets> EveryEngine() => [.. Enum.GetValues<PickupSets>()];

    [Theory]
    [MemberData(nameof(EveryStart))]
    public void A_client_does_nothing(bool p, bool q, bool lotFlag, Worn worn)
    {
        var run = EventRun.Of(Built, host: false, worn, PickupSets.Both, Flags(p, q, lotFlag));

        Assert.Empty(run.Writes);
        Assert.Empty(run.Steps);
        Assert.False(run.WaitsForever);
    }

    [Theory]
    [MemberData(nameof(EveryEngine))]
    public void First_copy_the_engine_drops_the_rune_alone_and_its_pickup_takes_the_lot(PickupSets engine)
    {
        foreach (var q in new[] { false, true })
        {
            var run = EventRun.Of(Built, host: true, Worn.Never, engine, Flags(false, q, false));

            Assert.Equal(["kill", "pickup rune"], run.Steps);
            Assert.Equal([P, Q, LotFlag], run.Flags.Order());
        }
    }

    [Theory]
    [MemberData(nameof(EveryEngine))]
    public void Rune_worn_before_the_kill_a_Great_Ones_Wisdom_drops_in_place_of_the_rune(PickupSets engine)
    {
        var run = EventRun.Of(Built, host: true, Worn.BeforeTheKill, engine);

        Assert.Equal(["kill", "pickup wisdom"], run.Steps);
        Assert.Contains(P, run.Flags);
        Assert.Contains(LotFlag, run.Flags);
    }

    [Theory]
    [MemberData(nameof(EveryEngine))]
    public void Rune_worn_only_after_the_kill_the_dropped_rune_is_picked_up_and_no_Wisdom_drops(PickupSets engine)
    {
        var run = EventRun.Of(Built, host: true, Worn.AfterTheKill, engine);

        Assert.Equal(["kill", "wear", "pickup rune"], run.Steps);
        Assert.Equal([P, Q, LotFlag], run.Flags.Order());
    }

    [Fact]
    public void Rune_taken_this_cycle_before_the_mod_the_bridge_sets_P()
    {
        foreach (var worn in Enum.GetValues<Worn>())
        {
            var run = EventRun.Of(Built, host: true, worn, PickupSets.Both, LotFlag);

            Assert.Empty(run.Steps);
            Assert.Equal([(P, true)], run.Writes);
        }
    }

    [Theory]
    [MemberData(nameof(EveryEngine))]
    public void Later_cycle_a_Great_Ones_Wisdom_drops_in_place_of_the_rune_worn_or_not(PickupSets engine)
    {
        foreach (var worn in Enum.GetValues<Worn>())
        {
            foreach (var q in new[] { false, true })
            {
                var run = EventRun.Of(Built, host: true, worn, engine, Flags(true, q, false));

                Assert.Equal("kill", run.Steps[0]);
                Assert.Equal("pickup wisdom", run.Steps[^1]);
                Assert.DoesNotContain("pickup rune", run.Steps);
                Assert.Contains(LotFlag, run.Flags);
            }
        }
    }

    [Fact]
    public void Already_handled_this_cycle_nothing_more()
    {
        var run = EventRun.Of(Built, host: true, Worn.BeforeTheKill, PickupSets.Both, P, LotFlag);

        Assert.Empty(run.Steps);
        Assert.All(run.Writes, w => Assert.Equal((P, true), w));
    }

    [Theory]
    [MemberData(nameof(EveryStart))]
    public void Running_again_after_any_start_drops_nothing_twice(bool p, bool q, bool lotFlag, Worn worn)
    {
        foreach (var engine in Enum.GetValues<PickupSets>())
        {
            var first = EventRun.Of(Built, host: true, worn, engine, Flags(p, q, lotFlag));
            var again = EventRun.Of(Built, host: true, worn, engine, [.. first.Flags]);

            Assert.False(first.WaitsForever);
            Assert.InRange(first.Steps.Count(s => s.StartsWith("pickup", StringComparison.Ordinal)), 0, 1);
            Assert.Contains(P, first.Flags);
            Assert.Empty(again.Steps);
            Assert.Equal(first.Flags.Order(), again.Flags.Order());
        }
    }

    private static int[] Flags(bool p, bool q, bool lotFlag) =>
        [.. new[] { (On: p, Flag: P), (On: q, Flag: Q), (On: lotFlag, Flag: LotFlag) }.Where(x => x.On).Select(x => x.Flag)];
}
