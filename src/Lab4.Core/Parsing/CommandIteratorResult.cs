namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing;

public abstract record CommandIteratorResult
{
    private CommandIteratorResult() { }

    public sealed record Success(CommandIterator Iterator) : CommandIteratorResult;

    public sealed record Empty : CommandIteratorResult;
}