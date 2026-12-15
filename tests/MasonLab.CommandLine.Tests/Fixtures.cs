namespace MasonLab.CommandLine.Tests;

public enum Mode
{
    Decrypt = 1,
    Encrypt = 2,
}

[Flags]
public enum Access
{
    Read = 1,
    Write = 2,
    Execute = 4,
}

/// <summary>Runs a command line with captured output.</summary>
internal sealed class Captured
{
    public StringWriter Output { get; } = new();

    public StringWriter Error { get; } = new();

    public CommandLineRunOptions Options(string prefix = "", bool responseFiles = true) =>
        new() { Output = Output, Error = Error, MessagePrefix = prefix, ResponseFiles = responseFiles };

    public string[] ErrorLines => Error.ToString().Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
