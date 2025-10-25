namespace Acceleration;

public record Acceleration(double Value)
{
    public static Acceleration Zero => new(0);
}