using System.CommandLine;
using MasonLab.CommandLine;

namespace Notes;

/// <summary><c>notes add "text" [--priority high] [--tag a,b]</c>.</summary>
internal sealed class AddCommand : Command
{
    private readonly Argument<string> text = new("text") { Description = "The note." };

    private readonly Option<Priority> priority = new Option<Priority>("--priority", "-p")
    {
        Description = "How important the note is.",
        DefaultValueFactory = _ => Priority.Normal,
    }.DefinedNamesOnly();

    private readonly Option<string[]> tags = new Option<string[]>("--tag", "-t")
    {
        Description = "Tags, comma-separated or repeated.",
    }.Separated(',');

    public AddCommand()
        : base("add", "Add a note.")
    {
        this.With(text, priority, tags).AlsoCalled("a").Does(RunAsync);
    }

    private async Task<int> RunAsync(ParseResult result, CancellationToken cancellationToken)
    {
        var note = new Note(result.GetValue(text)!.Trim(), result.GetValue(priority), result.GetValue(tags) ?? []);
        if (note.Text.Length == 0)
        {
            throw new CommandLineUsageException("A note needs some text.");
        }
        await NoteFile.AppendAsync(result.GetValue(NotesCli.File)!, note, cancellationToken);
        result.InvocationConfiguration.Output.WriteLine($"Added: {note.Text}");
        return ExitCodes.Succeeded;
    }
}
