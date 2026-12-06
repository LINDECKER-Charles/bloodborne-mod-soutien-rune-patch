using Bloodborne.Formats;

namespace GuidanceRuneFix.Tests;

/// <summary>Two events alike to the byte: rest behaviour, parameters and every instruction.</summary>
internal static class EventAssert
{
    public static void Same(EmevdEvent expected, EmevdEvent actual)
    {
        Assert.Equal(expected.Id, actual.Id);
        Assert.Equal(expected.RestBehavior, actual.RestBehavior);
        Assert.Equal(expected.Parameters, actual.Parameters);
        Assert.Equal(expected.Instructions.Count, actual.Instructions.Count);
        Assert.All(expected.Instructions.Zip(actual.Instructions), pair => Assert.True(pair.First.SameAs(pair.Second), pair.Second.ToString()));
    }
}
