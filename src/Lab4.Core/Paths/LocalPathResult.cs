namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;

public abstract class LocalPathResult
{
    private LocalPathResult() { }

    public sealed class Success : LocalPathResult
    {
        public Success(string path)
        {
            Path = path;
        }

        public string Path { get; }
    }

    public sealed class OutsideRoot : LocalPathResult
    {
        public OutsideRoot(string message)
        {
            Message = message;
        }

        public string Message { get; }
    }
}
