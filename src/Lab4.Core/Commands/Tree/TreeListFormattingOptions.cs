namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Tree;

public class TreeListFormattingOptions
{
    public TreeListFormattingOptions(string directoryPrefix, string filePrefix, string indent)
    {
        DirectoryPrefix = directoryPrefix;
        FilePrefix = filePrefix;
        Indent = indent;
    }

    public string DirectoryPrefix { get; }

    public string FilePrefix { get; }

    public string Indent { get; }
}
