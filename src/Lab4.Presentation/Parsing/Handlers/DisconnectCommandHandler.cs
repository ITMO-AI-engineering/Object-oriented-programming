using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Connection;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Handlers;

public sealed class DisconnectCommandHandler : CommandHandlerBase
{
    public override CommandParsingResult Handle(CommandIterator iterator)
    {
        if (!string.Equals(iterator.Current, "disconnect", StringComparison.OrdinalIgnoreCase))
            return PassToNext(iterator);

        iterator.MoveNext();

        if (iterator.HasNext)
            return new CommandParsingResult.Failure();

        return new CommandParsingResult.Success(new DisconnectCommand());
    }
}