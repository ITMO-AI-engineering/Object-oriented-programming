using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab1.Results;

public abstract record Result
{
    public record Success : Result;
    public record Failure : Result;
}

public abstract record ResultWithTime
{
    public record Success(Time Time) : ResultWithTime;
    public record Failure : ResultWithTime;
}