using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Builders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.ParameterizedHandling;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Handlers;

public class ConnectCommandHandler : ICommandHandler
{
    private readonly PathArgumentHandler<ConnectCommandBuilder> _parameterChain;

    public ConnectCommandHandler()
    {
        var addressHandler =
            new PathArgumentHandler<ConnectCommandBuilder>((builder, path) => builder.WithAddress(path));

        _parameterChain = addressHandler;
    }

    public ICommandHandler NextHandler { get; set; } = EmptyCommandHandler.Instance;

    public CommandParsingResult Handle(CommandIterator iterator)
    {
        if (!CanHandle(iterator))
        {
            return NextHandler.Handle(iterator);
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
