using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.File;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Rendering;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Builders;

public class FileShowCommandBuilder : ICommandBuilder
{
    private string _path = string.Empty;

    public void WithPath(string path)
    {
        _path = path;
    }

    public CommandParsingResult Build()
    {
        if (string.IsNullOrWhiteSpace(_path))
            return new CommandParsingResult.Failure("file show requires a path");

        IFileRenderer renderer = new ConsoleFileRenderer();
        return new CommandParsingResult.Success(new FileShowCommand(_path, renderer));
    }
}
