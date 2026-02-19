namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Abstractions;

public interface IFileSystemFactoryProvider
{
    IFileSystem Create(string mode, string rootPath);
}