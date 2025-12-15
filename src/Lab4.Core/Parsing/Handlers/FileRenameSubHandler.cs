using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Builders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.ParameterizedHandling;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Handlers;

public class FileRenameSubHandler : SubCommandHandlerBase
{
    private readonly PathArgumentHandler<FileRenameCommandBuilder> _parameterChain;

    public FileRenameSubHandler()
    {
        _parameterChain = new PathArgumentHandler<FileRenameCommandBuilder>(
            (builder, path) =>
            {
                if (builder.Path is null)
                    builder.Path = path;
                else
                    builder.NewName = path;
            });
    }

    protected override bool CanHandle(CommandIterator iterator)
    {
        return string.Equals(iterator.Current, "rename", StringComparison.OrdinalIgnoreCase);
    }

    protected override CommandParsingResult HandleInternal(CommandIterator iterator)
    {
        iterator.MoveNext();

        var builder = new FileRenameCommandBuilder();

        while (iterator.HasNext)
        {
            _parameterChain.Handle(iterator, builder);
        }

        return builder.Build();
    }
}