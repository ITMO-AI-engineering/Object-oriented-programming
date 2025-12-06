namespace Itmo.ObjectOrientedProgramming.Lab3.States;

public readonly struct Attack
{
    public Attack(int value)
    {
        if (value < 0)
            throw new ArgumentException("Attack cannot be negative", nameof(value));

        Value = value;
    }

    public int Value { get; }

    public Attack IncreaseBy(int delta)
    {
        int newValue = Math.Max(0, Value + delta);
        return new Attack(newValue);
    }

    public Attack SetValue(int value)
    {
        if (value < 0)
            throw new ArgumentException("Attack cannot be negative", nameof(value));

        return new Attack(value);
    }

    public static implicit operator int(Attack attack) => attack.Value;

    public static implicit operator Attack(int value) => new Attack(value);
}