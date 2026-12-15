namespace MasonLab.CommandLine;

/// <summary>The exit codes <see cref="CommandLineRun"/> uses unless told otherwise.</summary>
public static class ExitCodes
{
    /// <summary>The command did what was asked.</summary>
    public const int Succeeded = 0;

    /// <summary>The command ran and failed, or found a problem it was asked to look for (a CI check, for example).</summary>
    public const int Failed = 1;

    /// <summary>The command line was wrong: an unknown option, a missing or bad value. Nothing ran.</summary>
    public const int Usage = 2;
}
