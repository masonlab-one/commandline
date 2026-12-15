namespace MasonLab.CommandLine.Tests;

public class RunTests
{
    private sealed class ConfigException(string message) : Exception(message);

    [Fact]
    public void Parse_errors_are_prefixed_lines_with_a_help_hint_and_the_usage_exit_code()
    {
        var root = new RootCommand("app").With(new Command("build").With(new Option<int>("--jobs")).Does(_ => 0));
        root.Description = "app";
        var io = new Captured();

        var exit = root.Run(["build", "--jobs", "many"], io.Options("[app] "));

        Assert.Equal(ExitCodes.Usage, exit);
        Assert.StartsWith("[app] Cannot parse argument 'many' for option '--jobs'", io.ErrorLines[0], StringComparison.Ordinal);
        Assert.Equal($"[app] Run '{root.Name} build --help' for usage.", io.ErrorLines[^1]);
        Assert.Empty(io.Output.ToString());
    }

    [Fact]
    public void Every_line_of_a_multi_line_message_carries_the_prefix()
    {
        var root = new RootCommand("app").Does(_ => throw new CommandLineUsageException("Bad value. Did you mean one of:\nHigh\r\nLow\n"));
        var io = new Captured();

        root.Run([], io.Options("[app] "));

        Assert.Equal(["[app] Bad value. Did you mean one of:", "[app]   High", "[app]   Low"], io.ErrorLines);
    }

    [Fact]
    public void Unknown_commands_and_missing_subcommands_are_usage_errors()
    {
        var root = new RootCommand("app").With(new Command("build").Does(_ => 0));

        Assert.Equal(ExitCodes.Usage, root.Run(["biuld"], new Captured().Options()));
        Assert.Equal(ExitCodes.Usage, root.Run([], new Captured().Options()));
    }

    [Fact]
    public void A_usage_error_can_be_given_another_exit_code()
    {
        var root = new RootCommand("app").With(new Option<int>("--n")).Does(_ => 0);
        var io = new Captured();

        Assert.Equal(64, root.Run(["--n", "x"], new CommandLineRunOptions { Error = io.Error, UsageExitCode = 64 }));
    }

    [Fact]
    public void Help_wins_over_parse_errors_and_goes_to_output()
    {
        var root = new RootCommand("Does things.").With(new Argument<string>("file")).Does(_ => 0);
        var io = new Captured();

        var exit = root.Run(["--help"], io.Options());

        Assert.Equal(0, exit);
        Assert.Contains("Does things.", io.Output.ToString(), StringComparison.Ordinal);
        Assert.Empty(io.Error.ToString());
    }

    [Fact]
    public void Handled_exceptions_become_one_line_and_their_exit_code()
    {
        var root = new RootCommand("app").Does(_ => throw new ConfigException("tokens.json: no such file."));
        var io = new Captured();

        var exit = root.Run([], io.Options("[app] ").Handle<ConfigException>(3));

        Assert.Equal(3, exit);
        Assert.Equal(["[app] tokens.json: no such file."], io.ErrorLines);
    }

    [Fact]
    public void Handle_defaults_to_Failed_can_rewrite_the_message_and_the_first_match_wins()
    {
        var root = new RootCommand("app").Does(_ => throw new FileNotFoundException("gone", "a.json"));
        var io = new Captured();

        var exit = root.Run([], io.Options()
            .Handle<FileNotFoundException>(message: e => $"{e.FileName} was not found.")
            .Handle<IOException>(9));

        Assert.Equal(ExitCodes.Failed, exit);
        Assert.Equal(["a.json was not found."], io.ErrorLines);
    }

    [Fact]
    public void A_usage_exception_from_an_action_returns_the_usage_code()
    {
        var root = new RootCommand("app").Does(_ => throw new CommandLineUsageException("--out can't be used with --dry-run."));
        var io = new Captured();

        Assert.Equal(ExitCodes.Usage, root.Run([], io.Options("[app] ")));
        Assert.Equal(["[app] --out can't be used with --dry-run."], io.ErrorLines);
    }

    [Fact]
    public void Unhandled_exceptions_are_rethrown()
    {
        var root = new RootCommand("app").Does(_ => throw new InvalidOperationException("bug"));

        Assert.Throws<InvalidOperationException>(() => root.Run([], new Captured().Options()));
    }

    [Fact]
    public async Task RunAsync_handles_exceptions_like_Run()
    {
        var root = new RootCommand("app").Does(async (_, ct) =>
        {
            await Task.Delay(1, ct);
            throw new ConfigException("bad");
        });
        var io = new Captured();

        Assert.Equal(4, await root.RunAsync([], io.Options().Handle<ConfigException>(4), TestContext.Current.CancellationToken));
        Assert.Equal(["bad"], io.ErrorLines);
        Assert.Equal(ExitCodes.Usage, await new RootCommand("app").With(new Option<int>("--n")).Does((_, _) => Task.CompletedTask)
            .RunAsync(["--n", "x"], new Captured().Options(), TestContext.Current.CancellationToken));
    }

    [Fact]
    public void Response_files_can_be_switched_off_for_values_that_start_with_an_at_sign()
    {
        var text = new Argument<string>("text");
        string? seen = null;
        var root = new RootCommand("app").With(text).Does(r => seen = r.GetValue(text));
        var on = new Captured();

        Assert.Equal(ExitCodes.Usage, root.Run(["@handle"], on.Options()));
        Assert.Contains(on.ErrorLines, line => line.Contains("Response file not found", StringComparison.Ordinal));
        Assert.Equal(0, root.Run(["@handle"], new Captured().Options(responseFiles: false)));
        Assert.Equal("@handle", seen);
    }

    [Fact]
    public void Posix_bundling_can_be_switched_off()
    {
        var a = new Option<bool>("-a");
        var b = new Option<bool>("-b");
        var root = new RootCommand("app").With(a, b).Does(_ => 0);

        Assert.Equal(0, root.Run(["-ab"], new Captured().Options()));
        Assert.Equal(ExitCodes.Usage, root.Run(["-ab"], new CommandLineRunOptions { Error = TextWriter.Null, PosixBundling = false }));
    }

    [Fact]
    public void Actions_write_to_the_given_output()
    {
        var root = new RootCommand("app").Does(r => r.InvocationConfiguration.Output.WriteLine("hello"));
        var io = new Captured();

        root.Run([], io.Options());

        Assert.Equal("hello", io.Output.ToString().Trim());
    }
}
