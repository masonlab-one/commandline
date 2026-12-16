# Changelog

All notable changes to this project are recorded here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and versions follow
[Semantic Versioning](https://semver.org/spec/v2.0.0.html). From 1.0.0 on, a breaking change to the public API (tracked
in `PublicAPI.*.txt`) needs a new major version.

## [Unreleased]

### Fixed
- An enum-list option made `Separated` refused every list (`-f css,dart`) once `DefinedNamesOnly` or
  `DefinedValuesOnly` was also applied: the check read the whole token as one value. It now checks each item, in
  either call order, and `DefinedNamesOnly` refuses numbers item by item.

### Changed
- A new test checks that every source file holds one type, named like the file.

### Removed
- **Breaking:** .NET 8 is no longer a target, since its support ended on 10 November 2026. The package now targets .NET 10 and 11.

## [0.1.0] - 2026-12-15

### Added
- `With` and `Does` to build System.CommandLine 3 commands fluently; `AlsoCalled` and `Hidden`.
- `DefinedValuesOnly` and `DefinedNamesOnly` for enum options and arguments (plain, nullable and arrays).
- `Must` and `InRange` value rules.
- `Separated` for comma-separated string and enum lists, and `Pairs` for `key=value` options.
- `Run` and `RunAsync` with fixed exit codes (`ExitCodes`), prefixed one-line errors, exception-to-exit-code handlers,
  `CommandLineUsageException`, and switches for response files and POSIX bundling.
- A sample tool (`samples/Notes`) with one class per verb, published with Native AOT in CI.
- Targets net8.0, net10.0 and net11.0; trim- and AOT-safe. Public API tracking (PublicApiAnalyzers), XML docs on every
  public member, Source Link, symbol packages (`.snupkg`), deterministic CI builds, package README and icon.

[Unreleased]: https://github.com/masonlab-one/commandline/compare/v0.1.0...HEAD
[0.1.0]: https://github.com/masonlab-one/commandline/releases/tag/v0.1.0
