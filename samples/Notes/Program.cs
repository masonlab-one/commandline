using MasonLab.CommandLine;
using Notes;

// Notes are free text, so "@team" must stay text and not be read as a response file.
var run = new CommandLineRunOptions { MessagePrefix = "notes: ", ResponseFiles = false }
    .Handle<NoteFileException>();

return await NotesCli.Create().RunAsync(args, run);
