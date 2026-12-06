using System.Buffers.Binary;
using Bloodborne.Formats;

namespace GuidanceRuneFix.Events;

/// <summary>What the id of a flag instruction (1003:101) designates, as the game numbers it.</summary>
internal enum FlagReference : byte
{
    /// <summary>The flag whose id is given.</summary>
    Absolute = 0,

    /// <summary>The flag of the running event itself, on once it ran to its end (m27 event 12700909).</summary>
    ThisEvent = 1,

    /// <summary>The flag of the running event in its slot (m35 event 13500450, started in slot 3).</summary>
    ThisEventInSlot = 2,
}

/// <summary>
/// The event instructions the mod writes or checks, numbered as in the game's <c>event/common.emedf.dcx</c>. Each layout
/// is copied from an instruction of the game, cited on its method (<c>EventCodeTests</c> holds the game's bytes):
/// arguments are aligned to their size and the whole is padded to 4 bytes.
/// </summary>
internal static class EventCode
{
    /// <summary>The player's entity.</summary>
    public const int Player = 10000;

    /// <summary>Character type of the world's owner, the host (4:3 of the game's host guards).</summary>
    public const sbyte HostType = 0;

    /// <summary>Item type of goods for the item instructions.</summary>
    public const int Goods = 3;

    /// <summary>The condition group an event waits on.</summary>
    public const sbyte Main = 0;

    /// <summary>Instructions that end an event: nothing may follow one in a line appended to event 0.</summary>
    public static readonly IReadOnlySet<(int Bank, int Id)> Ends = new HashSet<(int, int)>
    {
        (1000, 2), (1000, 4), (1000, 6), (1000, 8), (1003, 2), (1003, 4), (1003, 6), (1003, 8), (1003, 10), (1003, 13),
        (1003, 16), (1005, 2),
    };

    /// <summary>
    /// 2000:0 — starts <paramref name="eventId"/> in <paramref name="slot"/> with <paramref name="arguments"/>, which its
    /// parameters copy into its instructions. An event without parameters gets one 0 (m35 event 0, line 0; line 209
    /// starts 13500450 in slot 3 with the crow and its lot flag).
    /// </summary>
    public static EmevdInstruction Start(int slot, long eventId, params int[] arguments) =>
        new(2000, 0, Args.Of(w =>
        {
            w.Int(slot).Int(checked((int)eventId));
            foreach (var argument in arguments)
            {
                w.Int(argument);
            }
        }));

    /// <summary>
    /// 0:0 — registers in <paramref name="group"/>: <paramref name="target"/> is in <paramref name="state"/>. A negative
    /// group holds when any of its conditions does, a positive one when all do: the main group waits on a group (m35
    /// event 13500450, line 7) or on an OR group (common event 6815, line 7); an AND group joins an OR group (common event
    /// 9220, line 17).
    /// </summary>
    public static EmevdInstruction IfGroup(sbyte group, bool state, sbyte target) =>
        new(0, 0, Args.Of(w => w.Byte(group).Byte(state ? 1 : 0).Byte(target)));

    /// <summary>
    /// 3:0 — registers in <paramref name="group"/>: <paramref name="flag"/> is in <paramref name="state"/> (m35 event
    /// 13500450, line 6; in an OR group, common event 6815, line 5).
    /// </summary>
    public static EmevdInstruction IfFlag(sbyte group, bool state, int flag) =>
        new(3, 0, Args.Of(w => w.Byte(group).Byte(state ? 1 : 0).Byte((int)FlagReference.Absolute).Int(flag)));

    /// <summary>
    /// 4:0 — registers in <paramref name="group"/>: the character <paramref name="entity"/> is dead, or alive when
    /// <paramref name="dead"/> is false (m34 event 13401800, line 9: Ludwig dead; m22 event 12200131, line 2: alive).
    /// </summary>
    public static EmevdInstruction IfCharacterDead(sbyte group, bool dead, int entity) =>
        new(4, 0, Args.Of(w => w.Byte(group).Int(entity).Byte(dead ? 1 : 0)));

    /// <summary>
    /// 4:3 — registers in <paramref name="group"/>: <paramref name="entity"/> is of character type
    /// <paramref name="type"/> (m35 event 0, line 1: the player is the host, in group 15).
    /// </summary>
    public static EmevdInstruction IfCharacterType(sbyte group, int entity, sbyte type) =>
        new(4, 3, Args.Of(w => w.Byte(group).Int(entity).Byte(type)));

    /// <summary>
    /// 4:5 — registers in <paramref name="group"/>: <paramref name="entity"/> bears the SpEffect
    /// <paramref name="spEffect"/>, or does not when <paramref name="state"/> is false (common event 6815, lines 2 and 6:
    /// the player wears the League rune, SpEffect 6142, then no longer).
    /// </summary>
    public static EmevdInstruction IfCharacterHasSpEffect(sbyte group, bool state, int entity, int spEffect) =>
        new(4, 5, Args.Of(w => w.Byte(group).Int(entity).Int(spEffect).Byte(state ? 1 : 0)));

    /// <summary>
    /// 1000:2 — ends the event when <paramref name="group"/> is in <paramref name="state"/>. With 4:3 in group 15, the
    /// game's host guard, 201 times in its events (common event 7100, lines 8 and 9).
    /// </summary>
    public static EmevdInstruction EndIfGroup(bool state, sbyte group) =>
        new(1000, 2, Args.Of(w => w.Byte(0).Byte(state ? 1 : 0).Byte(group)));

    /// <summary>1000:4 — ends the event (m34 event 13401800, line 51).</summary>
    public static EmevdInstruction End() => new(1000, 4, Args.Of(w => w.Byte(0)));

    /// <summary>1001:0 — waits <paramref name="seconds"/> seconds (m35 event 13500450, line 8).</summary>
    public static EmevdInstruction WaitSeconds(float seconds) =>
        new(1001, 0, Args.Of(w => w.Int(BitConverter.SingleToInt32Bits(seconds))));

    /// <summary>1003:1 — skips <paramref name="lines"/> lines when <paramref name="flag"/> is in <paramref name="state"/> (m34 event 13401800, line 34).</summary>
    public static EmevdInstruction SkipIfFlag(byte lines, bool state, int flag) =>
        new(1003, 1, Args.Of(w => w.Byte(lines).Byte(state ? 1 : 0).Byte((int)FlagReference.Absolute).Int(flag)));

    /// <summary>1003:5 — skips <paramref name="lines"/> lines in the multiplayer state <paramref name="state"/> (m35 event 13500450, line 5).</summary>
    public static EmevdInstruction SkipIfMultiplayerState(byte lines, byte state) =>
        new(1003, 5, Args.Of(w => w.Byte(lines).Byte(state)));

    /// <summary>
    /// 1003:101 — jumps to label <paramref name="label"/> when a flag is in <paramref name="state"/>: <paramref name="flag"/>
    /// itself (m34 event 13401800, line 0, off; m32 event 13200102, line 0, on), or the running event's own (m35 event
    /// 13500450, line 0).
    /// </summary>
    public static EmevdInstruction GotoIfFlag(byte label, bool state, int flag, FlagReference reference = FlagReference.Absolute) =>
        new(1003, 101, Args.Of(w => w.Byte(label).Byte(state ? 1 : 0).Byte((int)reference).Int(flag)));

    /// <summary>1014:<paramref name="label"/> — a label, the target of a jump (m34 event 13401800, line 8).</summary>
    public static EmevdInstruction Label(int label) => new(1014, label);

    /// <summary>2003:2 — sets one flag (m34 event 13401800, line 38).</summary>
    public static EmevdInstruction SetFlag(int flag, bool state) => new(2003, 2, Args.Of(w => w.Int(flag).Byte(state ? 1 : 0)));

    /// <summary>
    /// 2003:43 — gives <paramref name="item"/> straight to the player, as many as the event value held by
    /// <paramref name="bits"/> flags from <paramref name="firstFlag"/> (m21 event 12101021, line 23: goods 900, 8 bits).
    /// </summary>
    public static EmevdInstruction GiveItem(int itemType, int item, int firstFlag, int bits) =>
        new(2003, 43, Args.Of(w => w.Int(itemType).Int(item).Int(firstFlag).Int(bits)));

    /// <summary>2004:5 — enables or disables the character <paramref name="entity"/> (m35 event 13500450, line 1).</summary>
    public static EmevdInstruction SetCharacterEnabled(int entity, bool enabled) =>
        new(2004, 5, Args.Of(w => w.Int(entity).Byte(enabled ? 1 : 0)));

    /// <summary>Little-endian argument bytes, each aligned to its own size, the whole padded to 4 bytes.</summary>
    private sealed class Args
    {
        private readonly List<byte> _bytes = [];

        public static byte[] Of(Action<Args> write)
        {
            var args = new Args();
            write(args);
            args.Align(4);
            return [.. args._bytes];
        }

        public Args Byte(int value)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, sbyte.MinValue);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, byte.MaxValue);
            _bytes.Add(unchecked((byte)value));
            return this;
        }

        public Args Int(int value)
        {
            Align(4);
            Span<byte> buffer = stackalloc byte[4];
            BinaryPrimitives.WriteInt32LittleEndian(buffer, value);
            _bytes.AddRange(buffer);
            return this;
        }

        private void Align(int size)
        {
            while (_bytes.Count % size != 0)
            {
                _bytes.Add(0);
            }
        }
    }
}
