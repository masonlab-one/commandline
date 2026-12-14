using System.CommandLine;
using System.CommandLine.Invocation;
using System.CommandLine.Parsing;

namespace MasonLab.CommandLine;

/// <summary>
/// Parses and runs a command line with fixed exit codes: <see cref="ExitCodes.Succeeded"/> (or what the action returns),
/// <see cref="CommandLineRunOptions.UsageExitCode"/> for a parse error or a <see cref="CommandLineUsageException"/>, and the
/// code registered with <see cref="CommandLineRunOptions.Handle{TException}"/> for an expected exception. Parse errors and
/// handled exceptions are written as one line each to the error writer, with the prefix, and never as a stack trace.
/// </summary>
public static class CommandLineRun
{
    /// <summary>Parses <paramref name="args"/> and runs the chosen command's action.</summary>
    /// <param name="command">The root command.</param>
    /// <param name="args">The arguments, without the program name.</param>
    /// <param name="options">Writers, prefix, exit codes and parser switches; defaults when null.</param>
    /// <returns>The exit code.</returns>
    public static int Run(this Command command, IReadOnlyList<string> args, CommandLineRunOptions? options = null)
    {
        options ??= new CommandLineRunOptions();
        var result = Parse(command, args, options);
        if (ReportParseErrors(result, options))
        {
            return options.UsageExitCode;
        }
        try
        {
            return result.Invoke(Invocation(options));
        }
        catch (Exception ex) when (options.TryHandle(ex, out var exitCode, out var message))
        {
            WriteLine(options, message);
            return exitCode;
        }
    }

    /// <summary>Parses <paramref name="args"/> and runs the chosen command's action, asynchronously.</summary>
    /// <param name="command">The root command.</param>
    /// <param name="args">The arguments, without the program name.</param>
    /// <param name="options">Writers, prefix, exit codes and parser switches; defaults when null.</param>
    /// <param name="cancellationToken">Cancels the action; Ctrl+C and process termination cancel it too.</param>
    /// <returns>The exit code.</returns>
    public static async Task<int> RunAsync(
        this Command command, IReadOnlyList<string> args, CommandLineRunOptions? options = null, CancellationToken cancellationToken = default)
    {
        options ??= new CommandLineRunOptions();
        var result = Parse(command, args, options);
        if (ReportParseErrors(result, options))
        {
            return options.UsageExitCode;
        }
        try
        {
            return await result.InvokeAsync(Invocation(options), cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex) when (options.TryHandle(ex, out var exitCode, out var message))
        {
            WriteLine(options, message);
            return exitCode;
        }
    }

    private static ParseResult Parse(Command command, IReadOnlyList<string> args, CommandLineRunOptions options)
    {
        ArgumentNullException.ThrowIfNull(command);
        ArgumentNullException.ThrowIfNull(args);
        var configuration = new ParserConfiguration { EnablePosixBundling = options.PosixBundling };
        if (!options.ResponseFiles)
        {
            configuration.ResponseFileTokenReplacer = null;
        }
        return command.Parse(args, configuration);
    }

    /// <summary>Writes the parse errors; false when there are none or when help, version or another option action wins.</summary>
    private static bool ReportParseErrors(ParseResult result, CommandLineRunOptions options)
    {
        if (result.Errors.Count == 0 || result.Action is not ParseErrorAction)
        {
            return false;
        }
        foreach (var error in result.Errors)
        {
            WriteLine(options, error.Message);
        }
        WriteLine(options, $"Run '{CommandPath(result.CommandResult)} --help' for usage.");
        return true;
    }

    private static string CommandPath(CommandResult result)
    {
        var names = new List<string>();
        for (SymbolResult? at = result; at is not null; at = at.Parent)
        {
            if (at is CommandResult command)
            {
                names.Add(command.Command.Name);
            }
        }
        names.Reverse();
        return string.Join(' ', names);
    }

    private static InvocationConfiguration Invocation(CommandLineRunOptions options)
    {
        var invocation = new InvocationConfiguration { EnableDefaultExceptionHandler = false };
        if (options.Output is not null)
        {
            invocation.Output = options.Output;
        }
        if (options.Error is not null)
        {
            invocation.Error = options.Error;
        }
        return invocation;
    }

    /// <summary>Writes a message with the prefix; later lines of a multi-line message are indented under it.</summary>
    private static void WriteLine(CommandLineRunOptions options, string message)
    {
        var error = options.Error ?? Console.Error;
        var lines = message.ReplaceLineEndings("\n").TrimEnd('\n').Split('\n');
        error.WriteLine(options.MessagePrefix + lines[0]);
        foreach (var line in lines.Skip(1))
        {
            error.WriteLine($"{options.MessagePrefix}  {line}");
        }
    }
}
