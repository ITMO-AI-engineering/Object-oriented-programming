namespace Speed;

public record Speed(double Value)
{
    public static Speed Zero => new(0);
    public static Speed operator +(Speed a, Speed b) => new(a.Value + b.Value);
    public static Speed operator -(Speed a, Speed b) => new(a.Value - b.Value);
    public static bool operator >(Speed a, Speed b) => a.Value > b.Value;
    public static bool operator <(Speed a, Speed b) => a.Value < b.Value;
    public static bool operator >=(Speed a, Speed b) => a.Value >= b.Value;
    public static bool operator <=(Speed a, Speed b) => a.Value <= b.Value;
}