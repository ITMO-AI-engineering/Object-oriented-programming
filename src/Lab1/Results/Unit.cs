namespace Itmo.ObjectOrientedProgramming.Lab1.Results;

public record Unit
{
    public static Unit Value { get; } = new();
    private Unit() { }
}