namespace Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;

public record Acceleration(double MetersPerSecondSquared)
{
    public static Acceleration Zero => new(0);
}