using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Builders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.ParameterizedHandling;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Handlers;

public class TreeListSubHandler : SubCommandHandlerBase
{
    private readonly DepthFlagHandler _flagHandler;

    public TreeListSubHandler()
    {
        _flagHandler = new DepthFlagHandler();
    }

    protected override bool CanHandle(CommandIterator iterator)
    {
        return string.Equals(iterator.Current, "list", StringComparison.OrdinalIgnoreCase);
    }

    protected override CommandParsingResult HandleInternal(CommandIterator iterator)
    {
        iterator.MoveNext();

        var builder = new TreeListCommandBuilder();

        while (iterator.HasNext)
        {
            _flagHandler.Handle(iterator, builder);
        }

        return builder.Build();
    }
}