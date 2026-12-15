# Parse lists and pairs

_Step 4 of 7 in the [reading order](../README.md#reading-order)._

`Separated` and `Pairs` set the option's `CustomParser`, so the value is built from all its tokens at once.

## Separated lists

```mermaid
flowchart TD
    T["tokens: 'css,scss' and 'json'<br/>(from -f css,scss -f json)"] --> S["split each on the separator,<br/>drop empty entries, trim"]
    S --> K{"Option type"}
    K -->|"string[]"| A(["css, scss, json"])
    K -->|"TEnum[]"| E{"each item: declared enum value?"}
    E -->|yes| A2(["values in order"])
    E -->|no| ER(["parse error per bad item"])
```

- Repeat the option, or separate values in one token, or both.
- Add `AllowMultipleArgumentsPerToken = true` to also accept `-f css scss`.
- Enum lists use the same check as [`DefinedValuesOnly`](check-values.md): names in any case or declared numbers;
  undeclared values are errors.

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
