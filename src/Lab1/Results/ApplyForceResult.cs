namespace Itmo.ObjectOrientedProgramming.Lab1.Results;

public abstract record ApplyForceResult
{
    public sealed record Success : ApplyForceResult;
    public sealed record Failure(string Reason) : ApplyForceResult;
}