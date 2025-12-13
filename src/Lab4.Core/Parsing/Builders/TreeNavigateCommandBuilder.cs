using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Tree;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Builders;

public class TreeNavigateCommandBuilder : ICommandBuilder
{
    private string _path = string.Empty;

    public void WithPath(string path)
    {
        _path = path;
    }

    public CommandParsingResult Build()
    {
        if (string.IsNullOrWhiteSpace(_path))
            return new CommandParsingResult.Failure("tree goto requires a path");

        return new CommandParsingResult.Success(new TreeNavigateCommand(_path));
    }
}
