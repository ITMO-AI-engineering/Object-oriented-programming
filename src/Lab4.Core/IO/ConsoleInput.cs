namespace Itmo.ObjectOrientedProgramming.Lab4.Core.IO;

public class ConsoleInput : IInput
{
    public string? ReadLine()
    {
        return Console.ReadLine();
    }
}