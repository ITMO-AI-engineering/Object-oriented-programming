using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Tree;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Rendering;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Builders;

public sealed class TreeListCommandBuilder : ICommandBuilder
{
    private int _depth = 1;

    public void WithDepth(int depth)
    {
        if (depth > 0)
            _depth = depth;
    }

    public CommandParsingResult Build()
    {
        var options = new TreeRenderingOptions("[D]", "[F]", "  ");

        ITreeRenderer renderer = new TreeRenderer(options);

        return new CommandParsingResult.Success(
            new TreeListCommand(_depth, renderer));
    }
}