using System.Buffers.Binary;
using Bloodborne.Formats;
using GuidanceRuneFix.Events;

namespace GuidanceRuneFix.Tests;

/// <summary>When the player wears Guidance (1), obtained on an earlier cycle.</summary>
public enum Worn
{
    Never,
    BeforeTheKill,
    AfterTheKill,
}

/// <summary>
/// Runs an event the way the game would, for the instructions the mod writes, over a world where the player kills the
/// crow and picks up what it drops. The world moves on only while the event waits on something not yet true, one step
/// at a time: the kill (the engine drops the rune while its lot flag, P, is off), the rune put on if
/// <see cref="Worn.AfterTheKill"/>, the pickup (the engine sets P). Any other instruction fails the run: a new one needs
/// its meaning here.
/// </summary>
internal sealed class EventRun
{
    private readonly bool _host;
    private readonly HashSet<int> _flags;
    private readonly Queue<Action> _world;
    private readonly Dictionary<sbyte, List<Func<bool>>> _groups = [];
    private bool _crowDead;
    private bool _runeOnTheGround;
    private bool _worn;

    private EventRun(bool host, Worn worn, IEnumerable<int> flags)
    {
        _host = host;
        _flags = [.. flags];
        _worn = worn == Worn.BeforeTheKill;
        _world = new Queue<Action>();
        _world.Enqueue(Kill);
        if (worn == Worn.AfterTheKill)
        {
            _world.Enqueue(PutOn);
        }

        _world.Enqueue(PickUp);
    }

    /// <summary>Each flag the event sets, in order, with its state.</summary>
    public List<(int Flag, bool State)> Writes { get; } = [];

    /// <summary>Each item the event gives, with its count.</summary>
    public List<(int Type, int Item, long Count)> Given { get; } = [];

    /// <summary>What the world did while the event waited, in order: <c>kill</c>, <c>wear</c>, <c>pickup</c> (the rune).</summary>
    public List<string> Steps { get; } = [];

    /// <summary>The event stopped on a wait nothing in the world ever satisfies.</summary>
    public bool WaitsForever { get; private set; }

    /// <summary>The flags on once the event stopped.</summary>
    public IReadOnlySet<int> Flags => _flags;

    public static EventRun Of(EmevdEvent @event, bool host, params int[] flags) => Of(@event, host, Worn.Never, flags);

    public static EventRun Of(EmevdEvent @event, bool host, Worn worn, params int[] flags)
    {
        var run = new EventRun(host, worn, flags);
        run.Run(@event.Instructions);
        return run;
    }

    private void Run(List<EmevdInstruction> instructions)
    {
        for (var line = 0; line < instructions.Count; line++)
        {
            var instruction = instructions[line];
            var a = instruction.Arguments.ToArray();
            switch ((instruction.Bank, instruction.Id))
            {
                case (4, 3):
                    var isHost = Int(a, 4) == EventCode.Player && (sbyte)a[8] == EventCode.HostType && _host;
                    Register((sbyte)a[0], () => isHost);
                    break;
                case (4, 0):
                    Assert.Equal(GameIds.Crow, Int(a, 4));
                    var dead = a[8] == 1;
                    Register((sbyte)a[0], () => _crowDead == dead);
                    break;
                case (4, 5):
                    Assert.Equal(EventCode.Player, Int(a, 4));
                    var spEffect = Int(a, 8);
                    var borne = a[12] == 1;
                    Register((sbyte)a[0], () => (_worn && spEffect == GameIds.GuidanceSpEffect) == borne);
                    break;
                case (3, 0):
                    Assert.Equal((byte)FlagReference.Absolute, a[2]);
                    var flag = Int(a, 4);
                    var state = a[1] == 1;
                    Register((sbyte)a[0], () => Flag(flag) == state);
                    break;
                case (0, 0) when (sbyte)a[0] != EventCode.Main:
                    var target = (sbyte)a[2];
                    var holds = a[1] == 1;
                    Register((sbyte)a[0], () => Holds(target) == holds);
                    break;
                case (0, 0):
                    if (!WaitUntil(() => Holds((sbyte)a[2]) == (a[1] == 1)))
                    {
                        WaitsForever = true;
                        return;
                    }

                    _groups.Clear();
                    break;
                case (1000, 2):
                    if (Holds((sbyte)a[2]) == (a[1] == 1))
                    {
                        return;
                    }

                    break;
                case (1000, 4):
                    Assert.Equal(0, a[0]);
                    return;
                case (1003, 1):
                    Assert.Equal((byte)FlagReference.Absolute, a[2]);
                    if (Flag(Int(a, 4)) == (a[1] == 1))
                    {
                        line += a[0];
                    }

                    break;
                case (1003, 101):
                    Assert.Equal((byte)FlagReference.Absolute, a[2]);
                    if (Flag(Int(a, 4)) == (a[1] == 1))
                    {
                        line = instructions.FindIndex(i => i.Is(1014, a[0]));
                        Assert.True(line >= 0, $"Label {a[0]} absent.");
                    }

                    break;
                case (1014, _):
                    break;
                case (2003, 2):
                    var set = Int(a, 0);
                    Writes.Add((set, a[4] == 1));
                    if (a[4] == 1)
                    {
                        _flags.Add(set);
                    }
                    else
                    {
                        _flags.Remove(set);
                    }

                    break;
                case (2003, 43):
                    var bits = Int(a, 12);
                    var count = Enumerable.Range(0, bits).Sum(bit => Flag(Int(a, 8) + bit) ? 1L << (bits - 1 - bit) : 0L);
                    Given.Add((Int(a, 0), Int(a, 4), count));
                    break;
                default:
                    Assert.Fail($"Instruction {instruction} unknown to the run.");
                    break;
            }
        }
    }

    /// <summary>Lets the world move on, one step at a time, until <paramref name="condition"/> holds.</summary>
    private bool WaitUntil(Func<bool> condition)
    {
        while (!condition())
        {
            if (!_world.TryDequeue(out var step))
            {
                return false;
            }

            step();
        }

        return true;
    }

    /// <summary>The player kills the crow. The engine drops its lot only while the lot's flag, P, is off.</summary>
    private void Kill()
    {
        _crowDead = true;
        _runeOnTheGround = !Flag(ModIds.RuneObtained);
        Steps.Add("kill");
    }

    private void PutOn()
    {
        _worn = true;
        Steps.Add("wear");
    }

    /// <summary>The player picks up the dropped rune, if any: the engine sets its lot flag, P.</summary>
    private void PickUp()
    {
        if (!_runeOnTheGround)
        {
            return;
        }

        _runeOnTheGround = false;
        _flags.Add(ModIds.RuneObtained);
        Steps.Add("pickup");
    }

    private bool Flag(int flag) => _flags.Contains(flag);

    private void Register(sbyte group, Func<bool> condition)
    {
        if (!_groups.TryGetValue(group, out var conditions))
        {
            _groups[group] = conditions = [];
        }

        conditions.Add(condition);
    }

    /// <summary>An OR group (negative) holds when any of its conditions does, an AND group when all do.</summary>
    private bool Holds(sbyte group) =>
        _groups.TryGetValue(group, out var conditions) && (group < 0 ? conditions.Any(c => c()) : conditions.All(c => c()));

    private static int Int(ReadOnlySpan<byte> arguments, int at) => BinaryPrimitives.ReadInt32LittleEndian(arguments[at..]);
}
