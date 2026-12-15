namespace MasonLab.CommandLine.Tests;

public class ValueCheckTests
{
    private static (int Exit, T Value, Captured Io) Run<T>(Option<T> option, params string[] args)
    {
        T value = default!;
        var io = new Captured();
        var exit = new RootCommand("app").With(option).Does(r => value = r.GetValue(option)!).Run(args, io.Options());
        return (exit, value, io);
    }

    private static (int Exit, T Value, Captured Io) Run<T>(Argument<T> argument, params string[] args)
    {
        T value = default!;
        var io = new Captured();
        var exit = new RootCommand("app").With(argument).Does(r => value = r.GetValue(argument)!).Run(args, io.Options());
        return (exit, value, io);
    }

    [Fact]
    public void System_CommandLine_alone_accepts_undeclared_enum_numbers()
    {
        // The reason DefinedValuesOnly exists; if this starts failing, System.CommandLine fixed it upstream.
        var (exit, value, _) = Run(new Option<Mode>("--type", "-t"), "-t", "9");

        Assert.Equal(0, exit);
        Assert.Equal((Mode)9, value);
    }

    [Theory]
    [InlineData("9")]
    [InlineData("0")]
    [InlineData("-1")]
    public void DefinedValuesOnly_rejects_undeclared_numbers(string given)
    {
        var (exit, _, io) = Run(new Option<Mode>("--type", "-t").DefinedValuesOnly(), "-t", given);

        Assert.Equal(ExitCodes.Usage, exit);
        Assert.Equal($"'{given}' is not a value of --type. Use one of: Decrypt, Encrypt.", io.ErrorLines[0]);
    }

    [Theory]
    [InlineData("2", Mode.Encrypt)]
    [InlineData("Encrypt", Mode.Encrypt)]
    [InlineData("decrypt", Mode.Decrypt)]
    public void DefinedValuesOnly_accepts_names_in_any_case_and_declared_numbers(string given, Mode expected)
    {
        var (exit, value, _) = Run(new Option<Mode>("--type", "-t").DefinedValuesOnly(), "-t", given);

        Assert.Equal(0, exit);
        Assert.Equal(expected, value);
    }

    [Fact]
    public void DefinedValuesOnly_rejects_two_values_of_an_enum_that_is_not_flags()
    {
        // Enum.TryParse would OR them: Decrypt|Encrypt = 3, or "Monday,Tuesday" = Wednesday.
        var (exit, _, io) = Run(new Option<DayOfWeek>("--day").DefinedValuesOnly(), "--day", "Monday,Tuesday");

        Assert.Equal(ExitCodes.Usage, exit);
        Assert.StartsWith("--day takes one value; got 'Monday,Tuesday'.", io.ErrorLines[0], StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("Read,Write", Access.Read | Access.Write)]
    [InlineData("7", Access.Read | Access.Write | Access.Execute)]
    public void DefinedValuesOnly_accepts_combinations_of_declared_flags(string given, Access expected)
    {
        var (exit, value, _) = Run(new Option<Access>("--access").DefinedValuesOnly(), "--access", given);

        Assert.Equal(0, exit);
        Assert.Equal(expected, value);
    }

    [Theory]
    [InlineData("8")]
    [InlineData("99999999")]
    public void DefinedValuesOnly_rejects_undeclared_flag_bits(string given)
    {
        var (exit, _, _) = Run(new Option<Access>("--access").DefinedValuesOnly(), "--access", given);

        Assert.Equal(ExitCodes.Usage, exit);
    }

    [Fact]
    public void DefinedValuesOnly_leaves_conversion_errors_to_System_CommandLine()
    {
        var (exit, _, io) = Run(new Option<Mode>("--type").DefinedValuesOnly(), "--type", "Sign");

        Assert.Equal(ExitCodes.Usage, exit);
        Assert.Single(io.ErrorLines, line => line.Contains("'Sign'", StringComparison.Ordinal));
    }

    [Fact]
    public void DefinedValuesOnly_does_not_check_the_default()
    {
        var (exit, value, _) = Run(new Option<Mode>("--type") { DefaultValueFactory = _ => Mode.Decrypt }.DefinedValuesOnly());

        Assert.Equal(0, exit);
        Assert.Equal(Mode.Decrypt, value);
    }

    [Fact]
    public void DefinedValuesOnly_works_on_nullable_and_array_options_and_on_arguments()
    {
        Assert.Equal(ExitCodes.Usage, Run(new Option<Mode?>("--type").DefinedValuesOnly(), "--type", "5").Exit);
        Assert.Null(Run(new Option<Mode?>("--type").DefinedValuesOnly()).Value);
        Assert.Equal(ExitCodes.Usage, Run(new Option<Mode[]>("--type").DefinedValuesOnly(), "--type", "1", "--type", "5").Exit);
        Assert.Equal([Mode.Decrypt, Mode.Encrypt], Run(new Option<Mode[]>("--type").DefinedValuesOnly(), "--type", "1", "--type", "encrypt").Value);

        var (exit, _, io) = Run(new Argument<Mode>("mode").DefinedValuesOnly(), "5");
        Assert.Equal(ExitCodes.Usage, exit);
        Assert.Equal("'5' is not a value of <mode>. Use one of: Decrypt, Encrypt.", io.ErrorLines[0]);
        Assert.Equal(ExitCodes.Usage, Run(new Argument<Mode?>("mode").DefinedValuesOnly(), "5").Exit);
        Assert.Equal(ExitCodes.Usage, Run(new Argument<Mode[]>("modes").DefinedValuesOnly(), "1", "5").Exit);
    }

    [Theory]
    [InlineData("2")]
    [InlineData("4")]
    public void DefinedNamesOnly_rejects_numbers_even_declared_ones(string given)
    {
        var (exit, _, io) = Run(new Option<Access>("--access").DefinedNamesOnly(), "--access", given);

        Assert.Equal(ExitCodes.Usage, exit);
        Assert.StartsWith($"--access takes a name, not a number; got '{given}'.", io.ErrorLines[0], StringComparison.Ordinal);
    }

    [Fact]
    public void DefinedNamesOnly_accepts_names()
    {
        Assert.Equal(Mode.Encrypt, Run(new Option<Mode>("-t").DefinedNamesOnly(), "-t", "ENCRYPT").Value);
        Assert.Equal(Mode.Encrypt, Run(new Option<Mode?>("-t").DefinedNamesOnly(), "-t", "Encrypt").Value);
        Assert.Equal([Mode.Encrypt], Run(new Option<Mode[]>("-t").DefinedNamesOnly(), "-t", "Encrypt").Value);
        Assert.Equal(ExitCodes.Usage, Run(new Argument<Mode>("m").DefinedNamesOnly(), "1").Exit);
        Assert.Equal(ExitCodes.Usage, Run(new Argument<Mode?>("m").DefinedNamesOnly(), "1").Exit);
        Assert.Equal(ExitCodes.Usage, Run(new Argument<Mode[]>("m").DefinedNamesOnly(), "1").Exit);
    }

    [Fact]
    public void Must_reports_the_message_for_a_bad_value()
    {
        var (exit, _, io) = Run(new Option<int>("--port").Must(p => p > 0, p => $"--port must be above 0; got {p}."), "--port", "0");

        Assert.Equal(ExitCodes.Usage, exit);
        Assert.Equal("--port must be above 0; got 0.", io.ErrorLines[0]);
    }

    [Fact]
    public void Must_skips_defaults_and_values_that_did_not_convert()
    {
        var option = new Option<int>("--port") { DefaultValueFactory = _ => 0 }.Must(p => p > 0, "never shown for the default");

        Assert.Equal(0, Run(option).Exit);
        var (exit, _, io) = Run(new Option<int>("--port").Must(p => p > 0, "should not show"), "--port", "abc");
        Assert.Equal(ExitCodes.Usage, exit);
        Assert.DoesNotContain(io.ErrorLines, line => line.Contains("should not show", StringComparison.Ordinal));
    }

    [Fact]
    public void Must_works_on_arguments()
    {
        var (exit, _, io) = Run(new Argument<string>("name").Must(n => !n.Contains(' ', StringComparison.Ordinal), "<name> can't contain spaces."), "a b");

        Assert.Equal(ExitCodes.Usage, exit);
        Assert.Equal("<name> can't contain spaces.", io.ErrorLines[0]);
        Assert.Equal("ab", Run(new Argument<string>("name").Must(n => n.Length > 0, "empty"), "ab").Value);
    }

    [Fact]
    public void InRange_includes_both_ends()
    {
        Assert.Equal(1, Run(new Option<int>("--port").InRange(1, 65535), "--port", "1").Value);
        Assert.Equal(65535, Run(new Option<int>("--port").InRange(1, 65535), "--port", "65535").Value);
        var (exit, _, io) = Run(new Option<int>("--port").InRange(1, 65535), "--port", "65536");
        Assert.Equal(ExitCodes.Usage, exit);
        Assert.Equal("--port must be from 1 to 65535; got 65536.", io.ErrorLines[0]);
        Assert.Equal("<count> must be from 1 to 10; got 0.", Run(new Argument<int>("count").InRange(1, 10), "0").Io.ErrorLines[0]);
    }
}
