using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Builders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.ParameterizedHandling;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Handlers;

public class ConnectCommandHandler : ICommandHandler
{
    private readonly PathArgumentHandler<ConnectCommandBuilder> _parameterChain;

    public ConnectCommandHandler()
    {
        _parameterChain = new PathArgumentHandler<ConnectCommandBuilder>(
            (builder, path) =>
            {
                if (builder.Address is null)
                    builder.Address = path;
            });
    }

    public ICommandHandler? NextHandler { get; set; }

    public CommandParsingResult Handle(CommandIterator iterator)
    {
        if (!CanHandle(iterator))
        {
            if (NextHandler is not null)
                return NextHandler.Handle(iterator);

            return new CommandParsingResult.Failure("Unknown command");
        }

        iterator.MoveNext();

        var builder = new ConnectCommandBuilder();

        while (iterator.HasNext)
        {
            _parameterChain.Handle(iterator, builder);
        }

        return builder.Build();
    }

    private static bool CanHandle(CommandIterator iterator)
    {
        return string.Equals(iterator.Peek(), "connect", StringComparison.OrdinalIgnoreCase);
    }
}