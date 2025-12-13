using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using System.Text;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Rendering;

public class ConsoleTreeVisitor : IFileSystemVisitor
{
    private readonly StringBuilder _builder;
    private readonly TreeRenderingOptions _options;
    private readonly IFileSystem _fileSystem;
    private readonly int _maxDepth;

    public ConsoleTreeVisitor(TreeRenderingOptions options, IFileSystem fileSystem, int maxDepth)
    {
        _options = options;
        _fileSystem = fileSystem;
        _maxDepth = maxDepth;
        _builder = new StringBuilder();
    }

    public string Result => _builder.ToString();

    public void VisitFile(FileEntry file, int depth)
    {
        AppendEntry(_options.FilePrefix, file.Name, depth);
    }

    public void VisitDirectory(DirectoryEntry directory, int depth)
    {
        AppendEntry(_options.DirectoryPrefix, directory.Name, depth);

        if (depth + 1 < _maxDepth)
        {
            foreach (FileSystemEntry child in _fileSystem.EnumerateDirectory(directory.Path))
            {
                child.Accept(this, depth + 1);
            }
        }
    }

    private void AppendEntry(string prefix, string name, int depth)
    {
        string indent = string.Concat(Enumerable.Repeat(_options.Indent, depth));
        _builder.Append(indent);
        _builder.Append(prefix);
        _builder.Append(' ');
        _builder.AppendLine(name);
    }
}