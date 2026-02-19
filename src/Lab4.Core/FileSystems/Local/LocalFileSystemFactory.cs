using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Abstractions;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Local;

public class LocalFileSystemFactory : IFileSystemFactory
{
    public string Mode => "local";

    public IFileSystem Create(string rootPath)
    {
        return new LocalFileSystem(rootPath);
    }
}