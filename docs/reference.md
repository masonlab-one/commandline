# API reference

_Step 6 of 7 in the [reading order](README.md#reading-order)._

Every public type in the package and the behaviour you can rely on. The package adds to System.CommandLine; it does
not replace it, so its own types (`RootCommand`, `Command`, `Option<T>`, `Argument<T>`, `ParseResult`) are used as
they are. For how each piece works step by step, follow the links to the flow pages.

## Building the tree

| Call | On | What it does |
| --- | --- | --- |
| `With(children...)` | any command | Adds subcommands, options and arguments; returns the command. See [Build a command tree](flows/build-command-tree.md). |
| `Does(action)` | any command | Sets the action. Four overloads: sync or async, returning nothing or an exit code. |
| `AlsoCalled(aliases...)` | a command or an option | Adds aliases such as `ls` or `-v`. |
| `Hidden()` | any symbol | Keeps it out of help. |

## Checking values

| Call | On | What it does |
| --- | --- | --- |
| `DefinedNamesOnly()` | enum option or argument | Accepts only names, so `--level 7` is an error. See [Check values](flows/check-values.md). |
| `DefinedValuesOnly()` | enum option or argument | Accepts names or numbers, but only defined ones. |
| `InRange(min, max)` | option or argument | Rejects values outside the range. |
| `Must(rule, error)` | option or argument | Your own rule, with a fixed or computed message. |
| `Separated(separator)` | `Option<string[]>`, `Option<TEnum[]>` | `--tags a,b,c`. On an enum list, `DefinedNamesOnly()` and `DefinedValuesOnly()` check each item. See [Parse lists and pairs](flows/parse-lists-and-pairs.md). |
| `Pairs([separator], [keyComparer])` | `Option<Dictionary<string, string>>` | `--set key=value`, repeatable. |

## Running

| Type or call | What it is |
| --- | --- |
| `Run(args, [options])`, `RunAsync(args, [options], [cancellationToken])` | Parse, report errors, run the action, return the exit code. See [Run a command](flows/run-command.md). |
| `CommandLineRunOptions` | `Output`, `Error`, `MessagePrefix`, `ResponseFiles` (on), `PosixBundling` (on), `UsageExitCode` (2), and `Handle<TException>(exitCode, message)`. |
| `ExitCodes` | `Succeeded` 0, `Failed` 1, `Usage` 2. |
| `CommandLineUsageException` | Throw it from an action for a usage error found after parsing; it exits with the usage code. |

## Requirements

- .NET 10 or .NET 11.
- System.CommandLine 3.0 (installed with the package).

## Behaviour you can rely on

- **One expression per tree.** Every call returns the symbol it was given, so a whole tool reads top down.
- **Errors before actions.** Value checks run while parsing, so bad input is a usage error and no action runs.
- **Fixed exit codes.** 0 done, 1 failed, 2 usage, so scripts can rely on them.
- **Bugs keep their stack trace.** Only exception types you register with `Handle<TException>` become one-line
  messages; anything else is rethrown.
- **Native AOT ready.** No reflection, so a tool publishes as a native binary with no trim warnings.

---

<!-- nav -->
- Previous: [Run a command](flows/run-command.md)
- [Documentation home](README.md)
- Next: [Troubleshooting and FAQ](troubleshooting.md)
