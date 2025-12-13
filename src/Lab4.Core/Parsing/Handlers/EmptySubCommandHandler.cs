namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Handlers;

public class EmptySubCommandHandler : ISubCommandHandler
{
    private static EmptySubCommandHandler? _instance;

    public static EmptySubCommandHandler Instance => _instance ??= new EmptySubCommandHandler();

    private ISubCommandHandler? _nextHandler;

    private EmptySubCommandHandler()
    {
    }

    public ISubCommandHandler NextHandler
    {
        get => _nextHandler ?? Instance;
        set => _nextHandler = value;
    }

    public CommandParsingResult Handle(CommandIterator iterator)
    {
        return new CommandParsingResult.Failure("Unknown subcommand");
    }
}
