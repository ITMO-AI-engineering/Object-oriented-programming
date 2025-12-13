namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Handlers;

public class TreeCommandHandler : ICommandHandler
{
    private readonly TreeListSubHandler _subCommandChain;

    public TreeCommandHandler()
    {
        var listHandler = new TreeListSubHandler();
        var gotoHandler = new TreeNavigateSubHandler();

        listHandler.NextHandler = gotoHandler;

        _subCommandChain = listHandler;
    }

    public ICommandHandler NextHandler { get; set; } = EmptyCommandHandler.Instance;

    public CommandParsingResult Handle(CommandIterator iterator)
    {
        if (!CanHandle(iterator))
        {
            return NextHandler.Handle(iterator);
        }

        iterator.MoveNext();

        return _subCommandChain.Handle(iterator);
    }

    private static bool CanHandle(CommandIterator iterator)
    {
        return string.Equals(iterator.Peek(), "tree", StringComparison.OrdinalIgnoreCase);
    }
}
