namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Rendering;

public class ConsoleFileRenderer : IFileRenderer
{
    public void Render(string content)
    {
        Console.WriteLine(content);
    }
}
