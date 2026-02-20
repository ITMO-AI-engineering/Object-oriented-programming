namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Application;

public abstract record CommandExecutionResult
{
    private CommandExecutionResult() { }

    public sealed record Success(string? Message = null) : CommandExecutionResult;

    public sealed record Failure : CommandExecutionResult;
}