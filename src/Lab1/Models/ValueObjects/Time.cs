namespace Time;

public record Time(double Value)
{
    public static Time Zero => new(0);
    public static Time operator +(Time a, Time b) => new(a.Value + b.Value);
}