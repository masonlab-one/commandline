namespace MasonLab.CommandLine;

/// <summary>
/// Thrown by an action when the command line was wrong in a way the parser could not see, such as two options that
/// can't be used together. <see cref="CommandLineRun"/> writes its message and returns the usage exit code.
/// </summary>
public class CommandLineUsageException : Exception
{
    /// <summary>Creates the exception with a default message.</summary>
    public CommandLineUsageException()
        : base("The command line is not valid.")
    {
    }

    /// <summary>Creates the exception.</summary>
    /// <param name="message">What was wrong, written as is.</param>
    public CommandLineUsageException(string message)
        : base(message)
    {
    }

    /// <summary>Creates the exception.</summary>
    /// <param name="message">What was wrong, written as is.</param>
    /// <param name="innerException">The cause.</param>
    public CommandLineUsageException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
