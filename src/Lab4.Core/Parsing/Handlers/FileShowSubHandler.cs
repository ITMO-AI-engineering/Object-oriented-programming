using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Builders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.ParameterizedHandling;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Handlers;

public class FileShowSubHandler : SubCommandHandlerBase
{
    private readonly PathArgumentHandler<FileShowCommandBuilder> _parameterChain;

    public FileShowSubHandler()
    {
        var pathHandler = new PathArgumentHandler<FileShowCommandBuilder>((builder, path) => builder.WithPath(path));
        _parameterChain = pathHandler;
    }

    protected override bool CanHandle(CommandIterator iterator)
    {
        return string.Equals(iterator.Peek(), "show", StringComparison.OrdinalIgnoreCase);
    }

    protected override CommandParsingResult HandleInternal(CommandIterator iterator)
    {
        iterator.MoveNext();

        var builder = new FileShowCommandBuilder();

        while (iterator.HasNext)
        {
            _parameterChain.Handle(iterator, builder);
        }

        return builder.Build();
    }
}
