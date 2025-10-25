using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab1.Results;

public abstract record SegmentPassResult
{
    public sealed record Success(Time Time) : SegmentPassResult;
    public sealed record Failure(string Reason) : SegmentPassResult;
}