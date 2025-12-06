namespace Itmo.ObjectOrientedProgramming.Lab3.States;

public readonly struct Health
{
    public Health(int value)
    {
        if (value < 0)
            throw new ArgumentException("Health cannot be negative", nameof(value));

        Value = value;
    }

    public int Value { get; }

    public Health IncreaseBy(int delta)
    {
        int newValue = Math.Max(0, Value + delta);
        return new Health(newValue);
    }

    public Health DecreaseBy(int delta)
    {
        int newValue = Math.Max(0, Value - delta);
        return new Health(newValue);
    }

    public Health SetValue(int value)
    {
        if (value < 0)
            throw new ArgumentException("Health cannot be negative", nameof(value));

        return new Health(value);
    }

    public bool IsAlive => Value > 0;

    public static implicit operator int(Health health) => health.Value;

    public static implicit operator Health(int value) => new Health(value);
}