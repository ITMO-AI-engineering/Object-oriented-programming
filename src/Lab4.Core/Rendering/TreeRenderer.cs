using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Entries;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Rendering.Visitors;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Rendering;

public class TreeRenderer : ITreeRenderer
{
    public TreeRenderer(TreeRenderingOptions options)
    {
        Options = options;
    }

    public TreeRenderingOptions Options { get; }

    public string Render(IFileSystem fileSystem, string rootPath, int maxDepth)
    {
        var visitor = new TreeVisitor(Options, fileSystem, maxDepth);

        var root = new DirectoryEntry(
            Path.GetFileName(rootPath),
            rootPath);

        root.Accept(visitor);

        return visitor.Result;
    }
}