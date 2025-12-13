using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Rendering;

public class TreeRenderer : ITreeRenderer
{
    private readonly TreeRenderingOptions _options;

    public TreeRenderer(TreeRenderingOptions options)
    {
        _options = options;
    }

    public string Render(IFileSystem fileSystem, string rootPath, int maxDepth)
    {
        var visitor = new ConsoleTreeVisitor(_options, fileSystem, maxDepth);

        foreach (FileSystemEntry entry in fileSystem.EnumerateDirectory(rootPath))
        {
            entry.Accept(visitor, 0);
        }

        return visitor.Result;
    }
}