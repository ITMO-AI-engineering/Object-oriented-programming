using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Builders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.ParameterizedHandling;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Handlers;

public class TreeNavigateSubHandler : SubCommandHandlerBase
{
    private readonly PathArgumentHandler<TreeNavigateCommandBuilder> _parameterChain;

    public TreeNavigateSubHandler()
    {
        var pathHandler = new PathArgumentHandler<TreeNavigateCommandBuilder>((builder, path) => builder.WithPath(path));
        _parameterChain = pathHandler;
    }

    protected override bool CanHandle(CommandIterator iterator)
    {
        return string.Equals(iterator.Peek(), "goto", StringComparison.OrdinalIgnoreCase);
    }

    protected override CommandParsingResult HandleInternal(CommandIterator iterator)
    {
        iterator.MoveNext();

        var builder = new TreeNavigateCommandBuilder();

        while (iterator.HasNext)
        {
            _parameterChain.Handle(iterator, builder);
        }

        return builder.Build();
    }
}
