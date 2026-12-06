using Bloodborne.Formats;
using GuidanceRuneFix.Events;

namespace GuidanceRuneFix.Tests;

/// <summary>
/// Each encoder reproduces an instruction of the game, cited by file, event and line (arguments in hexadecimal, as the
/// game runs them: m35 event 13500450 once its start line, m35 event 0 line 209, copied the crow and its lot flag in;
/// common events are those of <c>event/common.emevd.dcx</c>).
/// </summary>
public sealed class EventCodeTests
{
    public static TheoryData<string, string, string> GameInstructions => new()
    {
        { "m35 0, l. 0: start 13501810", Hex(EventCode.Start(0, 13501810, 0)), "000000007205ce0000000000" },
        { "m35 0, l. 209: start the crow's event", Hex(EventCode.Start(3, 13500450, 3500781, 53508100)), "030000002200ce00ed6a350004783003" },
        { "m35 0, l. 1: the player is the host", Hex(EventCode.IfCharacterType(15, EventCode.Player, EventCode.HostType)), "0f0000001027000000000000" },
        { "common 7100, l. 9: end unless the host", Hex(EventCode.EndIfGroup(false, 15)), "00000f00" },
        { "m35 13500450, l. 0: jump while the event is not over", Hex(EventCode.GotoIfFlag(0, false, 0, FlagReference.ThisEventInSlot)), "0000020000000000" },
        { "m35 13500450, l. 1: disable the crow", Hex(EventCode.SetCharacterEnabled(3500781, false)), "ed6a350000000000" },
        { "m35 13500450, l. 4: the player is the host, group 1", Hex(EventCode.IfCharacterType(1, EventCode.Player, EventCode.HostType)), "010000001027000000000000" },
        { "m35 13500450, l. 5: skip in multiplayer state 1", Hex(EventCode.SkipIfMultiplayerState(1, 1)), "01010000" },
        { "m35 13500450, l. 6: the lot flag is on", Hex(EventCode.IfFlag(1, true, 53508100)), "0101000004783003" },
        { "m35 13500450, l. 7: main waits on group 1", Hex(EventCode.IfGroup(EventCode.Main, true, 1)), "00010100" },
        { "m35 13500450, l. 8: wait 0 s", Hex(EventCode.WaitSeconds(0)), "00000000" },
        { "m34 13401800, l. 19: wait 3 s", Hex(EventCode.WaitSeconds(3)), "00004040" },
        { "m34 13401800, l. 0: jump while 9471 is off", Hex(EventCode.GotoIfFlag(0, false, 9471)), "00000000ff240000" },
        { "m34 13401800, l. 8: label 0", Hex(EventCode.Label(0)), "" },
        { "m34 13401800, l. 9: Ludwig dead", Hex(EventCode.IfCharacterDead(1, true, 3400800)), "0100000060e4330001000000" },
        { "m22 12200131, l. 2: 2201310 alive", Hex(EventCode.IfCharacterDead(1, false, 2201310)), "01000000de96210000000000" },
        { "common 6815, l. 2: the player wears the League rune", Hex(EventCode.IfCharacterHasSpEffect(1, true, EventCode.Player, 6142)), "0100000010270000fe17000001000000" },
        { "common 6815, l. 6: ... no longer, in OR group -1", Hex(EventCode.IfCharacterHasSpEffect(-1, false, EventCode.Player, 6142)), "ff00000010270000fe17000000000000" },
        { "common 6815, l. 5: 6813 off, in OR group -1", Hex(EventCode.IfFlag(-1, false, 6813)), "ff0000009d1a0000" },
        { "common 6815, l. 7: main waits on OR group -1", Hex(EventCode.IfGroup(EventCode.Main, true, -1)), "0001ff00" },
        { "common 9220, l. 17: group 2 joins OR group -1", Hex(EventCode.IfGroup(-1, true, 2)), "ff010200" },
        { "m32 13200102, l. 0: jump while 1431 is on", Hex(EventCode.GotoIfFlag(0, true, 1431)), "0001000097050000" },
        { "m34 13401800, l. 34: skip 2 while 6674 is on", Hex(EventCode.SkipIfFlag(2, true, 6674)), "02010000121a0000" },
        { "m34 13401800, l. 38: set 3400", Hex(EventCode.SetFlag(3400, true)), "480d000001000000" },
        { "m34 13401800, l. 51: end", Hex(EventCode.End()), "00000000" },
        { "m21 12101021, l. 23: give goods 900, 8 bits", Hex(EventCode.GiveItem(EventCode.Goods, 900, 12104010, 8)), "03000000840300004ab1b80008000000" },
    };

    [Theory]
    [MemberData(nameof(GameInstructions))]
    public void An_instruction_is_encoded_as_the_game_writes_it(string source, string actual, string expected)
    {
        Assert.False(string.IsNullOrEmpty(source));
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Instructions_carry_the_emedf_bank_and_id()
    {
        Assert.Equal((2000, 0), BankId(EventCode.Start(0, 1, 0)));
        Assert.Equal((0, 0), BankId(EventCode.IfGroup(0, true, 1)));
        Assert.Equal((3, 0), BankId(EventCode.IfFlag(1, true, 1)));
        Assert.Equal((4, 0), BankId(EventCode.IfCharacterDead(1, true, 1)));
        Assert.Equal((4, 3), BankId(EventCode.IfCharacterType(1, 1, 0)));
        Assert.Equal((4, 5), BankId(EventCode.IfCharacterHasSpEffect(1, true, 1, 1)));
        Assert.Equal((1000, 2), BankId(EventCode.EndIfGroup(false, 1)));
        Assert.Equal((1000, 4), BankId(EventCode.End()));
        Assert.Equal((1001, 0), BankId(EventCode.WaitSeconds(0)));
        Assert.Equal((1003, 1), BankId(EventCode.SkipIfFlag(1, true, 1)));
        Assert.Equal((1003, 5), BankId(EventCode.SkipIfMultiplayerState(1, 1)));
        Assert.Equal((1003, 101), BankId(EventCode.GotoIfFlag(0, true, 1)));
        Assert.Equal((1014, 3), BankId(EventCode.Label(3)));
        Assert.Equal((2003, 2), BankId(EventCode.SetFlag(1, true)));
        Assert.Equal((2003, 43), BankId(EventCode.GiveItem(EventCode.Goods, 1, 1, 1)));
        Assert.Equal((2004, 5), BankId(EventCode.SetCharacterEnabled(1, false)));
    }

    [Fact]
    public void The_end_instructions_include_those_the_event_uses()
    {
        Assert.Contains(BankId(EventCode.End()), EventCode.Ends);
        Assert.Contains(BankId(EventCode.EndIfGroup(false, 15)), EventCode.Ends);
        Assert.DoesNotContain(BankId(EventCode.Start(0, 1, 0)), EventCode.Ends);
    }

    private static (int, int) BankId(EmevdInstruction instruction) => (instruction.Bank, instruction.Id);

    private static string Hex(EmevdInstruction instruction) => Convert.ToHexStringLower(instruction.Arguments.Span);
}
