using System.CommandLine;
using MasonLab.CommandLine;

namespace Notes;

/// <summary><c>notes remove 3</c>.</summary>
internal sealed class RemoveCommand : Command
{
    private readonly Argument<int> number = new Argument<int>("number") { Description = "The note's number from `notes list`." }
        .Must(n => n > 0, n => $"<number> starts at 1; got {n}.");

    public RemoveCommand()
        : base("remove", "Remove a note by its number.")
    {
        this.With(number).AlsoCalled("rm").Does(RunAsync);
    }

    private async Task<int> RunAsync(ParseResult result, CancellationToken cancellationToken)
    {
        var path = result.GetValue(NotesCli.File)!;
        var notes = (await NoteFile.ReadAsync(path, cancellationToken)).ToList();
        var at = result.GetValue(number);
        if (at > notes.Count)
        {
            result.InvocationConfiguration.Error.WriteLine($"notes: there are {notes.Count} notes; nothing removed.");
            return ExitCodes.Failed;
        }
        notes.RemoveAt(at - 1);
        await NoteFile.WriteAsync(path, notes, cancellationToken);
        result.InvocationConfiguration.Output.WriteLine($"Removed note {at}.");
        return ExitCodes.Succeeded;
    }
}
