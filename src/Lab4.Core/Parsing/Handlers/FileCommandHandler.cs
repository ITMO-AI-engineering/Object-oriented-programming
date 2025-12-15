namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Handlers;

public class FileCommandHandler : ICommandHandler
{
    private readonly FileShowSubHandler _subChain;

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

        _subChain = showHandler;
    }

    public ICommandHandler? NextHandler { get; set; }

    public CommandParsingResult Handle(CommandIterator iterator)
    {
        if (!CanHandle(iterator))
        {
            if (NextHandler is not null)
                return NextHandler.Handle(iterator);

            return new CommandParsingResult.Failure("Unknown command");
        }

        iterator.MoveNext();

        CommandParsingResult? result = _subChain.Handle(iterator);
        return result ?? new CommandParsingResult.Failure("Unknown file subcommand");
    }

    private static bool CanHandle(CommandIterator iterator)
    {
        return string.Equals(iterator.Peek(), "file", StringComparison.OrdinalIgnoreCase);
    }
}