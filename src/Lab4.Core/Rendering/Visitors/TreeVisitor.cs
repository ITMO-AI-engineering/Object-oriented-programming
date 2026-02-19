using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Entries;
using System.Text;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Rendering.Visitors;

public sealed class TreeVisitor : IFileVisitor
{
    private readonly StringBuilder _builder = new();
    private readonly TreeRenderingOptions _options;
    private readonly IFileSystem _fileSystem;
    private readonly int _maxDepth;

    private int _currentDepth;

    public TreeVisitor(TreeRenderingOptions options, IFileSystem fileSystem, int maxDepth)
    {
        _options = options;
        _fileSystem = fileSystem;
        _maxDepth = maxDepth;
    }

    public string Result => _builder.ToString();

    public void VisitFile(FileEntry file)
    {
        Append(_options.FilePrefix, file.Name);
    }

    public void VisitDirectory(DirectoryEntry directory)
    {
        Append(_options.DirectoryPrefix, directory.Name);

        if (_currentDepth + 1 >= _maxDepth)
            return;

        _currentDepth++;

        foreach (IFileSystemEntry entry in _fileSystem.EnumerateDirectory(directory.Path))
        {
            entry.Accept(this);
        }

        _currentDepth--;
    }

    private void Append(string prefix, string name)
    {
        string indent =
            string.Concat(Enumerable.Repeat(_options.Indent, _currentDepth));

        _builder.Append(indent);
        _builder.Append(prefix);
        _builder.Append(' ');
        _builder.AppendLine(name);
    }
}