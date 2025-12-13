using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Rendering;

public interface ITreeRenderer
{
    string Render(IFileSystem fileSystem, string rootPath, int maxDepth);
}