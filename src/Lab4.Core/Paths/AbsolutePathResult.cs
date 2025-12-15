namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;

public abstract record AbsolutePathResult
{
    private AbsolutePathResult() { }

    public sealed record Success(AbsolutePath Path) : AbsolutePathResult;

    public sealed record InvalidPath(string Message) : AbsolutePathResult;
}