namespace Itmo.ObjectOrientedProgramming.Lab1.Models.ValueObjects;

public record Distance(double Meters)
{
    public static Distance Zero => new(0);
    
    public static Distance operator +(Distance a, Distance b) => new(a.Meters + b.Meters);
    public static Distance operator -(Distance a, Distance b) => new(a.Meters - b.Meters);
    public static bool operator <=(Distance a, Distance b) => a.Meters <= b.Meters;
    public static bool operator >=(Distance a, Distance b) => a.Meters >= b.Meters;
    public static bool operator >(Distance a, Distance b) => a.Meters > b.Meters;
    public static bool operator <(Distance a, Distance b) => a.Meters < b.Meters;
}