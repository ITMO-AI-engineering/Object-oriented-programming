namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Handlers;

public class TreeCommandHandler : ICommandHandler
{
    private readonly TreeListSubHandler _subChain;

    public TreeCommandHandler()
    {
        var listHandler = new TreeListSubHandler();
        var gotoHandler = new TreeGotoSubHandler();

        listHandler.NextHandler = gotoHandler;
        _subChain = listHandler;
    }

    public ICommandHandler? NextHandler { get; set; }

    public CommandParsingResult Handle(CommandIterator iterator)
    {
        if (!CanHandle(iterator))
        {
            return NextHandler is not null ? NextHandler.Handle(iterator) : new CommandParsingResult.Failure("Unknown command");
        }

        iterator.MoveNext();

        CommandParsingResult result = _subChain.Handle(iterator);
        return result;
    }

    private static bool CanHandle(CommandIterator iterator)
    {
        return string.Equals(iterator.Peek(), "tree", StringComparison.OrdinalIgnoreCase);
    }
}