using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Builders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.ParameterizedHandling;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Handlers;

public class FileMoveSubHandler : SubCommandHandlerBase
{
    private readonly PathArgumentHandler<FileMoveCommandBuilder> _parameterChain;

    public FileMoveSubHandler()
    {
        _parameterChain = new PathArgumentHandler<FileMoveCommandBuilder>(
            (builder, path) =>
            {
                if (builder.SourcePath is null)
                    builder.SourcePath = path;
                else
                    builder.DestinationPath = path;
            });
    }

    protected override bool CanHandle(CommandIterator iterator)
    {
        return string.Equals(iterator.Current, "move", StringComparison.OrdinalIgnoreCase);
    }

    protected override CommandParsingResult HandleInternal(CommandIterator iterator)
    {
        iterator.MoveNext();

        var builder = new FileMoveCommandBuilder();

        while (iterator.HasNext)
        {
            _parameterChain.Handle(iterator, builder);
        }

        return builder.Build();
    }
}