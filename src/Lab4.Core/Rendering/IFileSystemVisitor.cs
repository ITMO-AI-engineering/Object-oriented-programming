using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Rendering;

public interface IFileSystemVisitor
{
    void VisitFile(FileEntry file, int depth);

    void VisitDirectory(DirectoryEntry directory, int depth);
}