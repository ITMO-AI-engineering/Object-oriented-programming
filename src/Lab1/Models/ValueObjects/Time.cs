namespace Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;

public record Time(double Value)
{
    public static Time Zero => new(0);
    public static Time operator +(Time a, Time b) => new(a.Value + b.Value);
}