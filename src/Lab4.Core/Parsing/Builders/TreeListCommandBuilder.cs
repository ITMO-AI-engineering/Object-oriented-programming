using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Tree;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Builders;

public class TreeListCommandBuilder : ICommandBuilder
{
    private int _depth = 1;

    public void WithDepth(int depth)
    {
        _depth = depth;
    }

    public CommandParsingResult Build()
    {
        if (_depth <= 0)
            return new CommandParsingResult.Failure("depth must be positive");

        var options = new TreeListFormattingOptions("[D]", "[F]", "  ");
        return new CommandParsingResult.Success(new TreeListCommand(_depth, options));
    }
}
