using System.CommandLine;
using MasonLab.CommandLine;

namespace Notes;

/// <summary>The whole command tree in one expression; each verb is its own class.</summary>
internal static class NotesCli
{
    /// <summary>Recursive, so every verb accepts it: <c>notes add --file work.txt "..."</c>.</summary>
    public static readonly Option<string> File = new("--file")
    {
        Description = "The notes file.",
        DefaultValueFactory = _ => "notes.txt",
        Recursive = true,
    };

    public static RootCommand Create() =>
        new RootCommand("Keep short notes in a text file.")
            .With(File, new AddCommand(), new ListCommand(), new RemoveCommand());
}
