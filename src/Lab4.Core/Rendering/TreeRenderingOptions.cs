namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Rendering;

public sealed class TreeRenderingOptions
{
    public TreeRenderingOptions(string directoryPrefix, string filePrefix, string indent)
    {
        DirectoryPrefix = directoryPrefix;
        FilePrefix = filePrefix;
        Indent = indent;
    }

    public string DirectoryPrefix { get; }

    public string FilePrefix { get; }

    public string Indent { get; }
}