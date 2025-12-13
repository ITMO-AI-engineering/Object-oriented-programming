using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Builders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.ParameterizedHandling;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Handlers;

public class FileCopySubHandler : SubCommandHandlerBase
{
    private readonly ParameterizedHandlerBase<FileCopyCommandBuilder> _parameterChain;
    private bool _sourceSet;

    public FileCopySubHandler()
    {
        var sourceHandler = new PathArgumentHandler<FileCopyCommandBuilder>((builder, path) =>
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
        return string.Equals(iterator.Peek(), "copy", StringComparison.OrdinalIgnoreCase);
    }

    protected override CommandParsingResult HandleInternal(CommandIterator iterator)
    {
        iterator.MoveNext();
        _sourceSet = false;

        var builder = new FileCopyCommandBuilder();

        while (iterator.HasNext)
        {
            _parameterChain.Handle(iterator, builder);
        }

        return builder.Build();
    }
}
