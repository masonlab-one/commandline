# Run a command

_Step 5 of 7 in the [reading order](../README.md#reading-order)._

`command.Run(args, options)` and `command.RunAsync(args, options, cancellationToken)` parse, report errors, invoke the
action and return an exit code. They print every problem as one prefixed line, never a stack trace for expected
failures.

## Example

A tool that maps its own exceptions to exit codes, keeps output testable and supports Ctrl+C.

```csharp
using System.CommandLine;
using MasonLab.CommandLine;

var path = new Argument<string>("path") { Description = "File to import." };

var root = new RootCommand("Imports a price list.")
    .With(path)
    .Does(async (r, cancellationToken) =>
    {
        var file = r.GetValue(path)!;
        if (!File.Exists(file))
        {
            throw new ImportException($"{file} does not exist.");           // expected: one line, exit 1
        }
        if (Path.GetExtension(file) != ".csv")
        {
            throw new CommandLineUsageException("Only .csv files can be imported."); // usage: exit 2
        }
        var lines = await File.ReadAllLinesAsync(file, cancellationToken);  // Ctrl+C cancels this token
        r.InvocationConfiguration.Output.WriteLine($"Imported {lines.Length} rows.");
        return ExitCodes.Succeeded;
    });

var options = new CommandLineRunOptions
{
    MessagePrefix = "import: ",
    PosixBundling = true,  // -abc = -a -b -c
    ResponseFiles = true,  // @args.rsp expands to the file's arguments
}
    .Handle<ImportException>(ExitCodes.Failed)
    .Handle<UnauthorizedAccessException>(3, ex => "No permission to read the file.");

return await root.RunAsync(args, options);

internal sealed class ImportException(string message) : Exception(message);
```

```text
$ import prices.csv
Imported 2 rows.                              # exit 0
$ import missing.csv
import: missing.csv does not exist.           # exit 1, no stack trace
$ import prices.txt
import: Only .csv files can be imported.      # exit 2
$ import
import: Required argument 'path' missing for command: 'import'.
import: Run 'import --help' for usage.        # exit 2
```

In a test, pass writers instead of the console:

```csharp
using System.CommandLine;
using MasonLab.CommandLine;

var output = new StringWriter();
var error = new StringWriter();
var root = new RootCommand().With(new Option<int>("--count").InRange(1, 5));

int code = root.Run(["--count", "9"], new CommandLineRunOptions { Output = output, Error = error });

Console.WriteLine(code);            // 2
Console.Write(error.ToString());    // --count must be from 1 to 5; got 9.  (then a "Run ... --help" line)
```

## Flow

```mermaid
sequenceDiagram
    autonumber
    participant Main as Program.Main
    participant Run as CommandLineRun
    participant SCL as System.CommandLine
    participant Act as Your action
    participant Err as Error writer

    Main->>Run: Run(args, options)
    Run->>SCL: Parse(args, POSIX bundling, response files on/off)
    SCL-->>Run: ParseResult
    alt errors and the action is the parse-error action
        loop each error
            Run->>Err: prefix + message
        end
        Run->>Err: prefix + "Run '<tool> <verb> --help' for usage."
        Run-->>Main: UsageExitCode (2)
    else no errors, or --help / --version
        Run->>SCL: Invoke (default exception handler off)
        SCL->>Act: action(parseResult)
        alt returns
            Act-->>Main: its exit code, or 0
        else throws CommandLineUsageException
            Run->>Err: prefix + message
            Run-->>Main: UsageExitCode (2)
        else throws a type registered with Handle
            Run->>Err: prefix + message (or your message)
            Run-->>Main: the registered exit code
        else throws anything else
            Run-->>Main: rethrown with its stack trace
        end
    end
```

## Details

- **Help and version win.** If `--help` or `--version` appears, System.CommandLine picks their action even when other
  arguments are wrong, so the error branch is skipped.
- **Command path in the hint.** The usage hint names the command that failed, such as `notes add --help`, by walking
  up from the parsed command to the root.
- **Multi-line messages** are written as one prefixed line, then each further line indented under it.
- **Handlers are checked in the order added.** `CommandLineUsageException` is always checked first.
- **Cancellation.** `RunAsync` passes the token to the action. System.CommandLine also cancels it on Ctrl+C.

## Options

| `CommandLineRunOptions` | Default | Effect |
| --- | --- | --- |
| `Output` | console | Where help and the action's output go. Use a `StringWriter` in tests. |
| `Error` | console | Where errors go. |
| `MessagePrefix` | empty | Put before every error line, such as `"notes: "`. |
| `ResponseFiles` | `true` | `@file` arguments are replaced by the file's contents. Turn off when values may start with `@`. |
| `PosixBundling` | `true` | `-abc` means `-a -b -c`. |
| `UsageExitCode` | `2` | Exit code for parse and usage errors. |
| `Handle<TException>(exitCode = 1, message = null)` | none | Registers an expected exception type. Chainable. |

## Exit codes

| Code | Meaning |
| --- | --- |
| `0` (`ExitCodes.Succeeded`) | The action ran and returned nothing, or returned 0. |
| `1` (`ExitCodes.Failed`) | Default for `Handle<TException>`. |
| `2` (`ExitCodes.Usage`) | Parse error or `CommandLineUsageException`. |
| other | Whatever your action returns, or a code you registered. |

---

<!-- nav -->
- Previous: [Parse lists and pairs](parse-lists-and-pairs.md)
- [Documentation home](../README.md)
- Next: [API reference](../reference.md)
