namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing;

public sealed class CommandIterator
{
    private readonly string[] _tokens;
    private int _position;

    private CommandIterator(string[] tokens)
    {
        _tokens = tokens;
        _position = 0;
    }

    public static CommandIterator? Create(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return null;

        string[] tokens = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return tokens.Length == 0 ? null : new CommandIterator(tokens);
    }

    public bool HasNext => _position < _tokens.Length;

    public string Current => _tokens[_position];

    public string? MoveNext()
    {
        return HasNext ? _tokens[_position++] : null;
    }
}