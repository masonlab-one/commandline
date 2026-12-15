# Architecture

_Step 6 of 7 in the [reading order](README.md#reading-order)._

The package is a single project with no folders. It never replaces System.CommandLine; it only sets properties and
validators that System.CommandLine already has, and wraps `Parse` and `Invoke`. No reflection, so it is trim- and
AOT-safe.

```mermaid
flowchart LR
    subgraph Build["Building (your code)"]
        CE["CommandExtensions<br/>With, Does, AlsoCalled, Hidden"]
        OE["OptionExtensions<br/>AlsoCalled"]
        VC["ValueChecks<br/>DefinedValuesOnly, DefinedNamesOnly,<br/>Must, InRange"]
        LV["ListValues<br/>Separated, Pairs"]
    end
    subgraph SCL["System.CommandLine"]
        CMD["Command / Option / Argument"]
        VAL["Validators"]
        CP["CustomParser"]
        PR["ParseResult"]
    end
    subgraph Run["Running"]
        CLR["CommandLineRun<br/>Run, RunAsync"]
        OPT["CommandLineRunOptions"]
        EX["ExitCodes"]
        UE["CommandLineUsageException"]
    end

    CE --> CMD
    VC -->|adds| VAL
    LV -->|sets| CP
    CLR -->|Parse| PR
    CLR --> OPT
    OPT --> EX
    OPT --> UE
    PR -->|Invoke| CMD
```

## Types

| Type | Role |
| --- | --- |
| `CommandExtensions` | Fluent `With` (children), `Does` (action, four overloads), `AlsoCalled` (aliases), `Hidden`. |
| `OptionExtensions` | `AlsoCalled` for options (adds aliases such as `-v`). |
| `ValueChecks` | Validators for enums, custom rules and ranges. |
| `ListValues` | Custom parsers for separated lists and `key=value` pairs. |
| `CommandLineRun` | `Run` and `RunAsync`: parse, report, invoke, map exceptions to exit codes. |
| `CommandLineRunOptions` | Output and error writers, message prefix, response files, POSIX bundling, usage exit code, exception handlers. |
| `ExitCodes` | `Succeeded` 0, `Failed` 1, `Usage` 2. |
| `CommandLineUsageException` | Thrown by an action to report a usage error found after parsing. |

## Design rules

- **One expression per tree.** Every builder returns the symbol it was given, so a whole command tree reads top down.
- **Errors before actions.** Value checks are validators, so bad input is a parse error and no action runs.
- **Fixed exit codes.** 0 done, 1 failed, 2 usage, so scripts can rely on them.
- **Bugs keep their stack trace.** Only registered exception types are turned into one-line messages.

---

<!-- nav -->
- Previous: [Run a command](flows/run-command.md)
- [Documentation home](README.md)
- Next: [Release a version](flows/release.md)
