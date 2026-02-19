namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Paths.Results;

public abstract record LocalPathResult
{
    private LocalPathResult() { }

    public sealed record Success(string Path) : LocalPathResult;

    public sealed record OutsideRoot : LocalPathResult;
}