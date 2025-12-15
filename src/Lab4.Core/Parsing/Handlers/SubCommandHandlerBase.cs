namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Handlers;

public abstract class SubCommandHandlerBase : ISubCommandHandler
{
    public ISubCommandHandler? NextHandler { get; set; }

    public CommandParsingResult Handle(CommandIterator iterator)
    {
        if (CanHandle(iterator))
        {
            return HandleInternal(iterator);
        }

        if (NextHandler is not null)
            return NextHandler.Handle(iterator);

        return new CommandParsingResult.Failure("Unknown subcommand");
    }

    protected abstract bool CanHandle(CommandIterator iterator);

    protected abstract CommandParsingResult HandleInternal(CommandIterator iterator);
}