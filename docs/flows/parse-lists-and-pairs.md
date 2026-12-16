# Parse lists and pairs

_Step 4 of 7 in the [reading order](../README.md#reading-order)._

`Separated` and `Pairs` set the option's `CustomParser`, so the value is built from all its tokens at once.

## Example

A `generate` command that takes a list of formats (comma-separated or repeated, checked against an enum) and
`key=value` pairs.

```csharp
using System.CommandLine;
using MasonLab.CommandLine;

var formats = new Option<Format[]>("--format", "-f") { Description = "Output formats.", Required = true }
    .Separated(',')       // names in any case; an undeclared name is a parse error
    .DefinedNamesOnly();  // and no numbers: "-f css,2" is refused

var tags = new Option<string[]>("--tag", "-t") { Description = "Free-form tags." }
    .Separated(';');

var roles = new Option<Dictionary<string, string>>("--role", "-r") { Description = "role=token pairs." }
    .Pairs(); // '=' separator, keys compared ordinally; pass StringComparer.OrdinalIgnoreCase to relax

var root = new RootCommand("Generates theme files.")
    .With(formats, tags, roles)
    .Does(r =>
    {
        Console.WriteLine("Formats: " + string.Join(", ", r.GetValue(formats)!));
        Console.WriteLine("Tags: " + string.Join(", ", r.GetValue(tags) ?? []));
        foreach (var (role, token) in r.GetValue(roles) ?? [])
        {
            Console.WriteLine($"  {role} -> {token}");
        }
    });

return root.Run(args);

internal enum Format
{
    Css,
    Scss,
    Tailwind,
    Dart,
}
```

```text
$ gen -f css,dart -f Tailwind -t "a;b" -r primary=blue.600 -r danger=red.600
Formats: Css, Dart, Tailwind
Tags: a, b
  primary -> blue.600
  danger -> red.600
$ gen -f css,pdf
'pdf' is not a value of --format. Use one of: Css, Scss, Tailwind, Dart.
Run 'gen --help' for usage.
$ gen -f css,2
--format takes a name, not a number; got '2'. Use one of: Css, Scss, Tailwind, Dart.
Run 'gen --help' for usage.
$ gen -f css -r primary
--role takes key=value; got 'primary'.
Run 'gen --help' for usage.
```

## Separated lists

```mermaid
flowchart TD
    T["tokens: 'css,scss' and 'json'<br/>(from -f css,scss -f json)"] --> S["split each on the separator,<br/>drop empty entries, trim"]
    S --> K{"Option type"}
    K -->|"string[]"| A(["css, scss, json"])
    K -->|"TEnum[]"| E{"each item: declared enum value?"}
    E -->|yes| N{"DefinedNamesOnly and<br/>the item is a number?"}
    N -->|no| A2(["values in order"])
    N -->|yes| ER2(["'-f takes a name, not a number; got ...'"])
    E -->|no| ER(["parse error per bad item"])
```

- Repeat the option, or separate values in one token, or both.
- Add `AllowMultipleArgumentsPerToken = true` to also accept `-f css scss`.
- Enum lists use the same check as [`DefinedValuesOnly`](check-values.md): names in any case or declared numbers;
  undeclared values are errors.
- Add [`DefinedNamesOnly()`](check-values.md) (or `DefinedValuesOnly()`) to an enum list to refuse numbers too. The check
  reads each item, not the whole token, so `-f css,dart` is two values. The order of the calls does not matter.

## Pairs

```mermaid
sequenceDiagram
    participant P as Parser
    participant LV as Pairs parser
    participant D as Dictionary

    P->>LV: tokens "primary=color.blue", "danger=color.red"
    loop each token
        LV->>LV: split at the first separator ('=')
        alt no key, or nothing after the separator
            LV->>P: AddError("-r takes key=value, got '...'")
        else ok
            LV->>D: dict[key.Trim()] = value.Trim()
        end
    end
    LV-->>P: dictionary
```

`Pairs(separator = '=', keyComparer = Ordinal)` also sets:

- `Arity` to one or more.
- `HelpName` to `key=value` if you did not set one.
- A default of an empty dictionary, so `GetValue` never returns null.

The value may contain the separator and commas (only the first `=` splits). A repeated key keeps its last value. Pass
`StringComparer.OrdinalIgnoreCase` for case-insensitive keys.

---

<!-- nav -->
- Previous: [Check values](check-values.md)
- [Documentation home](../README.md)
- Next: [Run a command](run-command.md)
