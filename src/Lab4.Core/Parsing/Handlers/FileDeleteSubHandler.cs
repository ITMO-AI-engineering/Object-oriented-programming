using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Builders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.ParameterizedHandling;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Handlers;

public class FileDeleteSubHandler : SubCommandHandlerBase
{
    private readonly PathArgumentHandler<FileDeleteCommandBuilder> _parameterChain;

    public FileDeleteSubHandler()
    {
        _parameterChain = new PathArgumentHandler<FileDeleteCommandBuilder>(
            (builder, path) => builder.Path = path);
    }

    protected override bool CanHandle(CommandIterator iterator)
    {
        return string.Equals(iterator.Current, "delete", StringComparison.OrdinalIgnoreCase);
    }

    protected override CommandParsingResult HandleInternal(CommandIterator iterator)
    {
        iterator.MoveNext();

        var builder = new FileDeleteCommandBuilder();

        while (iterator.HasNext)
        {
            _parameterChain.Handle(iterator, builder);
        }

        return builder.Build();
    }
}