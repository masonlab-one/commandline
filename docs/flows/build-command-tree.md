# Build a command tree

_Step 2 of 7 in the [reading order](../README.md#reading-order)._

System.CommandLine's `Add` and `SetAction` return `void`, so a tree is built statement by statement. The extensions
here return the symbol, so it is one expression.

## Example

A complete `Program.cs` for a small `notes` tool with two verbs, built as one expression. `With` adds arguments,
options and subcommands; `Does` sets the action; `AlsoCalled` adds aliases.

```csharp
using System.CommandLine;
using MasonLab.CommandLine;

var text = new Argument<string>("text") { Description = "The note." };
var top = new Option<int>("--top", "-n") { Description = "How many to show.", DefaultValueFactory = _ => 10 };
var verbose = new Option<bool>("--verbose", "-v") { Description = "Show more.", Recursive = true };

var root = new RootCommand("Keeps short notes.")
    .With(
        verbose,
        new Command("add", "Add a note.")
            .With(text)
            .AlsoCalled("a")
            .Does(r =>
            {
                Console.WriteLine($"Added: {r.GetValue(text)}");
                return ExitCodes.Succeeded;
            }),
        new Command("list", "List notes.")
            .With(top)
            .AlsoCalled("ls")
            .Does(r => Console.WriteLine($"Showing {r.GetValue(top)} notes (verbose: {r.GetValue(verbose)})")),
        new Command("debug-dump", "Internal.").Hidden().Does(_ => Console.WriteLine("dump")));

return root.Run(args);
```

```text
$ notes add "Call the bank"
Added: Call the bank
$ notes ls -n 3 -v
Showing 3 notes (verbose: True)
$ notes --help
...
Commands:
  a, add <text>  Add a note.
  list, ls       List notes.
```

For a bigger tool, make each verb a class that derives from `Command` and calls `With` and `Does` in its constructor:

```csharp
using System.CommandLine;
using MasonLab.CommandLine;

return new RootCommand("Keeps short notes.").With(new AddCommand()).Run(args);

internal sealed class AddCommand : Command
{
    private readonly Argument<string> text = new("text") { Description = "The note." };

    public AddCommand()
        : base("add", "Add a note.")
    {
        this.With(text).AlsoCalled("a").Does(RunAsync);
    }

    private async Task<int> RunAsync(ParseResult result, CancellationToken cancellationToken)
    {
        await File.AppendAllTextAsync("notes.txt", result.GetValue(text) + Environment.NewLine, cancellationToken);
        result.InvocationConfiguration.Output.WriteLine("Added.");
        return ExitCodes.Succeeded;
    }
}
```

## Flow

```mermaid
sequenceDiagram
    autonumber
    participant App as Your code
    participant CE as CommandExtensions
    participant C as Command

    App->>CE: root.With(option, argument, subcommand)
    loop each child, in order
        alt Option
            CE->>C: Add(option)
        else Argument
            CE->>C: Add(argument)
        else Command
            CE->>C: Add(subcommand)
        else null or another symbol type
            CE-->>App: ArgumentException
        end
    end
    CE-->>App: root
    App->>CE: root.Does(action)
    CE->>C: SetAction(action)
    CE-->>App: root
    App->>CE: command.AlsoCalled("ci") / symbol.Hidden()
    CE-->>App: same symbol
```

## The calls

| Call | Effect on System.CommandLine |
| --- | --- |
| `With(children...)` | `Add` for each option, argument or subcommand, in the order given. Arguments are positional in that order. |
| `Does(Action<ParseResult>)` | Synchronous action; exit code 0. |
| `Does(Func<ParseResult, int>)` | Synchronous action that returns the exit code. |
| `Does(Func<ParseResult, CancellationToken, Task>)` | Async action; exit code 0. |
| `Does(Func<ParseResult, CancellationToken, Task<int>>)` | Async action that returns the exit code. |
| `AlsoCalled(aliases...)` | Adds aliases to a command or option. |
| `Hidden()` | Sets `Hidden = true`: left out of help and completions, still parsed. |

## Verbs as classes

```mermaid
flowchart TD
    R["RootCommand('A tiny git.')"] -->|With| V["--verbose (Recursive = true)"]
    R -->|With| CC["CommitCommand : Command"]
    R -->|With| PC["PushCommand : Command"]
    R -->|With| RC["Command('remote')"]
    RC -->|With| RA["RemoteAddCommand"]
    RC -->|With| RR["RemoteRemoveCommand"]
    PC -.->|"constructor: this.With(remote, force)<br/>.AlsoCalled('p').Does(RunAsync)"| PC
```

Each verb is a `Command` subclass that declares its options as fields and builds itself in its constructor. The action
reads values with `result.GetValue(field)`. An option with `Recursive = true` on the root is accepted by every verb.

The [`samples/Notes`](https://github.com/masonlab-one/commandline/tree/main/samples/Notes) tool is a complete example
built this way.

---

<!-- nav -->
- Previous: [Getting started](../getting-started.md)
- [Documentation home](../README.md)
- Next: [Check values](check-values.md)
