using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Builders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.ParameterizedHandling;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Handlers;

public class FileCopySubHandler : SubCommandHandlerBase
{
    private readonly PathArgumentHandler<FileCopyCommandBuilder> _parameterChain;

    public FileCopySubHandler()
    {
        _parameterChain = new PathArgumentHandler<FileCopyCommandBuilder>(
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
        return string.Equals(iterator.Current, "copy", StringComparison.OrdinalIgnoreCase);
    }

    protected override CommandParsingResult HandleInternal(CommandIterator iterator)
    {
        iterator.MoveNext();

        var builder = new FileCopyCommandBuilder();

        while (iterator.HasNext)
        {
            _parameterChain.Handle(iterator, builder);
        }

        return builder.Build();
    }
}