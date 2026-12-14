using System.CommandLine;

namespace MasonLab.CommandLine;

/// <summary>
/// Fluent building for <see cref="Command"/>: <c>Add</c> and <c>SetAction</c> return nothing in System.CommandLine 3, so
/// these return the command and a whole tree can be written as one expression.
/// </summary>
/// <example>
/// <code>
/// var push = new Command("push", "Upload commits")
///     .With(remote, branch, force)
///     .Does(r =&gt; Push(r.GetValue(remote)!, r.GetValue(branch), r.GetValue(force)));
/// </code>
/// </example>
public static class CommandExtensions
{
    /// <summary>Adds options, arguments and subcommands, in order.</summary>
    /// <typeparam name="TCommand">The command type, kept so the chain stays typed (for example <see cref="RootCommand"/>).</typeparam>
    /// <param name="command">The command to add to.</param>
    /// <param name="children">Each an <see cref="Option"/>, an <see cref="Argument"/> or a <see cref="Command"/>.</param>
    /// <returns>The same command.</returns>
    /// <exception cref="ArgumentException">A child is another kind of symbol.</exception>
    public static TCommand With<TCommand>(this TCommand command, params Symbol[] children)
        where TCommand : Command
    {
        ArgumentNullException.ThrowIfNull(command);
        ArgumentNullException.ThrowIfNull(children);
        foreach (var child in children)
        {
            switch (child)
            {
                case Option option:
                    command.Add(option);
                    break;
                case Argument argument:
                    command.Add(argument);
                    break;
                case Command subcommand:
                    command.Add(subcommand);
                    break;
                case null:
                    throw new ArgumentException($"A child of '{command.Name}' is null.", nameof(children));
                default:
                    throw new ArgumentException(
                        $"'{child.Name}' is a {child.GetType().Name}; a command takes options, arguments and subcommands.",
                        nameof(children));
            }
        }
        return command;
    }

    /// <summary>Sets what the command does; it ends with exit code 0.</summary>
    /// <typeparam name="TCommand">The command type.</typeparam>
    /// <param name="command">The command.</param>
    /// <param name="action">The action.</param>
    /// <returns>The same command.</returns>
    public static TCommand Does<TCommand>(this TCommand command, Action<ParseResult> action)
        where TCommand : Command
    {
        ArgumentNullException.ThrowIfNull(command);
        command.SetAction(action);
        return command;
    }

    /// <summary>Sets what the command does; the action returns the exit code.</summary>
    /// <typeparam name="TCommand">The command type.</typeparam>
    /// <param name="command">The command.</param>
    /// <param name="action">The action.</param>
    /// <returns>The same command.</returns>
    public static TCommand Does<TCommand>(this TCommand command, Func<ParseResult, int> action)
        where TCommand : Command
    {
        ArgumentNullException.ThrowIfNull(command);
        command.SetAction(action);
        return command;
    }

    /// <summary>Sets what the command does, asynchronously; it ends with exit code 0.</summary>
    /// <typeparam name="TCommand">The command type.</typeparam>
    /// <param name="command">The command.</param>
    /// <param name="action">The action. The token is cancelled on Ctrl+C or process termination.</param>
    /// <returns>The same command.</returns>
    public static TCommand Does<TCommand>(this TCommand command, Func<ParseResult, CancellationToken, Task> action)
        where TCommand : Command
    {
        ArgumentNullException.ThrowIfNull(command);
        command.SetAction(action);
        return command;
    }

    /// <summary>Sets what the command does, asynchronously; the action returns the exit code.</summary>
    /// <typeparam name="TCommand">The command type.</typeparam>
    /// <param name="command">The command.</param>
    /// <param name="action">The action. The token is cancelled on Ctrl+C or process termination.</param>
    /// <returns>The same command.</returns>
    public static TCommand Does<TCommand>(this TCommand command, Func<ParseResult, CancellationToken, Task<int>> action)
        where TCommand : Command
    {
        ArgumentNullException.ThrowIfNull(command);
        command.SetAction(action);
        return command;
    }

    /// <summary>Adds other names for the command, such as <c>ci</c> for <c>commit</c>.</summary>
    /// <typeparam name="TCommand">The command type.</typeparam>
    /// <param name="command">The command.</param>
    /// <param name="aliases">The other names.</param>
    /// <returns>The same command.</returns>
    public static TCommand AlsoCalled<TCommand>(this TCommand command, params string[] aliases)
        where TCommand : Command
    {
        ArgumentNullException.ThrowIfNull(command);
        ArgumentNullException.ThrowIfNull(aliases);
        foreach (var alias in aliases)
        {
            command.Aliases.Add(alias);
        }
        return command;
    }

    /// <summary>Leaves the command, option or argument out of help and completions; it still parses.</summary>
    /// <typeparam name="TSymbol">The symbol type.</typeparam>
    /// <param name="symbol">The command, option or argument.</param>
    /// <returns>The same symbol.</returns>
    public static TSymbol Hidden<TSymbol>(this TSymbol symbol)
        where TSymbol : Symbol
    {
        ArgumentNullException.ThrowIfNull(symbol);
        symbol.Hidden = true;
        return symbol;
    }
}
