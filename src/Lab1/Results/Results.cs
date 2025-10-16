namespace Itmo.ObjectOrientedProgramming.Lab1.Results;

public sealed record Unit
{
    public static Unit Value { get; } = new();
    private Unit() { }
}

public abstract record Result<T>
{
    private Result() { }
    
    public sealed record Success(T Value) : Result<T>;
    public sealed record Failure(string Error) : Result<T>;
}