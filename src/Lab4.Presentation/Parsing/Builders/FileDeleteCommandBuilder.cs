using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.File;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Builders;

public sealed class FileDeleteCommandBuilder : ICommandBuilder
{
    private string? _path;

    public bool HasPath => _path is not null;

    public void WithPath(string path)
    {
        _path = path;
    }

    public CommandParsingResult Build()
    {
        return string.IsNullOrWhiteSpace(_path)
            ? new CommandParsingResult.Failure()
            : new CommandParsingResult.Success(
                new FileDeleteCommand(_path));
    }
}