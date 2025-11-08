namespace Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;

public record Precision
{
    public double Value { get; }

    public Precision(double value)
    {
        if (value <= 0)
            throw new ArgumentOutOfRangeException(nameof(value), "Точность < 0");
        Value = value;
    }
}