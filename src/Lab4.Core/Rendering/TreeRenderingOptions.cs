namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Rendering;

public class TreeRenderingOptions
{
    public TreeRenderingOptions(string directoryPrefix, string filePrefix, string indent)
    {
        DirectoryPrefix = directoryPrefix ?? string.Empty;
        FilePrefix = filePrefix ?? string.Empty;
        Indent = indent ?? string.Empty;
    }

    public string DirectoryPrefix { get; }

    public string FilePrefix { get; }

    public string Indent { get; }
}