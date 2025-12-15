using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Tree;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Rendering;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Builders;

public class TreeListCommandBuilder : ICommandBuilder
{
    public int? Depth { get; set; }

    public CommandParsingResult Build()
    {
        if (Depth is null or <= 0)
            return new CommandParsingResult.Failure("tree list requires -d flag with positive depth value");

        var options = new TreeRenderingOptions("[D]", "[F]", "  ");
        var renderer = new TreeRenderer(options);
        return new CommandParsingResult.Success(new TreeListCommand(Depth.Value, renderer));
    }
}