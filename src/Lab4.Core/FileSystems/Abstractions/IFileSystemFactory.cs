namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Abstractions;

public interface IFileSystemFactory
{
    string Mode { get; }

    IFileSystem Create(string rootPath);
}