namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;

public abstract class AbsolutePathResult
{
    private AbsolutePathResult() { }

    public sealed class Success : AbsolutePathResult
    {
        public Success(AbsolutePath path)
        {
            Path = path;
        }

        public AbsolutePath Path { get; }
    }

    private sealed class Failure : AbsolutePathResult
    {
        public Failure(string error)
        { }
    }

    public static AbsolutePathResult TryCreate(string value)
    {
        (bool success, AbsolutePath path, string error) = AbsolutePath.TryCreate(value);
        if (success)
            return new Success(path);
        return new Failure(error);
    }
}
