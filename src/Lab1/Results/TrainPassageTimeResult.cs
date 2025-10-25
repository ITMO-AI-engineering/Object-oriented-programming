using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab1.Results;

public abstract record TrainPassageTimeResult
{
    public sealed record Success(Time Time) : TrainPassageTimeResult;
    public sealed record Failure() : TrainPassageTimeResult;
}