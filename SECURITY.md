# Security policy

## Supported versions

Only the latest released version on nuget.org gets security fixes. Before 1.0.0, that is the latest 0.x release.

## Reporting a vulnerability

Please **don't** open a public issue. Report it privately through GitHub's
[private vulnerability reporting](https://github.com/masonlab-one/commandline/security/advisories/new).

Include what you found, how to reproduce it, and which version it affects. We aim to reply within 5 working days and to
agree a disclosure date with you.

## Scope

In scope: the `MasonLab.CommandLine` package in this repository. Bugs in System.CommandLine itself belong to
[dotnet/command-line-api](https://github.com/dotnet/command-line-api).

## Response files

System.CommandLine reads an argument starting with `@` as a file of more arguments. If your tool is run with arguments
from someone else (a CI input, a web form), set `ResponseFiles = false` so those arguments can't read local files.
