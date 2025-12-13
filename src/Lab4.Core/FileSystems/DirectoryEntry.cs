namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;

public sealed class DirectoryEntry : FileSystemEntry
{
    public DirectoryEntry(string name, string path)
        : base(name, path)
    {
    }
}
