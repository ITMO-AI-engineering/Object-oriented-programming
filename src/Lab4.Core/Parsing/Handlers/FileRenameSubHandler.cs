using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Builders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.ParameterizedHandling;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Handlers;

public class FileRenameSubHandler : SubCommandHandlerBase
{
    private readonly ParameterizedHandlerBase<FileRenameCommandBuilder> _parameterChain;
    private bool _pathSet;

    public FileRenameSubHandler()
    {
        var pathHandler = new PathArgumentHandler<FileRenameCommandBuilder>((builder, path) =>
        {
            if (!_pathSet)
            {
                builder.WithPath(path);
                _pathSet = true;
            }
            else
            {
                builder.WithNewName(path);
            }
        });

        _parameterChain = pathHandler;
    }

    protected override bool CanHandle(CommandIterator iterator)
    {
        return string.Equals(iterator.Peek(), "rename", StringComparison.OrdinalIgnoreCase);
    }

    protected override CommandParsingResult HandleInternal(CommandIterator iterator)
    {
        iterator.MoveNext();
        _pathSet = false;

        var builder = new FileRenameCommandBuilder();

        while (iterator.HasNext)
        {
            _parameterChain.Handle(iterator, builder);
        }

        return builder.Build();
    }
}
