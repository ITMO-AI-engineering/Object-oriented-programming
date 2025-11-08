namespace Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;

public record Distance
{
    private double Value { get; }

    public Distance(double value)
    {
        if (value < 0)
            throw new ArgumentOutOfRangeException(nameof(value), "Расстояние < 0");

        Value = value;
    }

    public static Distance Zero => new(0);

    public static Distance operator +(Distance a, Distance b) => new(a.Value + b.Value);

    public static Distance operator -(Distance a, Distance b) => new(a.Value - b.Value);

    public static bool operator <=(Distance a, Distance b) => a.Value <= b.Value;
    public static bool operator >=(Distance a, Distance b) => a.Value >= b.Value;
    public static bool operator >(Distance a, Distance b) => a.Value > b.Value;
    public static bool operator <(Distance a, Distance b) => a.Value < b.Value;
}