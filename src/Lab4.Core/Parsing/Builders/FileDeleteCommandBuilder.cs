using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.File;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Builders;

public class FileDeleteCommandBuilder : ICommandBuilder
{
    private string _path = string.Empty;

    public void WithPath(string path)
    {
        _path = path;
    }

    public CommandParsingResult Build()
    {
        if (string.IsNullOrWhiteSpace(_path))
            return new CommandParsingResult.Failure("file delete requires a path");

        return new CommandParsingResult.Success(new FileDeleteCommand(_path));
    }
}
