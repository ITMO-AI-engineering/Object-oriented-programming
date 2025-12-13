namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Handlers;

public class FileCommandHandler : ICommandHandler
{
    private readonly FileShowSubHandler _subCommandChain;

    public FileCommandHandler()
    {
        var showHandler = new FileShowSubHandler();
        var copyHandler = new FileCopySubHandler();
        var moveHandler = new FileMoveSubHandler();
        var deleteHandler = new FileDeleteSubHandler();
        var renameHandler = new FileRenameSubHandler();

        showHandler.NextHandler = copyHandler;
        copyHandler.NextHandler = moveHandler;
        moveHandler.NextHandler = deleteHandler;
        deleteHandler.NextHandler = renameHandler;

        _subCommandChain = showHandler;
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
        return string.Equals(iterator.Peek(), "file", StringComparison.OrdinalIgnoreCase);
    }
}
