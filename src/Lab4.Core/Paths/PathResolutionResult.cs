namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;

public abstract class PathResolutionResult
{
    private PathResolutionResult() { }

    public sealed class Success : PathResolutionResult
    {
        public Success(AbsolutePath path)
        {
            Path = path;
        }

        public AbsolutePath Path { get; }
    }

    public sealed class DirectoryNotFound : PathResolutionResult
    {
        public DirectoryNotFound(string message)
        {
            Message = message;
        }

        public string Message { get; }
    }

    public sealed class OutsideRoot : PathResolutionResult
    {
        public OutsideRoot(string message)
        {
            Message = message;
        }

        public string Message { get; }
    }

    public sealed class InvalidPath : PathResolutionResult
    {
        public InvalidPath(string message)
        {
            Message = message;
        }

        public string Message { get; }
    }
}
