using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Rendering.Visitors;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Entries;

public sealed class DirectoryEntry : IFileSystemEntry
{
    public DirectoryEntry(string name, string path)
    {
        Name = name;
        Path = path;
    }

    public string Name { get; }

    public string Path { get; }

    public void Accept(IFileVisitor visitor)
    {
        visitor.VisitDirectory(this);
    }
}