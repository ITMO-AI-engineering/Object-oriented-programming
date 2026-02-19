using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Abstractions;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Factories;

public class FileSystemFactoryProvider : IFileSystemFactoryProvider
{
    private readonly IEnumerable<IFileSystemFactory> _factories;

    public FileSystemFactoryProvider(IEnumerable<IFileSystemFactory> factories)
    {
        _factories = factories;
    }

    public IFileSystem Create(string mode, string rootPath)
    {
        string normalizedMode = mode.ToLowerInvariant();

        IFileSystemFactory factory = _factories.FirstOrDefault(f =>
                                         f.Mode.Equals(normalizedMode, StringComparison.InvariantCultureIgnoreCase)) ?? throw new InvalidOperationException();

        return factory.Create(rootPath);
    }
}