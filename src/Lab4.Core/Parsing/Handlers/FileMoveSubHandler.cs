using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Builders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.ParameterizedHandling;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Handlers;

public class FileMoveSubHandler : SubCommandHandlerBase
{
    private readonly ParameterizedHandlerBase<FileMoveCommandBuilder> _parameterChain;
    private bool _sourceSet;

    public FileMoveSubHandler()
    {
        var sourceHandler = new PathArgumentHandler<FileMoveCommandBuilder>((builder, path) =>
        {
            if (!_sourceSet)
            {
                builder.WithSourcePath(path);
                _sourceSet = true;
            }
            else
            {
                builder.WithDestinationPath(path);
            }
        });

        _parameterChain = sourceHandler;
    }

    protected override bool CanHandle(CommandIterator iterator)
    {
        return string.Equals(iterator.Peek(), "move", StringComparison.OrdinalIgnoreCase);
    }

    protected override CommandParsingResult HandleInternal(CommandIterator iterator)
    {
        iterator.MoveNext();
        _sourceSet = false;

        var builder = new FileMoveCommandBuilder();

        while (iterator.HasNext)
        {
            _parameterChain.Handle(iterator, builder);
        }

        return builder.Build();
    }
}
