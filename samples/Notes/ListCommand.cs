using System.CommandLine;
using MasonLab.CommandLine;

namespace Notes;

/// <summary><c>notes list [--min-priority high] [--tag a] [--top 5]</c>.</summary>
internal sealed class ListCommand : Command
{
    private readonly Option<Priority?> minimum = new Option<Priority?>("--min-priority")
    {
        Description = "Only notes at least this important.",
    }.DefinedNamesOnly();

    private readonly Option<string[]> tags = new Option<string[]>("--tag", "-t")
    {
        Description = "Only notes with one of these tags.",
    }.Separated(',');

    private readonly Option<int> top = new Option<int>("--top")
    {
        Description = "Show at most this many notes.",
        DefaultValueFactory = _ => 20,
    }.InRange(1, 1000);

    public ListCommand()
        : base("list", "List notes, most important first.")
    {
        this.With(minimum, tags, top).AlsoCalled("ls").Does(RunAsync);
    }

    private async Task<int> RunAsync(ParseResult result, CancellationToken cancellationToken)
    {
        var wanted = result.GetValue(tags) ?? [];
        var notes = (await NoteFile.ReadAsync(result.GetValue(NotesCli.File)!, cancellationToken))
            .Select((note, index) => (Note: note, Number: index + 1))
            .Where(n => result.GetValue(minimum) is not { } min || n.Note.Priority >= min)
            .Where(n => wanted.Length == 0 || n.Note.Tags.Intersect(wanted, StringComparer.OrdinalIgnoreCase).Any())
            .OrderByDescending(n => n.Note.Priority)
            .Take(result.GetValue(top));
        foreach (var (note, number) in notes)
        {
            var tagText = note.Tags.Count == 0 ? string.Empty : $"  [{string.Join(", ", note.Tags)}]";
            result.InvocationConfiguration.Output.WriteLine($"{number,3}. {note.Priority,-6} {note.Text}{tagText}");
        }
        return ExitCodes.Succeeded;
    }
}
