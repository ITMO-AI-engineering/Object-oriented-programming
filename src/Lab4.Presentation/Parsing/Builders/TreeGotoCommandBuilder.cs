using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Tree;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Builders;

public sealed class TreeGotoCommandBuilder : ICommandBuilder
{
    private string? _path;

    public bool HasPath => _path is not null;

    public void WithPath(string path)
    {
        _path = path;
    }

    public CommandParsingResult Build()
    {
        if (string.IsNullOrWhiteSpace(_path))
            return new CommandParsingResult.Failure();

        return new CommandParsingResult.Success(
            new TreeGotoCommand(_path));
    }
}