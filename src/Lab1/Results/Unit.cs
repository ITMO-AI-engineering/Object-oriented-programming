namespace Unit;

public record Unit
{
    public static Unit Value { get; } = new();
    private Unit() { }
}