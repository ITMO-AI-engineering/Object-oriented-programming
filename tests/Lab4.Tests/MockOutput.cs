using Itmo.ObjectOrientedProgramming.Lab4.Core.IO;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests;

public class MockOutput : IOutput
{
    private readonly List<string> _messages = new();

    public IReadOnlyList<string> Messages => _messages.AsReadOnly();

    public void WriteLine(string message)
    {
        _messages.Add(message);
    }

    public void Clear()
    {
        _messages.Clear();
    }
}
