namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Application;

public abstract record CommandExecutionResult
{
    private CommandExecutionResult() { }

    public record Success : CommandExecutionResult;

    public record Failure : CommandExecutionResult;
}
