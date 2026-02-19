using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.File;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Builders;

public sealed class FileRenameCommandBuilder : ICommandBuilder
{
    private string? _path;
    private string? _newName;

    public bool HasPath => _path is not null;

    public bool HasNewName => _newName is not null;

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
        return string.IsNullOrWhiteSpace(_path) ||
               string.IsNullOrWhiteSpace(_newName)
            ? new CommandParsingResult.Failure()
            : new CommandParsingResult.Success(
                new FileRenameCommand(_path, _newName));
    }
}