# Contributing

Thanks for helping. A few rules keep the package small and dependable:

1. **Small on purpose.** The package fills gaps in System.CommandLine; it doesn't wrap or replace it. Open an issue
   before adding a feature, and check whether System.CommandLine already does it.
2. **No reflection, no new dependencies.** Everything must stay trim- and AOT-safe; the only dependency is
   System.CommandLine.
3. **Tests first.** Every behaviour change comes with a test in `tests/`, run on every target framework. Error messages
   are part of the behaviour: tests pin their exact text.
4. **Public API.** The public surface is tracked in `src/MasonLab.CommandLine/PublicAPI.Shipped.txt` and
   `PublicAPI.Unshipped.txt`. A build fails if you add, change or remove a public member without updating them (run
   `dotnet format analyzers src/MasonLab.CommandLine --diagnostics RS0016` to add new entries). Removing or changing a
   shipped entry is a breaking change.
5. **Changelog.** Add a line under `[Unreleased]` in `CHANGELOG.md`.
6. **Link the issue.** Write `For #16` on its own line in the pull request, not `Fixes #16`: an issue closes when the
   release with its fix is published, not at merge.

No contributor licence agreement is needed: contributions are accepted under the project's MIT OR Apache-2.0 licence.

## Reporting security issues

See [SECURITY.md](SECURITY.md). Please don't open a public issue.

## Build and test

You need the .NET 11 SDK (it builds the .NET 10 target too).

```sh
dotnet test
dotnet publish samples/Notes -c Release -f net10.0 -r linux-x64 -p:PublishAot=true
```

The build treats warnings as errors, and `dotnet format --verify-no-changes` must be clean.

## Releasing (maintainers)

The full release flow, with the checks each step runs, is in [RELEASING.md](https://github.com/masonlab-one/commandline/blob/main/RELEASING.md).

1. Move every line from `PublicAPI.Unshipped.txt` into `PublicAPI.Shipped.txt` (keep the `#nullable enable` header in
   both). Previews before 1.0.0 may keep them unshipped.
2. Rename `[Unreleased]` in `CHANGELOG.md` to the new version and date, and add a fresh `[Unreleased]` section.
3. Merge to `main`, then create a release with a tag `vX.Y.Z` on `main`. The `release` workflow tests and packs,
   then publishes to nuget.org after the `nuget` environment approval.
