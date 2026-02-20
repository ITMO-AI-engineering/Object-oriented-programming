using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Abstractions;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Result;

public abstract record FileSystemCreationResult
{
    private FileSystemCreationResult() { }

    public sealed record Success(IFileSystem FileSystem) : FileSystemCreationResult;

    public sealed record Failure : FileSystemCreationResult;
}