using System.CommandLine;

namespace MasonLab.CommandLine;

/// <summary>Fluent helpers for <see cref="Option"/> that the object initializer can't express.</summary>
public static class OptionExtensions
{
    /// <summary>Adds other names for the option, such as <c>-v</c> for <c>--verbose</c>.</summary>
    /// <typeparam name="TOption">The option type.</typeparam>
    /// <param name="option">The option.</param>
    /// <param name="aliases">The other names.</param>
    /// <returns>The same option.</returns>
    public static TOption AlsoCalled<TOption>(this TOption option, params string[] aliases)
        where TOption : Option
    {
        ArgumentNullException.ThrowIfNull(option);
        ArgumentNullException.ThrowIfNull(aliases);
        foreach (var alias in aliases)
        {
            option.Aliases.Add(alias);
        }
        return option;
    }
}
