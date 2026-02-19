namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Paths.Results;

public abstract record PathResolutionResult
{
    private PathResolutionResult() { }

    public sealed record Success(AbsolutePath Path) : PathResolutionResult;

    public sealed record InvalidPath : PathResolutionResult;

    public sealed record OutsideRoot : PathResolutionResult;

    public sealed record NotFound : PathResolutionResult;
}