namespace Itmo.ObjectOrientedProgramming.Lab2.Models;

public record MessageHeader
{
    public MessageHeader(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Header cannot consist only of whitespace", nameof(value));
        }

        Value = value;
    }

    public string Value { get; }
}
