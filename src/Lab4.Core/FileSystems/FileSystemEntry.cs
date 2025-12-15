using Itmo.ObjectOrientedProgramming.Lab4.Core.Rendering;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;

public abstract class FileSystemEntry
{
    protected FileSystemEntry(string name, string path)
    {
        Name = name;
        Path = path;
    }

    public string Name { get; }

    public string Path { get; }

    public abstract void Accept(IFileSystemVisitor visitor, int depth);
}