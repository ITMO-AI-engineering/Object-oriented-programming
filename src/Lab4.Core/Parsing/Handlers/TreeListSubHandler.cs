using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Builders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.ParameterizedHandling;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Handlers;

public class TreeListSubHandler : SubCommandHandlerBase
{
    private readonly ParameterizedHandlerBase<TreeListCommandBuilder> _parameterChain;

    public TreeListSubHandler()
    {
        var depthHandler = new DepthFlagHandler<TreeListCommandBuilder>("-d", (builder, depth) => builder.WithDepth(depth));
        _parameterChain = depthHandler;
    }

    protected override bool CanHandle(CommandIterator iterator)
    {
        return string.Equals(iterator.Peek(), "list", StringComparison.OrdinalIgnoreCase);
    }

    protected override CommandParsingResult HandleInternal(CommandIterator iterator)
    {
        iterator.MoveNext();

        var builder = new TreeListCommandBuilder();

        while (iterator.HasNext)
        {
            _parameterChain.Handle(iterator, builder);
        }

        return builder.Build();
    }
}
