using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Entries;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Rendering.Visitors;

public interface IFileVisitor
{
    void VisitFile(FileEntry file);

    void VisitDirectory(DirectoryEntry directory);
}