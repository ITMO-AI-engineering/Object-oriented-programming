namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing;

public class CommandIterator
{
    private readonly string[] _tokens;
    private int _index;

    public CommandIterator(string[] tokens)
    {
        _tokens = tokens;
        _index = 0;
    }

    public bool HasNext => _index < _tokens.Length;

    public string Peek()
    {
        return _index < _tokens.Length ? _tokens[_index] : string.Empty;
    }

    public string MoveNext()
    {
        if (_index >= _tokens.Length)
            return string.Empty;
        return _tokens[_index++];
    }
}
