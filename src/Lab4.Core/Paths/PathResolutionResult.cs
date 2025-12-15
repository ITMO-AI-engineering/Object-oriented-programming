namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;

public abstract record PathResolutionResult
{
    private PathResolutionResult() { }

    public sealed record Success(AbsolutePath Path) : PathResolutionResult;

    public sealed record DirectoryNotFound(string Message) : PathResolutionResult;

    public sealed record FileNotFound(string Message) : PathResolutionResult;

    public sealed record OutsideRoot(string Message) : PathResolutionResult;

    public sealed record InvalidPath(string Message) : PathResolutionResult;
}