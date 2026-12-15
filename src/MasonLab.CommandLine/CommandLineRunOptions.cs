namespace MasonLab.CommandLine;

/// <summary>How <see cref="CommandLineRun"/> parses, where it writes and which exit codes it returns.</summary>
public sealed class CommandLineRunOptions
{
    private readonly List<Func<Exception, (int ExitCode, string Message)?>> handlers = [];

    /// <summary>Where actions write results; <see cref="Console.Out"/> when null.</summary>
    public TextWriter? Output { get; init; }

    /// <summary>Where parse errors, handled exceptions and actions' problems go; <see cref="Console.Error"/> when null.</summary>
    public TextWriter? Error { get; init; }

    /// <summary>Put before every parse error and handled-exception message, such as <c>"[tokens] "</c>. Empty by default.</summary>
    public string MessagePrefix { get; init; } = string.Empty;

    /// <summary>
    /// Whether an argument starting with <c>@</c> is read as a response file (a file of more arguments). True by default,
    /// as in System.CommandLine; set false when values may start with <c>@</c>, such as text, handles or decorators.
    /// </summary>
    public bool ResponseFiles { get; init; } = true;

    /// <summary>Whether <c>-abc</c> means <c>-a -b -c</c>. True by default, as in System.CommandLine.</summary>
    public bool PosixBundling { get; init; } = true;

    /// <summary>The exit code for a parse error or a <see cref="CommandLineUsageException"/>; <see cref="ExitCodes.Usage"/> by default.</summary>
    public int UsageExitCode { get; init; } = ExitCodes.Usage;

    /// <summary>
    /// Turns an expected exception from an action into one error line and an exit code, instead of a crash with a stack
    /// trace. The first registered handler whose type matches wins. Exceptions with no handler are rethrown.
    /// </summary>
    /// <typeparam name="TException">The exception type; subclasses match too.</typeparam>
    /// <param name="exitCode">The exit code; <see cref="ExitCodes.Failed"/> by default.</param>
    /// <param name="message">Builds the line to write; the exception's message when null.</param>
    /// <returns>These options, to chain.</returns>
    public CommandLineRunOptions Handle<TException>(int exitCode = ExitCodes.Failed, Func<TException, string>? message = null)
        where TException : Exception
    {
        handlers.Add(ex => ex is TException match ? (exitCode, message?.Invoke(match) ?? match.Message) : null);
        return this;
    }

    internal bool TryHandle(Exception exception, out int exitCode, out string message)
    {
        if (exception is CommandLineUsageException usage)
        {
            (exitCode, message) = (UsageExitCode, usage.Message);
            return true;
        }
        foreach (var handler in handlers)
        {
            if (handler(exception) is { } handled)
            {
                (exitCode, message) = handled;
                return true;
            }
        }
        (exitCode, message) = (0, string.Empty);
        return false;
    }
}
