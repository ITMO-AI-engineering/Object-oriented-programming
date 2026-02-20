using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Result;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Factories;

public class FileSystemFactoryProvider : IFileSystemFactoryProvider
{
    private readonly IEnumerable<IFileSystemFactory> _factories;

    public FileSystemFactoryProvider(IEnumerable<IFileSystemFactory> factories)
    {
        _factories = factories;
    }

    public FileSystemCreationResult Create(string mode, string rootPath)
    {
        IFileSystemFactory? factory = _factories.FirstOrDefault(f =>
                f.Mode.Equals(mode, StringComparison.OrdinalIgnoreCase));

        if (factory is null)
            return new FileSystemCreationResult.Failure();

        return new FileSystemCreationResult.Success(
            factory.Create(rootPath));
    }
}