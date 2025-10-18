namespace Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;

public record Distance
{
    public double Value { get; }

    public Distance(double value)
    {
        if (value < 0) throw new ArgumentOutOfRangeException(nameof(value), "Растояние не должно быть отрицательным");
        Value = value;
    }

    public static Distance Zero => new(0);

    public static Distance operator +(Distance a, Distance b) => new(a.Value + b.Value);

    public static Distance operator -(Distance a, Distance b)
    {
        double result = a.Value - b.Value;
        if (result < 0) throw new InvalidOperationException("Расстояние не должно быть отрицательным");
        return new(result);
    }

    public static bool operator <=(Distance a, Distance b) => a.Value <= b.Value;
    public static bool operator >=(Distance a, Distance b) => a.Value >= b.Value;
    public static bool operator >(Distance a, Distance b) => a.Value > b.Value;
    public static bool operator <(Distance a, Distance b) => a.Value < b.Value;
}