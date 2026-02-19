namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Handlers;

public sealed class TreeCommandHandler : CommandHandlerBase
{
    private readonly ICommandHandler _subChain;

    public TreeCommandHandler(ICommandHandler subChain)
    {
        _subChain = subChain;
    }

    public override CommandParsingResult Handle(CommandIterator iterator)
    {
        if (!string.Equals(iterator.Current, "tree", StringComparison.OrdinalIgnoreCase))
            return PassToNext(iterator);

        iterator.MoveNext();

        return _subChain.Handle(iterator);
    }
}