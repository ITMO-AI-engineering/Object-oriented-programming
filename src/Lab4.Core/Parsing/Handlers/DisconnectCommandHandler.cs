using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Connection;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Handlers;

public class DisconnectCommandHandler : ICommandHandler
{
    public ICommandHandler NextHandler { get; set; } = EmptyCommandHandler.Instance;

    public CommandParsingResult Handle(CommandIterator iterator)
    {
        if (!CanHandle(iterator))
        {
            return NextHandler.Handle(iterator);
        }

        iterator.MoveNext();

        return new CommandParsingResult.Success(new DisconnectCommand());
    }

    private static bool CanHandle(CommandIterator iterator)
    {
        return string.Equals(iterator.Peek(), "disconnect", StringComparison.OrdinalIgnoreCase);
    }
}
