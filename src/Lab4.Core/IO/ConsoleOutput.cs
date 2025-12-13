namespace Itmo.ObjectOrientedProgramming.Lab4.Core.IO;

public class ConsoleOutput : IOutput
{
    public void WriteLine(string message)
    {
        Console.WriteLine(message);
    }
}
