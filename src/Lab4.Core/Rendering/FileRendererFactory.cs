namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Rendering;

public static class FileRendererFactory
{
    public static IFileRenderer Create(string mode)
    {
        if (string.Equals(mode, "console", StringComparison.OrdinalIgnoreCase))
            return new ConsoleFileRenderer();

        throw new InvalidOperationException();
    }
}