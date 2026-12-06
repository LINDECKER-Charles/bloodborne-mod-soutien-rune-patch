using System.Buffers.Binary;
using Bloodborne.Formats;
using GuidanceRuneFix.Events;

namespace GuidanceRuneFix.Tests;

/// <summary>
/// Runs an event the way the game would, for the instructions the mod writes, over a world of flags where the player
/// kills the crow and picks up what it drops. Any other instruction fails the run: a new one needs its meaning here.
/// </summary>
/// <param name="host">Whether the player runs the event in their own world (character type 0).</param>
/// <param name="flags">The flags on when the event starts.</param>
internal sealed class EventRun(bool host, IEnumerable<int> flags)
{
    private readonly HashSet<int> _flags = [.. flags];
    private readonly Dictionary<sbyte, List<Func<bool>>> _groups = [];

    /// <summary>Each flag the event sets, in order, with its state.</summary>
    public List<(int Flag, bool State)> Writes { get; } = [];

    /// <summary>Each item the event gives, with its count.</summary>
    public List<(int Type, int Item, long Count)> Given { get; } = [];

    /// <summary>What the event waited for, in order: <c>dead</c>, <c>pickup</c>.</summary>
    public List<string> Waits { get; } = [];

    /// <summary>The event stopped on a wait nothing in the world ever satisfies.</summary>
    public bool WaitsForever { get; private set; }

    /// <summary>The flags on once the event stopped.</summary>
    public IReadOnlySet<int> Flags => _flags;

    public static EventRun Of(EmevdEvent @event, bool host, params int[] flags)
    {
        var run = new EventRun(host, flags);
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
                    var isHost = Int(a, 4) == EventCode.Player && (sbyte)a[8] == EventCode.HostType && host;
                    Register((sbyte)a[0], () => isHost);
                    break;
                case (4, 0):
                    Assert.Equal(1, a[8]);
                    Register((sbyte)a[0], () => Waited("dead"));
                    break;
                case (3, 0):
                    var flag = Int(a, 4);
                    var state = a[1] == 1;
                    Register((sbyte)a[0], () => Flag(flag) == state || (state && flag == ModIds.RuneObtained && PickedUp()));
                    break;
                case (0, 0):
                    Assert.Equal(EventCode.Main, (sbyte)a[0]);
                    if (Holds((sbyte)a[2]) != (a[1] == 1))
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

    /// <summary>
    /// The engine drops the crow's lot only while its flag, P, is off; picking it up sets P. The player always picks it
    /// up, once the crow is dead.
    /// </summary>
    private bool PickedUp()
    {
        if (Flag(ModIds.RuneObtained) || !Waited("pickup"))
        {
            return false;
        }

        _flags.Add(ModIds.RuneObtained);
        return true;
    }

    private bool Waited(string what)
    {
        Waits.Add(what);
        return true;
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

    private bool Holds(sbyte group) => _groups.TryGetValue(group, out var conditions) && conditions.All(c => c());

    private static int Int(ReadOnlySpan<byte> arguments, int at) => BinaryPrimitives.ReadInt32LittleEndian(arguments[at..]);
}
