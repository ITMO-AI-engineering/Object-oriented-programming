namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing;

public class CommandIterator
{
    private readonly string[] _tokens;
    private int _position;

    private CommandIterator(string[] tokens)
    {
        _tokens = tokens;
        _position = 0;
    }

    public bool HasNext => _position < _tokens.Length;

    public string? Current => _position < _tokens.Length ? _tokens[_position] : null;

    public static CommandIteratorResult TryCreate(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return new CommandIteratorResult.Empty();

        string[] tokens = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (tokens.Length == 0)
            return new CommandIteratorResult.Empty();

        return new CommandIteratorResult.Success(new CommandIterator(tokens));
    }

    public string? MoveNext()
    {
        if (!HasNext) return null;
        return _tokens[_position++];
    }

    public string? Peek()
    {
        return Current;
    }

    public string? PeekAt(int offset)
    {
        int index = _position + offset;
        return index < _tokens.Length ? _tokens[index] : null;
    }

    public void Reset()
    {
        _position = 0;
    }
}