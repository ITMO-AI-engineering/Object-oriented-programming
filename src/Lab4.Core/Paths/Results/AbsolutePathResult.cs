namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Paths.Results;

public abstract record AbsolutePathResult
{
    private AbsolutePathResult() { }

    public sealed record Success(AbsolutePath Path) : AbsolutePathResult;

    public sealed record Invalid : AbsolutePathResult;
}