namespace Itmo.ObjectOrientedProgramming.Lab2.Models;

public record MessageBody
{
    public MessageBody(string? value)
    {
        Value = value ?? string.Empty;
    }

    public string Value { get; }
}
