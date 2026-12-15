# Build a command tree

_Step 2 of 7 in the [reading order](../README.md#reading-order)._

System.CommandLine's `Add` and `SetAction` return `void`, so a tree is built statement by statement. The extensions
here return the symbol, so it is one expression.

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
