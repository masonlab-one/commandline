namespace MasonLab.CommandLine.Tests;

public class ListValueTests
{
    private static (int Exit, T Value, Captured Io) Run<T>(Option<T> option, params string[] args)
    {
        T value = default!;
        var io = new Captured();
        var exit = new RootCommand("app").With(option).Does(r => value = r.GetValue(option)!).Run(args, io.Options());
        return (exit, value, io);
    }

    [Fact]
    public void Separated_splits_trims_and_drops_blank_items_across_repeats()
    {
        var (exit, value, _) = Run(new Option<string[]>("--format", "-f").Separated(','), "-f", "css, scss,,", "-f", "json");

        Assert.Equal(0, exit);
        Assert.Equal(["css", "scss", "json"], value);
    }

    [Fact]
    public void Separated_with_AllowMultipleArgumentsPerToken_also_takes_spaces()
    {
        var option = new Option<string[]>("-f") { AllowMultipleArgumentsPerToken = true }.Separated(',');

        Assert.Equal(["a", "b", "c"], Run(option, "-f", "a", "b,c").Value);
    }

    [Fact]
    public void Separated_enum_lists_read_names_and_numbers_and_reject_undeclared_values()
    {
        Assert.Equal([Mode.Decrypt, Mode.Encrypt], Run(new Option<Mode[]>("--modes").Separated(','), "--modes", "decrypt,2").Value);

        var (exit, _, io) = Run(new Option<Mode[]>("--modes").Separated(','), "--modes", "Decrypt,9,Sign");
        Assert.Equal(ExitCodes.Usage, exit);
        Assert.Equal(
            ["'9' is not a value of --modes. Use one of: Decrypt, Encrypt.", "'Sign' is not a value of --modes. Use one of: Decrypt, Encrypt."],
            io.ErrorLines[..2]);
    }

    [Fact]
    public void Pairs_reads_key_value_pairs_and_the_last_value_of_a_key_wins()
    {
        var (exit, value, _) = Run(
            new Option<Dictionary<string, string>>("--role", "-r").Pairs(),
            "-r", "primary=color.blue", "-r", "font=Inter, sans-serif", "-r", "primary = color.red", "-r", "query=a=b");

        Assert.Equal(0, exit);
        Assert.Equal("color.red", value["primary"]);
        Assert.Equal("Inter, sans-serif", value["font"]);
        Assert.Equal("a=b", value["query"]);
        Assert.Equal(3, value.Count);
    }

    [Fact]
    public void Pairs_is_empty_when_not_given()
    {
        var (exit, value, _) = Run(new Option<Dictionary<string, string>>("--role").Pairs());

        Assert.Equal(0, exit);
        Assert.Empty(value);
    }

    [Theory]
    [InlineData("primary")]
    [InlineData("=x")]
    [InlineData("primary=")]
    public void Pairs_rejects_items_without_key_and_value(string given)
    {
        var (exit, _, io) = Run(new Option<Dictionary<string, string>>("--role").Pairs(), "--role", given);

        Assert.Equal(ExitCodes.Usage, exit);
        Assert.Equal($"--role takes key=value; got '{given}'.", io.ErrorLines[0]);
    }

    [Fact]
    public void Pairs_takes_a_separator_and_a_key_comparer()
    {
        var value = Run(new Option<Dictionary<string, string>>("-D").Pairs(':', StringComparer.OrdinalIgnoreCase), "-D", "Key:1", "-D", "KEY:2").Value;

        Assert.Equal("2", Assert.Single(value).Value);
    }
}
