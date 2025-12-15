using Itmo.ObjectOrientedProgramming.Lab4.Core.IO;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests;

public class MockInput : IInput
{
    private readonly List<string> _lines = new();

    public IReadOnlyList<string> Lines => _lines.AsReadOnly();

    public void AddLine(string line)
    {
        _lines.Add(line);
    }

    public string? ReadLine()
    {
        if (_lines.Count == 0)
            return null;

        string line = _lines[0];
        _lines.RemoveAt(0);
        return line;
    }

    public void Clear()
    {
        _lines.Clear();
    }
}

