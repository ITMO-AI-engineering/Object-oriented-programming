namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Handlers;

public class EmptyCommandHandler : ICommandHandler
{
    private static EmptyCommandHandler? _instance;

    public static EmptyCommandHandler Instance => _instance ??= new EmptyCommandHandler();

    private ICommandHandler? _nextHandler;

    private EmptyCommandHandler()
    {
    }

    public ICommandHandler NextHandler
    {
        get => _nextHandler ?? Instance;
        set => _nextHandler = value;
    }

    public CommandParsingResult Handle(CommandIterator iterator)
    {
        return new CommandParsingResult.Failure("Unknown command");
    }
}
