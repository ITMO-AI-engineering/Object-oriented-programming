namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing;

public class CommandParser
{
    private readonly ICommandHandler _handlerChain;

    public CommandParser()
    {
        var factory = new CommandHandlerChainFactory();
        _handlerChain = factory.Create();
    }

    public CommandParser(ICommandHandler handlerChain)
    {
        _handlerChain = handlerChain;
    }

    public CommandParsingResult Parse(string? input)
    {
        CommandIteratorResult iteratorResult = CommandIterator.TryCreate(input);

        if (iteratorResult is CommandIteratorResult.Empty)
            return new CommandParsingResult.Failure("Empty command");

        var success = (CommandIteratorResult.Success)iteratorResult;

        if (!success.Iterator.HasNext)
            return new CommandParsingResult.Failure("Empty command");

        return _handlerChain.Handle(success.Iterator);
    }
}