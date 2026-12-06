namespace GuidanceRuneFix;

/// <summary>An expected failure, reported to the user as one line without a stack trace.</summary>
internal sealed class ModException : Exception
{
    public ModException(string message)
        : base(message)
    {
    }

    public ModException(string message, Exception inner)
        : base(message, inner)
    {
    }
}
