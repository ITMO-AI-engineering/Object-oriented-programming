using Itmo.ObjectOrientedProgramming.Lab4.Core.IO;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation;

public sealed class ConsoleOutput : IOutput
{
    public void WriteLine(string message)
    {
        Console.WriteLine(message);
    }
}