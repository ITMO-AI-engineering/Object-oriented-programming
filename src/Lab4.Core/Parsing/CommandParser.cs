namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing;

public class CommandParser
{
    private readonly ICommandHandler _handlerChain;

    public CommandParser(ICommandHandler handlerChain)
    {
        _handlerChain = handlerChain;
    }

    public CommandParsingResult Parse(string input)
    {
        string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length == 0)
            return new CommandParsingResult.Failure("Empty command");

        var iterator = new CommandIterator(parts);
        return _handlerChain.Handle(iterator);
    }
}
