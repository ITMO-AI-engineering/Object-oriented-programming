namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;

public abstract record FileOperationResult
{
    private FileOperationResult() { }

    public sealed record Success : FileOperationResult;

    public sealed record NotFound : FileOperationResult;

    public sealed record NameCollision : FileOperationResult;
}
