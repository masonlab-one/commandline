using System.CommandLine;
using System.CommandLine.Parsing;
using System.Runtime.CompilerServices;

namespace MasonLab.CommandLine;

/// <summary>
/// Value checks for options and arguments. Each adds a validator, so a bad value is a parse error: it is reported with
/// the other errors, before any action runs, and <see cref="CommandLineRun"/> exits with the usage code.
/// </summary>
public static class ValueChecks
{
    /// <summary>
    /// Rejects enum values that are not declared, such as <c>-t 9</c> for an enum with two members (System.CommandLine
    /// accepts any number). Names match in any case; a declared value's number is accepted too. Combinations of declared flags are allowed on a <see cref="FlagsAttribute"/> enum.
    /// </summary>
    /// <typeparam name="TEnum">The enum type.</typeparam>
    /// <param name="option">The option.</param>
    /// <returns>The same option.</returns>
    public static Option<TEnum> DefinedValuesOnly<TEnum>(this Option<TEnum> option)
        where TEnum : struct, Enum
    {
        ArgumentNullException.ThrowIfNull(option);
        option.Validators.Add(r => CheckEnumTokens<TEnum>(r, option.Name, allowNumbers: true));
        return option;
    }

    /// <inheritdoc cref="DefinedValuesOnly{TEnum}(Option{TEnum})"/>
    public static Option<TEnum?> DefinedValuesOnly<TEnum>(this Option<TEnum?> option)
        where TEnum : struct, Enum
    {
        ArgumentNullException.ThrowIfNull(option);
        option.Validators.Add(r => CheckEnumTokens<TEnum>(r, option.Name, allowNumbers: true));
        return option;
    }

    /// <inheritdoc cref="DefinedValuesOnly{TEnum}(Option{TEnum})"/>
    public static Option<TEnum[]> DefinedValuesOnly<TEnum>(this Option<TEnum[]> option)
        where TEnum : struct, Enum
    {
        ArgumentNullException.ThrowIfNull(option);
        option.Validators.Add(r => CheckEnumTokens<TEnum>(r, option.Name, allowNumbers: true));
        return option;
    }

    /// <summary>
    /// Rejects enum values that are not declared, such as <c>9</c> for an enum with two members (System.CommandLine
    /// accepts any number). Names match in any case; a declared value's number is accepted too. Combinations of declared flags are allowed on a <see cref="FlagsAttribute"/> enum.
    /// </summary>
    /// <typeparam name="TEnum">The enum type.</typeparam>
    /// <param name="argument">The argument.</param>
    /// <returns>The same argument.</returns>
    public static Argument<TEnum> DefinedValuesOnly<TEnum>(this Argument<TEnum> argument)
        where TEnum : struct, Enum
    {
        ArgumentNullException.ThrowIfNull(argument);
        argument.Validators.Add(r => CheckEnumTokens<TEnum>(r, Display(argument), allowNumbers: true));
        return argument;
    }

    /// <inheritdoc cref="DefinedValuesOnly{TEnum}(Argument{TEnum})"/>
    public static Argument<TEnum?> DefinedValuesOnly<TEnum>(this Argument<TEnum?> argument)
        where TEnum : struct, Enum
    {
        ArgumentNullException.ThrowIfNull(argument);
        argument.Validators.Add(r => CheckEnumTokens<TEnum>(r, Display(argument), allowNumbers: true));
        return argument;
    }

    /// <inheritdoc cref="DefinedValuesOnly{TEnum}(Argument{TEnum})"/>
    public static Argument<TEnum[]> DefinedValuesOnly<TEnum>(this Argument<TEnum[]> argument)
        where TEnum : struct, Enum
    {
        ArgumentNullException.ThrowIfNull(argument);
        argument.Validators.Add(r => CheckEnumTokens<TEnum>(r, Display(argument), allowNumbers: true));
        return argument;
    }

    /// <summary>
    /// Like <see cref="DefinedValuesOnly{TEnum}(Option{TEnum})"/>, and numbers are refused too: only declared names
    /// (any case) are accepted, so renumbering the enum can't silently change what a script means.
    /// </summary>
    /// <typeparam name="TEnum">The enum type.</typeparam>
    /// <param name="option">The option.</param>
    /// <returns>The same option.</returns>
    public static Option<TEnum> DefinedNamesOnly<TEnum>(this Option<TEnum> option)
        where TEnum : struct, Enum
    {
        ArgumentNullException.ThrowIfNull(option);
        option.Validators.Add(r => CheckEnumTokens<TEnum>(r, option.Name, allowNumbers: false));
        return option;
    }

    /// <inheritdoc cref="DefinedNamesOnly{TEnum}(Option{TEnum})"/>
    public static Option<TEnum?> DefinedNamesOnly<TEnum>(this Option<TEnum?> option)
        where TEnum : struct, Enum
    {
        ArgumentNullException.ThrowIfNull(option);
        option.Validators.Add(r => CheckEnumTokens<TEnum>(r, option.Name, allowNumbers: false));
        return option;
    }

    /// <inheritdoc cref="DefinedNamesOnly{TEnum}(Option{TEnum})"/>
    public static Option<TEnum[]> DefinedNamesOnly<TEnum>(this Option<TEnum[]> option)
        where TEnum : struct, Enum
    {
        ArgumentNullException.ThrowIfNull(option);
        option.Validators.Add(r => CheckEnumTokens<TEnum>(r, option.Name, allowNumbers: false));
        return option;
    }

    /// <summary>
    /// Like <see cref="DefinedValuesOnly{TEnum}(Argument{TEnum})"/>, and numbers are refused too: only declared names
    /// (any case) are accepted.
    /// </summary>
    /// <typeparam name="TEnum">The enum type.</typeparam>
    /// <param name="argument">The argument.</param>
    /// <returns>The same argument.</returns>
    public static Argument<TEnum> DefinedNamesOnly<TEnum>(this Argument<TEnum> argument)
        where TEnum : struct, Enum
    {
        ArgumentNullException.ThrowIfNull(argument);
        argument.Validators.Add(r => CheckEnumTokens<TEnum>(r, Display(argument), allowNumbers: false));
        return argument;
    }

    /// <inheritdoc cref="DefinedNamesOnly{TEnum}(Argument{TEnum})"/>
    public static Argument<TEnum?> DefinedNamesOnly<TEnum>(this Argument<TEnum?> argument)
        where TEnum : struct, Enum
    {
        ArgumentNullException.ThrowIfNull(argument);
        argument.Validators.Add(r => CheckEnumTokens<TEnum>(r, Display(argument), allowNumbers: false));
        return argument;
    }

    /// <inheritdoc cref="DefinedNamesOnly{TEnum}(Argument{TEnum})"/>
    public static Argument<TEnum[]> DefinedNamesOnly<TEnum>(this Argument<TEnum[]> argument)
        where TEnum : struct, Enum
    {
        ArgumentNullException.ThrowIfNull(argument);
        argument.Validators.Add(r => CheckEnumTokens<TEnum>(r, Display(argument), allowNumbers: false));
        return argument;
    }

    /// <summary>Fails parsing when a given value breaks a rule. Default values are not checked.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="option">The option.</param>
    /// <param name="rule">True when the value is acceptable.</param>
    /// <param name="error">The message for a value that is not, such as <c>"--port must be above 0."</c></param>
    /// <returns>The same option.</returns>
    public static Option<T> Must<T>(this Option<T> option, Func<T, bool> rule, string error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return option.Must(rule, _ => error);
    }

    /// <summary>Fails parsing when a given value breaks a rule. Default values are not checked.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="option">The option.</param>
    /// <param name="rule">True when the value is acceptable.</param>
    /// <param name="error">Builds the message from the value that is not.</param>
    /// <returns>The same option.</returns>
    public static Option<T> Must<T>(this Option<T> option, Func<T, bool> rule, Func<T, string> error)
    {
        ArgumentNullException.ThrowIfNull(option);
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(error);
        option.Validators.Add(r =>
        {
            if (r.Implicit || !TryGetValue<T>(r.GetValueOrDefault<T>, out var value))
            {
                return;
            }
            if (!rule(value))
            {
                r.AddError(error(value));
            }
        });
        return option;
    }

    /// <summary>Fails parsing when a given value breaks a rule. Default values are not checked.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="argument">The argument.</param>
    /// <param name="rule">True when the value is acceptable.</param>
    /// <param name="error">The message for a value that is not.</param>
    /// <returns>The same argument.</returns>
    public static Argument<T> Must<T>(this Argument<T> argument, Func<T, bool> rule, string error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return argument.Must(rule, _ => error);
    }

    /// <summary>Fails parsing when a given value breaks a rule. Default values are not checked.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="argument">The argument.</param>
    /// <param name="rule">True when the value is acceptable.</param>
    /// <param name="error">Builds the message from the value that is not.</param>
    /// <returns>The same argument.</returns>
    public static Argument<T> Must<T>(this Argument<T> argument, Func<T, bool> rule, Func<T, string> error)
    {
        ArgumentNullException.ThrowIfNull(argument);
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(error);
        argument.Validators.Add(r =>
        {
            if (r.Implicit || !TryGetValue<T>(r.GetValueOrDefault<T>, out var value))
            {
                return;
            }
            if (!rule(value))
            {
                r.AddError(error(value));
            }
        });
        return argument;
    }

    /// <summary>Fails parsing when a given value is outside <paramref name="min"/> to <paramref name="max"/>, both included.</summary>
    /// <typeparam name="T">The value type, such as <see cref="int"/> or <see cref="TimeSpan"/>.</typeparam>
    /// <param name="option">The option.</param>
    /// <param name="min">The lowest value allowed.</param>
    /// <param name="max">The highest value allowed.</param>
    /// <returns>The same option.</returns>
    public static Option<T> InRange<T>(this Option<T> option, T min, T max)
        where T : IComparable<T>
    {
        ArgumentNullException.ThrowIfNull(option);
        return option.Must(
            v => v.CompareTo(min) >= 0 && v.CompareTo(max) <= 0,
            v => $"{option.Name} must be from {min} to {max}; got {v}.");
    }

    /// <summary>Fails parsing when a given value is outside <paramref name="min"/> to <paramref name="max"/>, both included.</summary>
    /// <typeparam name="T">The value type, such as <see cref="int"/> or <see cref="TimeSpan"/>.</typeparam>
    /// <param name="argument">The argument.</param>
    /// <param name="min">The lowest value allowed.</param>
    /// <param name="max">The highest value allowed.</param>
    /// <returns>The same argument.</returns>
    public static Argument<T> InRange<T>(this Argument<T> argument, T min, T max)
        where T : IComparable<T>
    {
        ArgumentNullException.ThrowIfNull(argument);
        return argument.Must(
            v => v.CompareTo(min) >= 0 && v.CompareTo(max) <= 0,
            v => $"{Display(argument)} must be from {min} to {max}; got {v}.");
    }

    internal static string Display(Argument argument) => $"<{argument.Name}>";

    internal static string EnumNames<TEnum>()
        where TEnum : struct, Enum => string.Join(", ", Enum.GetNames<TEnum>());

    /// <summary>Parses one enum value by name (any case) or, when allowed, by number; null when it is not declared.</summary>
    internal static string? ParseEnum<TEnum>(string text, string display, bool allowNumbers, out TEnum value)
        where TEnum : struct, Enum
    {
        var trimmed = text.Trim();
        if (!Enum.TryParse(trimmed, ignoreCase: true, out value))
        {
            return $"'{text}' is not a value of {display}. Use one of: {EnumNames<TEnum>()}.";
        }
        if (trimmed.Contains(',', StringComparison.Ordinal) && !IsFlags<TEnum>())
        {
            // Enum.TryParse ORs "Monday,Tuesday" into Wednesday even when the enum is not [Flags].
            return $"{display} takes one value; got '{text}'. Use one of: {EnumNames<TEnum>()}.";
        }
        if (!allowNumbers && trimmed.Split(',').Any(part => IsNumber(part.Trim())))
        {
            return $"{display} takes a name, not a number; got '{text}'. Use one of: {EnumNames<TEnum>()}.";
        }
        return IsDeclared(value) ? null : $"'{text}' is not a value of {display}. Use one of: {EnumNames<TEnum>()}.";
    }

    private static void CheckEnumTokens<TEnum>(SymbolResult result, string display, bool allowNumbers)
        where TEnum : struct, Enum
    {
        var separated = ListValues.TryGetSeparator(result, out var separator);
        var values = result.Tokens.Select(token => token.Value);
        if (separated)
        {
            values = values.SelectMany(t => t.Split(separator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
        }
        foreach (var text in values)
        {
            // A value that is not an enum value at all is already a parse error (from the conversion, or from Separated
            // for a listed item); report only the ones that got through.
            if (Enum.TryParse<TEnum>(text.Trim(), ignoreCase: true, out _)
                && (!separated || ParseEnum<TEnum>(text, display, allowNumbers: true, out _) is null)
                && ParseEnum<TEnum>(text, display, allowNumbers, out _) is { } problem)
            {
                result.AddError(problem);
            }
        }
    }

    /// <summary>Gets the converted value; false when it did not convert, which System.CommandLine reports itself.</summary>
    private static bool TryGetValue<T>(Func<T> get, out T value)
    {
        try
        {
            value = get();
            return true;
        }
        catch (InvalidOperationException)
        {
            value = default!;
            return false;
        }
    }

    private static bool IsNumber(string text) =>
        text.Length > 0 && (char.IsAsciiDigit(text[0]) || (text.Length > 1 && text[0] is '-' or '+' && char.IsAsciiDigit(text[1])));

    private static bool IsDeclared<TEnum>(TEnum value)
        where TEnum : struct, Enum
    {
        if (Enum.IsDefined(value))
        {
            return true;
        }
        if (!IsFlags<TEnum>())
        {
            return false;
        }
        ulong declared = 0;
        foreach (var member in Enum.GetValues<TEnum>())
        {
            declared |= Bits(member);
        }
        return (Bits(value) & ~declared) == 0;
    }

    private static bool IsFlags<TEnum>()
        where TEnum : struct, Enum => typeof(TEnum).IsDefined(typeof(FlagsAttribute), inherit: false);

    private static ulong Bits<TEnum>(TEnum value)
        where TEnum : struct, Enum => Unsafe.SizeOf<TEnum>() switch
        {
            1 => Unsafe.As<TEnum, byte>(ref value),
            2 => Unsafe.As<TEnum, ushort>(ref value),
            4 => Unsafe.As<TEnum, uint>(ref value),
            _ => Unsafe.As<TEnum, ulong>(ref value),
        };
}
