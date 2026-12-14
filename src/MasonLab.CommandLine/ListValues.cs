using System.CommandLine;
using System.CommandLine.Parsing;

namespace MasonLab.CommandLine;

/// <summary>
/// Options that take several values in one token: <c>-f css,scss</c> lists and <c>-r primary=color.blue</c> pairs.
/// Each still accepts the option repeated (<c>-f css -f scss</c>); set <see cref="Option.AllowMultipleArgumentsPerToken"/>
/// as well to also accept <c>-f css scss</c>.
/// </summary>
public static class ListValues
{
    /// <summary>Splits each value on <paramref name="separator"/>, so with <c>','</c> <c>-f a,b -f c</c> gives <c>a</c>, <c>b</c>, <c>c</c>. Blank items are dropped.</summary>
    /// <param name="option">The option.</param>
    /// <param name="separator">The separator.</param>
    /// <returns>The same option.</returns>
    public static Option<string[]> Separated(this Option<string[]> option, char separator)
    {
        ArgumentNullException.ThrowIfNull(option);
        option.CustomParser = r => [.. Split(r, separator)];
        return option;
    }

    /// <summary>
    /// Splits each value on <paramref name="separator"/> and reads each item as an enum value by name (any case) or
    /// number. Values that are not declared are parse errors, as with
    /// <see cref="ValueChecks.DefinedValuesOnly{TEnum}(Option{TEnum[]})"/>.
    /// </summary>
    /// <typeparam name="TEnum">The enum type.</typeparam>
    /// <param name="option">The option.</param>
    /// <param name="separator">The separator.</param>
    /// <returns>The same option.</returns>
    public static Option<TEnum[]> Separated<TEnum>(this Option<TEnum[]> option, char separator)
        where TEnum : struct, Enum
    {
        ArgumentNullException.ThrowIfNull(option);
        option.CustomParser = r =>
        {
            var values = new List<TEnum>();
            foreach (var item in Split(r, separator))
            {
                if (ValueChecks.ParseEnum<TEnum>(item, option.Name, allowNumbers: true, out var value) is { } problem)
                {
                    r.AddError(problem);
                }
                else
                {
                    values.Add(value);
                }
            }
            return [.. values];
        };
        return option;
    }

    /// <summary>
    /// Reads <c>key=value</c> pairs, one per value, such as <c>-r primary=color.blue -r danger=color.red</c>. A key given
    /// twice keeps its last value. A value may contain the separator and commas: only the first separator splits.
    /// </summary>
    /// <param name="option">The option.</param>
    /// <param name="separator">The character between key and value.</param>
    /// <param name="keyComparer">How keys compare; ordinal by default.</param>
    /// <returns>The same option.</returns>
    public static Option<Dictionary<string, string>> Pairs(
        this Option<Dictionary<string, string>> option, char separator = '=', StringComparer? keyComparer = null)
    {
        ArgumentNullException.ThrowIfNull(option);
        option.Arity = ArgumentArity.OneOrMore;
        option.HelpName ??= $"key{separator}value";
        option.DefaultValueFactory ??= _ => new Dictionary<string, string>(keyComparer ?? StringComparer.Ordinal);
        option.CustomParser = r =>
        {
            var pairs = new Dictionary<string, string>(keyComparer ?? StringComparer.Ordinal);
            foreach (var item in r.Tokens.Select(t => t.Value))
            {
                var at = item.IndexOf(separator, StringComparison.Ordinal);
                var key = at > 0 ? item[..at].Trim() : string.Empty;
                if (key.Length == 0 || at == item.Length - 1)
                {
                    r.AddError($"{option.Name} takes key{separator}value; got '{item}'.");
                    continue;
                }
                pairs[key] = item[(at + 1)..].Trim();
            }
            return pairs;
        };
        return option;
    }

    private static IEnumerable<string> Split(ArgumentResult result, char separator) =>
        result.Tokens.SelectMany(t => t.Value.Split(separator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
}
