namespace Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;

public record Acceleration(double Value)
{
    public static Acceleration Zero => new(0);
}