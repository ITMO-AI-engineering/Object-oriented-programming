namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Handlers;

public abstract class CommandHandlerBase : ICommandHandler
{
    private ICommandHandler? _next;

    public void SetNext(ICommandHandler nextHandler)
    {
        _next = nextHandler;
    }

    public abstract CommandParsingResult Handle(CommandIterator iterator);

    protected CommandParsingResult PassToNext(CommandIterator iterator)
    {
        return _next is not null
            ? _next.Handle(iterator)
            : new CommandParsingResult.Failure();
    }
}