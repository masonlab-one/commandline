# MasonLab.CommandLine documentation

How the package works, from first install to every flow inside it. New here? Go to
[Getting started](getting-started.md). The project [README](https://github.com/masonlab-one/commandline#readme)
has the short pitch and quick reference.

## Reading order

New to the package? Read [Getting started](getting-started.md) first. It walks the whole journey and links each
step to its flow page; every page ends with links to the previous and next page in this order.

| Step | Page | What it covers |
| --- | --- | --- |
| 1 | [Getting started](getting-started.md) | Start here: install to first end-to-end use, one step at a time, with links to each flow. |
| 2 | [Build a command tree](flows/build-command-tree.md) | `With`, `Does`, `AlsoCalled`, `Hidden`, and verbs as classes. |
| 3 | [Check values](flows/check-values.md) | `DefinedValuesOnly`, `DefinedNamesOnly`, `Must`, `InRange`: when they run and what they report. |
| 4 | [Parse lists and pairs](flows/parse-lists-and-pairs.md) | `Separated` and `Pairs`. |
| 5 | [Run a command](flows/run-command.md) | `Run` and `RunAsync`: parsing, errors, exceptions and exit codes. |
| 6 | [Architecture](architecture.md) | The types and where they hook into System.CommandLine. |
| 7 | [Release a version](flows/release.md) | How a tag on `main` becomes a package on nuget.org. |

How the package works, from first install to every flow inside it. New here? Go to
[Getting started](getting-started.md). The project [README](https://github.com/masonlab-one/commandline#readme)
has the short pitch and quick reference.

- **Symbol:** an option, argument or command (System.CommandLine's base type).
- **Parse error:** anything System.CommandLine or a validator reports before the action runs.
- **Usage error:** a parse error, or a `CommandLineUsageException` thrown by an action. Both exit with code 2.
- **Expected exception:** an exception type registered with `Handle<TException>`. It prints one line instead of a
  stack trace.
