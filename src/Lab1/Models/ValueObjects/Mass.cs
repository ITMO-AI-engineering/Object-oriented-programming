namespace Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;

public record Mass
{
    public double Value { get; }
    public Mass(double value)
    {
        if (value <= 0) throw new ArgumentOutOfRangeException(nameof(value), "Масса < 0");
        Value = value;
    }
}