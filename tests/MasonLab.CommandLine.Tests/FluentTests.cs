namespace MasonLab.CommandLine.Tests;

public class FluentTests
{
    [Fact]
    public void With_adds_options_arguments_and_subcommands_in_order()
    {
        var verbose = new Option<bool>("--verbose");
        var name = new Argument<string>("name");
        var url = new Argument<string>("url");
        var add = new Command("add");
        var remote = new Command("remote").With(verbose, name, add, url);

        Assert.Equal([verbose], remote.Options);
        Assert.Equal([name, url], remote.Arguments);
        Assert.Equal([add], remote.Subcommands);
    }

    [Fact]
    public void With_keeps_the_command_type()
    {
        RootCommand root = new RootCommand("app").With(new Option<bool>("--x"));

        Assert.Single(root.Options, o => o.Name == "--x");
    }

    [Fact]
    public void With_rejects_symbols_a_command_cannot_hold()
    {
        var error = Assert.Throws<ArgumentException>(() => new Command("app").With(new Directive("debug")));

        Assert.Contains("'debug'", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void A_tree_is_one_expression()
    {
        var name = new Argument<string>("name");
        var url = new Argument<string>("url");
        string? added = null;
        var root = new RootCommand("git").With(
            new Command("remote", "Manage remotes").With(
                new Command("add", "Add a remote").With(name, url).Does(r => added = $"{r.GetValue(name)} {r.GetValue(url)}")));

        var exit = root.Run(["remote", "add", "origin", "https://example.test/repo.git"], new Captured().Options());

        Assert.Equal(0, exit);
        Assert.Equal("origin https://example.test/repo.git", added);
    }

    [Fact]
    public void Does_returns_the_action_exit_code()
    {
        var root = new RootCommand("app").Does(_ => 7);

        Assert.Equal(7, root.Run([], new Captured().Options()));
    }

    [Fact]
    public async Task Does_runs_async_actions()
    {
        var ran = false;
        var plain = new RootCommand("app").Does(async (_, ct) =>
        {
            await Task.Delay(1, ct);
            ran = true;
        });
        var coded = new RootCommand("app").Does(async (_, ct) =>
        {
            await Task.Delay(1, ct);
            return 3;
        });

        Assert.Equal(0, await plain.RunAsync([], new Captured().Options(), TestContext.Current.CancellationToken));
        Assert.True(ran);
        Assert.Equal(3, await coded.RunAsync([], new Captured().Options(), TestContext.Current.CancellationToken));
    }

    [Fact]
    public void AlsoCalled_adds_aliases_to_commands_and_options()
    {
        var amend = new Option<bool>("--amend").AlsoCalled("-a");
        var amended = false;
        var root = new RootCommand("git").With(new Command("commit").AlsoCalled("ci").With(amend).Does(r => amended = r.GetValue(amend)));

        Assert.Equal(0, root.Run(["ci", "-a"], new Captured().Options()));
        Assert.True(amended);
    }

    [Fact]
    public void Hidden_leaves_a_symbol_out_of_help_but_it_still_parses()
    {
        var secret = new Option<bool>("--secret").Hidden();
        var seen = false;
        var root = new RootCommand("app").With(secret).Does(r => seen = r.GetValue(secret));
        var help = new Captured();

        root.Run(["--help"], help.Options());
        Assert.DoesNotContain("--secret", help.Output.ToString(), StringComparison.Ordinal);
        Assert.Equal(0, root.Run(["--secret"], new Captured().Options()));
        Assert.True(seen);
    }
}
