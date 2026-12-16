<p align="center"><img src="https://raw.githubusercontent.com/masonlab-one/commandline/main/assets/logo.png" alt="MasonLab" width="96"></p>

# MasonLab.CommandLine

[![CI](https://github.com/masonlab-one/commandline/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/masonlab-one/commandline/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/vpre/MasonLab.CommandLine?label=NuGet)](https://www.nuget.org/packages/MasonLab.CommandLine)
[![.NET](https://img.shields.io/badge/.NET-10.0%20%7C%2011.0-512BD4)](https://dotnet.microsoft.com/)
[![License: MIT OR Apache-2.0](https://img.shields.io/badge/license-MIT%20OR%20Apache--2.0-blue)](https://github.com/masonlab-one/commandline#licence)
[![Docs](https://img.shields.io/badge/docs-docs.masonlab.one-2563EB)](https://docs.masonlab.one/packages/commandline/)

Small helpers for [System.CommandLine](https://github.com/dotnet/command-line-api) 3, the parser that keeps working
under Native AOT. It adds the few things every tool ends up writing by hand:

- **Fluent building.** `Add` and `SetAction` return nothing, so `With(...)` and `Does(...)` return the command and a
  whole command tree is one expression.
- **Enum options that mean it.** System.CommandLine accepts `--type 9` for an enum with two members.
  `DefinedValuesOnly()` refuses undeclared values; `DefinedNamesOnly()` refuses numbers altogether.
- **Lists and pairs.** `-f css,scss -f json` and `-r primary=color.blue -r danger=color.red`.
- **Value rules.** `Must(...)` and `InRange(...)` report bad values as parse errors, before anything runs.
- **One way to run.** `Run`/`RunAsync` give fixed exit codes (0 done, 1 failed, 2 usage), print parse errors and
  expected exceptions as one prefixed line each instead of a stack trace, and can turn off `@response` files for tools
  whose values may start with `@`.

No reflection: everything is trim- and AOT-safe, and the only dependency is System.CommandLine.

## Install

```sh
dotnet add package MasonLab.CommandLine
```

## A whole tool

```csharp
using System.CommandLine;
using MasonLab.CommandLine;

var text = new Argument<string>("text") { Description = "The text to encrypt or decrypt." };
var mode = new Option<Mode>("--mode", "-m") { Description = "Encrypt or Decrypt.", DefaultValueFactory = _ => Mode.Encrypt }
    .DefinedValuesOnly();
var rotation = new Option<int>("--rotation", "-r") { DefaultValueFactory = _ => 1 }.InRange(1, 25);

var root = new RootCommand("Encrypts or decrypts text.")
    .With(text, mode, rotation)
    .Does(r => Cipher.Run(r.GetValue(text)!, r.GetValue(mode), r.GetValue(rotation)));

return root.Run(args, new CommandLineRunOptions { MessagePrefix = "cipher: ", ResponseFiles = false }
    .Handle<CipherException>(ExitCodes.Failed));

enum Mode { Encrypt = 1, Decrypt = 2 }
```

```text
$ cipher hello -m 9
cipher: '9' is not a value of --mode. Use one of: Encrypt, Decrypt.
cipher: Run 'cipher --help' for usage.
$ echo $?
2
```

## Verbs

Each verb can be its own class: a `Command` that builds itself in its constructor. Nest commands for `tool remote add`.

```csharp
internal sealed class PushCommand : Command
{
    private readonly Argument<string> remote = new("remote") { DefaultValueFactory = _ => "origin" };
    private readonly Option<bool> force = new("--force", "-f");

    public PushCommand()
        : base("push", "Upload commits.")
    {
        this.With(remote, force).AlsoCalled("p").Does(RunAsync);
    }

    private async Task<int> RunAsync(ParseResult result, CancellationToken cancellationToken)
    {
        await Git.PushAsync(result.GetValue(remote)!, result.GetValue(force), cancellationToken);
        return ExitCodes.Succeeded;
    }
}

var root = new RootCommand("A tiny git.").With(
    verbose,                                   // Recursive = true: every verb accepts it
    new CommitCommand(),
    new PushCommand(),
    new Command("remote", "Manage remotes.").With(new RemoteAddCommand(), new RemoteRemoveCommand()));

return await root.RunAsync(args);
```

[`samples/Notes`](https://github.com/masonlab-one/commandline/tree/main/samples/Notes) is a complete tool built this
way; CI publishes it with Native AOT.

## Reference

### Building commands

| Call | Does |
| --- | --- |
| `command.With(a, b, c)` | Adds options, arguments and subcommands, in order. |
| `command.Does(r => ...)` | Sets the action. Overloads for `void`, `int` (exit code), and async with a `CancellationToken`, returning `Task` or `Task<int>`. |
| `command.AlsoCalled("ci")`, `option.AlsoCalled("-v")` | Adds aliases. |
| `symbol.Hidden()` | Leaves it out of help and completions; it still parses. |

### Checking values

| Call | Does |
| --- | --- |
| `.DefinedValuesOnly()` | Enum options and arguments (plain, nullable, arrays): refuses undeclared numbers and, unless the enum is `[Flags]`, two values in one (`Monday,Tuesday` would otherwise become `Wednesday`). Names match in any case. |
| `.DefinedNamesOnly()` | The same, and refuses numbers too, so renumbering the enum can't change what a script means. |
| `.Must(v => ..., "message")` | Any rule; the message can be built from the value. Defaults are not checked. |
| `.InRange(min, max)` | Both ends included; works for anything `IComparable<T>`. |

### Lists and pairs

| Call | Gives |
| --- | --- |
| `new Option<string[]>("-f").Separated(',')` | `-f a,b -f c` is `a`, `b`, `c`. Add `AllowMultipleArgumentsPerToken = true` to also take `-f a b`. |
| `new Option<Format[]>("-f").Separated(',')` | The same for enums, with undeclared values refused. Add `.DefinedNamesOnly()` to refuse numbers too; it checks each item. |
| `new Option<Dictionary<string, string>>("-r").Pairs()` | `-r primary=color.blue -r danger=color.red`. The value may contain `=` and commas; a repeated key keeps its last value. |

### Running

`root.Run(args, options)` and `root.RunAsync(args, options, cancellationToken)` return the exit code:

| Exit code | When |
| --- | --- |
| What the action returns, or `0` | The action ran. |
| `2` (`UsageExitCode`) | A parse error, or the action threw `CommandLineUsageException`. Each error is written with the prefix, then `Run '<tool> <verb> --help' for usage.` |
| Your code | The action threw an exception registered with `Handle<TException>(exitCode)`: its message (or yours) is written as one line. |

`--help` and `--version` still work when other arguments are wrong. Exceptions with no handler are rethrown, so bugs
keep their stack trace.

| `CommandLineRunOptions` | Default |
| --- | --- |
| `Output`, `Error` | The console. Pass a `StringWriter` in tests. |
| `MessagePrefix` | Empty. For example `"mytool: "`. |
| `ResponseFiles` | `true`: an argument `@file` is replaced by the file's arguments. Set `false` when values may start with `@`. |
| `PosixBundling` | `true`: `-abc` means `-a -b -c`. |
| `UsageExitCode` | `2`. |

## Native AOT

The library has `IsAotCompatible` set, and Native AOT builds on .NET 10 and 11 report no trim or AOT warnings.

## Licence

Licensed under either of [MIT](https://github.com/masonlab-one/commandline/blob/main/LICENSE-MIT) or
[Apache-2.0](https://github.com/masonlab-one/commandline/blob/main/LICENSE-APACHE), at your option.
