using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Handlers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing;

public sealed class CommandParser
{
    private readonly ICommandHandler _handlerChain;

    public CommandParser(ICommandHandler handlerChain)
    {
        _handlerChain = handlerChain;
    }

    public CommandParsingResult Parse(string input)
    {
        var iterator = CommandIterator.Create(input);

        if (iterator is null)
            return new CommandParsingResult.Failure();

        return _handlerChain.Handle(iterator);
    }
}