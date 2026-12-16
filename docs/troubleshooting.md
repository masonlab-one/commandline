# Troubleshooting and FAQ

_Step 7 of 7 in the [reading order](README.md#reading-order)._

Answers to the problems people hit first. Each links to the page with the full detail.

## My tool prints a stack trace instead of a message

Only exception types registered with `Handle<TException>()` are turned into one-line messages. Register the types your
code throws on purpose:

```csharp
root.Run(args, new CommandLineRunOptions().Handle<FileNotFoundException>(ExitCodes.Failed));
```

Anything else is a bug and keeps its stack trace on purpose. See [Run a command](flows/run-command.md).

## A value that starts with `@` is read as a file

System.CommandLine treats `@name` as a response file. Set `ResponseFiles = false` in `CommandLineRunOptions` when values
such as handles or passwords may start with `@`.

## `-abc` is split into `-a -b -c`

That is POSIX bundling, on by default. Set `PosixBundling = false` if your tool uses one dash with a multi-letter
name, such as `-abc`.

## An enum option accepts `7`

Plain System.CommandLine parses any number into an enum. Add `DefinedNamesOnly()` (names only) or `DefinedValuesOnly()`
(defined names or numbers). See [Check values](flows/check-values.md).

## `-f css,dart` says "takes one value"

That was a bug in 0.1.0 when an enum list used both `Separated(',')` and `DefinedNamesOnly()` or
`DefinedValuesOnly()`: the check read `css,dart` as one value. It is fixed in the next release, where the checks read
each item. On 0.1.0, leave the check off a `Separated` list (the list parser already refuses undeclared names) or
repeat the option instead (`-f css -f dart`).

## How do I report a usage error found after parsing?

Throw `CommandLineUsageException` from the action. `Run` writes the message with your prefix and returns `2`.

## The exit code is always 0

`Does(...)` with an action that returns nothing exits 0 when it finishes. Return an `int` (or `Task<int>`) from the
action to choose the code, or throw a registered exception.

## Does Ctrl+C stop an async action?

Yes. `RunAsync` passes a cancellation token to the action, and System.CommandLine cancels it on Ctrl+C. Pass the token
on to the calls your action makes.

---

<!-- nav -->
- Previous: [API reference](reference.md)
- [Documentation home](README.md)
