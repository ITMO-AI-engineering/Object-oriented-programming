namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Handlers;

public abstract class SubCommandHandlerBase : ISubCommandHandler
{
    public ISubCommandHandler? NextHandler { get; set; }

    public CommandParsingResult Handle(CommandIterator iterator)
    {
        return CanHandle(iterator)
            ? HandleInternal(iterator)
            : NextHandler is not null ? NextHandler.Handle(iterator) : new CommandParsingResult.Failure("Unknown subcommand");
    }

    protected abstract bool CanHandle(CommandIterator iterator);

    protected abstract CommandParsingResult HandleInternal(CommandIterator iterator);
}