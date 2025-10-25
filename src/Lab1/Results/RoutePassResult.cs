using Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab1.Results;
public abstract record RoutePassResult
{
    public sealed record Success(Time Time) : RoutePassResult;
    public sealed record Failure(string Reason) : RoutePassResult;
}