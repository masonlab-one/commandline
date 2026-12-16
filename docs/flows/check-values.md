# Check values

_Step 3 of 7 in the [reading order](../README.md#reading-order)._

The checks are System.CommandLine validators. They run during parsing, after a token has been converted, and add parse
errors. If any error is added, no action runs and [Run](run-command.md) exits with the usage code.

## Example

Every kind of check on one command. A bad value is a parse error: nothing runs and the tool exits with 2.

```csharp
using System.CommandLine;
using MasonLab.CommandLine;

var mode = new Option<Mode>("--mode", "-m") { DefaultValueFactory = _ => Mode.Encrypt }
    .DefinedNamesOnly();                                   // refuses "--mode 7", which the enum parser would accept

var rotation = new Option<int>("--rotation", "-r") { DefaultValueFactory = _ => 13 }
    .InRange(1, 25);

var output = new Option<string>("--output", "-o")
    .Must(path => !Directory.Exists(path), path => $"'{path}' is a folder; give a file name.");

var text = new Argument<string>("text")
    .Must(t => !string.IsNullOrWhiteSpace(t), "Text can't be empty.");

var root = new RootCommand("Encrypts or decrypts text.")
    .With(text, mode, rotation, output)
    .Does(r => Console.WriteLine($"{r.GetValue(mode)} with rotation {r.GetValue(rotation)}: {r.GetValue(text)}"));

return root.Run(args, new CommandLineRunOptions { MessagePrefix = "cipher: " });

internal enum Mode
{
    Encrypt,
    Decrypt,
}
```

```text
$ cipher --mode 7 hello
cipher: --mode takes a name, not a number; got '7'. Use one of: Encrypt, Decrypt.
cipher: Run 'cipher --help' for usage.
$ cipher -r 40 "  "
cipher: --rotation must be from 1 to 25; got 40.
cipher: Text can't be empty.
cipher: Run 'cipher --help' for usage.
$ cipher -m decrypt -r 3 hello
Decrypt with rotation 3: hello
```

## When checks run

```mermaid
sequenceDiagram
    autonumber
    participant P as Parser
    participant Conv as Type conversion
    participant V as Validators (ValueChecks)
    participant R as ParseResult

    P->>Conv: token "9" for Option<Mode>
    Conv-->>P: (Mode)9, or a conversion error
    P->>V: run validators for each symbol that appeared
    V->>V: check tokens and value
    alt problem
        V->>R: AddError(message)
    end
    R-->>P: Errors
```

Validators run only for symbols that were given. A default value (from `DefaultValueFactory`) is not checked by `Must`
or `InRange`, so a default may sit outside a rule on purpose.

## Enum checks

System.CommandLine converts with `Enum.TryParse`, which accepts any number (`--mode 9` on a two-member enum) and ORs
comma-separated names (`Monday,Tuesday` becomes `Wednesday`). The enum checks refuse those.

```mermaid
flowchart TD
    T["token text"] --> P{"Enum.TryParse, any case"}
    P -->|fails| CE(["already a conversion error;<br/>not reported twice"])
    P -->|ok| C{"contains ',' and<br/>enum is not [Flags]?"}
    C -->|yes| E1(["'--x takes one value; got ...'"])
    C -->|no| N{"DefinedNamesOnly and<br/>any part is a number?"}
    N -->|yes| E2(["'--x takes a name, not a number; got ...'"])
    N -->|no| D{"declared?<br/>(for [Flags]: every bit belongs<br/>to a declared member)"}
    D -->|no| E3(["''9' is not a value of --x. Use one of: ...'"])
    D -->|yes| OK([valid])
```

| Call | Numbers | Undeclared values | Several names in one token |
| --- | --- | --- | --- |
| none (plain System.CommandLine) | accepted | accepted | ORed together |
| `DefinedValuesOnly()` | accepted if declared | refused | refused unless `[Flags]` |
| `DefinedNamesOnly()` | refused | refused | refused unless `[Flags]` |

Both work on `Option<T>`, `Option<T?>`, `Option<T[]>`, `Argument<T>`, `Argument<T?>` and `Argument<T[]>`. Every message
lists the enum's names. Arguments are shown as `<name>`.

On an enum list made [`Separated`](parse-lists-and-pairs.md), the checks read each item instead of the whole token,
so `-f css,dart` is two names, not "several names in one token". A number among the items is refused by
`DefinedNamesOnly()`; an undeclared item is reported once, by the list parser.

## Custom rules and ranges

```mermaid
flowchart TD
    A["Must(rule, error) / InRange(min, max)"] --> I{"value given on the<br/>command line?"}
    I -->|no, default| SKIP([not checked])
    I -->|yes| G{"value converts?"}
    G -->|no| SKIP2(["conversion error already reported"])
    G -->|yes| R{"rule(value)"}
    R -->|true| OK([valid])
    R -->|false| E(["AddError(error(value))"])
```

- `Must(rule, "message")` or `Must(rule, value => $"...")`: any rule; the message can use the value.
- `InRange(min, max)`: both ends included, for any `IComparable<T>`. Message: `--rotation must be from 1 to 25; got 30.`

---

<!-- nav -->
- Previous: [Build a command tree](build-command-tree.md)
- [Documentation home](../README.md)
- Next: [Parse lists and pairs](parse-lists-and-pairs.md)
