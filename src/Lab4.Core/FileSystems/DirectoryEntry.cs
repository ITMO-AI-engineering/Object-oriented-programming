using Itmo.ObjectOrientedProgramming.Lab4.Core.Rendering;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;

public sealed class DirectoryEntry : FileSystemEntry
{
    public DirectoryEntry(string name, string path)
        : base(name, path)
    {
    }

    public override void Accept(IFileSystemVisitor visitor, int depth)
    {
        visitor.VisitDirectory(this, depth);
    }
}