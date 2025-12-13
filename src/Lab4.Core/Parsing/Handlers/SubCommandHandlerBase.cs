namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Handlers;

public abstract class SubCommandHandlerBase : ISubCommandHandler
{
    public ISubCommandHandler NextHandler { get; set; } = EmptySubCommandHandler.Instance;

    public CommandParsingResult Handle(CommandIterator iterator)
    {
        if (!CanHandle(iterator))
        {
            return NextHandler.Handle(iterator);
        }

        return HandleInternal(iterator);
    }

    protected abstract bool CanHandle(CommandIterator iterator);

    protected abstract CommandParsingResult HandleInternal(CommandIterator iterator);
}
