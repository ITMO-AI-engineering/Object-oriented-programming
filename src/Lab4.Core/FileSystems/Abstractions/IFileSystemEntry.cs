using Itmo.ObjectOrientedProgramming.Lab4.Core.Rendering.Visitors;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Abstractions;

public interface IFileSystemEntry
{
    void Accept(IFileVisitor visitor);
}