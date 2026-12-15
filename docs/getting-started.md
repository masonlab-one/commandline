# Getting started

_Step 1 of 7 in the [reading order](README.md#reading-order)._

Start here. This page builds one small tool from install to a native binary with fixed exit codes, and links each step
to the page that explains it in depth. Read it top to bottom once; then use the flow pages as reference.

## Requirements

- .NET 10 or .NET 11.
- System.CommandLine 3.0, which the package brings in.

## The journey

```mermaid
flowchart LR
    S1["1. Install"] --> S2["2. Build the command tree"]
    S2 --> S3["3. Check values"]
    S3 --> S4["4. Lists and pairs"]
    S4 --> S5["5. Run it"]
    S5 --> S6["6. Publish native"]
```

## 1. Install

```bash
dotnet add package MasonLab.CommandLine
```

## 2. Build the command tree in one expression

```csharp
var text = new Argument<string>("text");
var mode = new Option<Mode>("--mode", "-m") { DefaultValueFactory = _ => Mode.Encrypt };
var root = new RootCommand("Encrypts or decrypts text.")
    .With(text, mode)
    .Does(r => Cipher.Run(r.GetValue(text)!, r.GetValue(mode)));
```

Details, including verbs as classes: [Build a command tree](flows/build-command-tree.md).

## 3. Refuse bad values before anything runs

```csharp
mode.DefinedValuesOnly();
var rotation = new Option<int>("--rotation", "-r").InRange(1, 25);
```

Details: [Check values](flows/check-values.md).

## 4. Take lists and key=value pairs

```csharp
var formats = new Option<string[]>("--format", "-f").Separated(',');
var roles = new Option<Dictionary<string, string>>("--role", "-r").Pairs();
```

Details: [Parse lists and pairs](flows/parse-lists-and-pairs.md).

## 5. Run it with fixed exit codes

```csharp
return root.Run(args, new CommandLineRunOptions { MessagePrefix = "cipher: " }
    .Handle<CipherException>(ExitCodes.Failed));
```

Parse errors exit 2 with one line each; your expected exceptions exit with the code you chose; bugs keep their stack
trace. Details: [Run a command](flows/run-command.md).

## 6. Publish as a native binary

```bash
dotnet publish -c Release -r linux-x64 -p:PublishAot=true
```

The package has no reflection, so there are no trim or AOT warnings. The
[`samples/Notes`](https://github.com/masonlab-one/commandline/tree/main/samples/Notes) tool is a complete example
published this way.

## Where to go next

- Every public type in one place: [API reference](reference.md).

---

<!-- nav -->
- [Documentation home](README.md)
- Next: [Build a command tree](flows/build-command-tree.md)
