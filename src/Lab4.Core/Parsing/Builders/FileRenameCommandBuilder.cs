using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.File;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Builders;

public class FileRenameCommandBuilder : ICommandBuilder
{
    private string _path = string.Empty;
    private string _newName = string.Empty;

    public void WithPath(string path)
    {
        _path = path;
    }

    public void WithNewName(string newName)
    {
        _newName = newName;
    }

    public CommandParsingResult Build()
    {
        if (string.IsNullOrWhiteSpace(_path) || string.IsNullOrWhiteSpace(_newName))
            return new CommandParsingResult.Failure("file rename requires path and new name");

        return new CommandParsingResult.Success(new FileRenameCommand(_path, _newName));
    }
}
