namespace Notes;

internal enum Priority
{
    Low,
    Normal,
    High,
}

internal sealed record Note(string Text, Priority Priority, IReadOnlyList<string> Tags);

/// <summary>A notes file can't be read; the CLI prints the message and exits with 1.</summary>
internal sealed class NoteFileException(string message) : Exception(message);

/// <summary>One note per line: <c>priority|tag,tag|text</c>.</summary>
internal static class NoteFile
{
    public static async Task<IReadOnlyList<Note>> ReadAsync(string path, CancellationToken cancellationToken)
    {
        if (!File.Exists(path))
        {
            return [];
        }
        var notes = new List<Note>();
        var lineNumber = 0;
        foreach (var line in await File.ReadAllLinesAsync(path, cancellationToken))
        {
            lineNumber++;
            var parts = line.Split('|', 3);
            if (parts.Length != 3 || !Enum.TryParse<Priority>(parts[0], out var priority))
            {
                throw new NoteFileException($"{path}:{lineNumber} is not a note line.");
            }
            notes.Add(new Note(parts[2], priority, parts[1].Split(',', StringSplitOptions.RemoveEmptyEntries)));
        }
        return notes;
    }

    public static Task AppendAsync(string path, Note note, CancellationToken cancellationToken) =>
        File.AppendAllLinesAsync(path, [Line(note)], cancellationToken);

    public static Task WriteAsync(string path, IEnumerable<Note> notes, CancellationToken cancellationToken) =>
        File.WriteAllLinesAsync(path, notes.Select(Line), cancellationToken);

    private static string Line(Note note) => $"{note.Priority}|{string.Join(',', note.Tags)}|{note.Text.ReplaceLineEndings(" ")}";
}
