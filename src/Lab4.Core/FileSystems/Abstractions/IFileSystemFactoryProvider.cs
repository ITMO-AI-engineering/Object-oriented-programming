using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Result;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Abstractions;

public interface IFileSystemFactoryProvider
{
    FileSystemCreationResult Create(string mode, string rootPath);
}