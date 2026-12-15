# Run a command

_Step 5 of 7 in the [reading order](../README.md#reading-order)._

`command.Run(args, options)` and `command.RunAsync(args, options, cancellationToken)` parse, report errors, invoke the
action and return an exit code. They print every problem as one prefixed line, never a stack trace for expected
failures.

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
- Next: [Architecture](../architecture.md)
