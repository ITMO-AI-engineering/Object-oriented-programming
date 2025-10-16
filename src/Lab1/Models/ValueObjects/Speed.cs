namespace Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;

public record Speed(double MetersPerSecond)
{
    public static Speed Zero => new(0);
    
    public static Speed operator +(Speed a, Speed b) => new(a.MetersPerSecond + b.MetersPerSecond);
    public static Speed operator -(Speed a, Speed b) => new(a.MetersPerSecond - b.MetersPerSecond);
    public static bool operator >(Speed a, Speed b) => a.MetersPerSecond > b.MetersPerSecond;
    public static bool operator <(Speed a, Speed b) => a.MetersPerSecond < b.MetersPerSecond;
    public static bool operator >=(Speed a, Speed b) => a.MetersPerSecond >= b.MetersPerSecond;
    public static bool operator <=(Speed a, Speed b) => a.MetersPerSecond <= b.MetersPerSecond;
}