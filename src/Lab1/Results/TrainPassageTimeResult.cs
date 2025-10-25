using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;

namespace TrainPassageTimeResult;
public abstract record TrainPassageTimeResult
{
    public sealed record Success(Time Time) : TrainPassageTimeResult;
    public sealed record Failure(string Reason) : TrainPassageTimeResult;
}