namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Handlers;

public class FileCommandHandler : ICommandHandler
{
    private readonly FileShowSubHandler _subChain;

    public FileCommandHandler(ICommandHandler? nextHandler)
    {
        NextHandler = nextHandler;
        var showHandler = new FileShowSubHandler();
        var copyHandler = new FileCopySubHandler();
        var moveHandler = new FileMoveSubHandler();
        var deleteHandler = new FileDeleteSubHandler();
        var renameHandler = new FileRenameSubHandler();

        showHandler.NextHandler = copyHandler;
        copyHandler.NextHandler = moveHandler;
        moveHandler.NextHandler = deleteHandler;
        deleteHandler.NextHandler = renameHandler;

        _subChain = showHandler;
    }

    private ICommandHandler? NextHandler { get; }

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
        return string.Equals(iterator.Peek(), "file", StringComparison.OrdinalIgnoreCase);
    }
}