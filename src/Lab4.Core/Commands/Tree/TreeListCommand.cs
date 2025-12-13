using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;
using System.Text;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Tree;

public class TreeListCommand : IApplicationCommand
{
    public TreeListCommand(int depth, TreeListFormattingOptions formattingOptions)
    {
        Depth = depth;
        FormattingOptions = formattingOptions;
    }

    private int Depth { get; }

    private TreeListFormattingOptions FormattingOptions { get; }

    public void Execute(SessionContext context)
    {
        if (context.FileSystem == null || context.Root == null)
        {
            context.Output.WriteLine("Error: File system is not connected");
            return;
        }

        var resolver = new PathResolver(context.FileSystem);
        string currentPath = string.IsNullOrWhiteSpace(context.CurrentLocalPath) ? "." : context.CurrentLocalPath;
        PathResolutionResult result = resolver.ResolveDirectory(context.Root, context.CurrentLocalPath, currentPath);

        switch (result)
        {
            case PathResolutionResult.Success success:
                var builder = new StringBuilder();
                PrintDirectory(context.FileSystem, success.Path.Value, 0, builder);
                context.Output.WriteLine(builder.ToString());
                break;

            case PathResolutionResult.DirectoryNotFound notFound:
                context.Output.WriteLine($"Error: {notFound.Message}");
                break;

            case PathResolutionResult.OutsideRoot outsideRoot:
                context.Output.WriteLine($"Error: {outsideRoot.Message}");
                break;

            case PathResolutionResult.InvalidPath invalidPath:
                context.Output.WriteLine($"Error: {invalidPath.Message}");
                break;

            default:
                context.Output.WriteLine("Error: Failed to resolve path");
                break;
        }
    }

    private void PrintDirectory(IFileSystem fileSystem, string path, int level, StringBuilder builder)
    {
        if (level >= Depth)
            return;

        IEnumerable<FileSystemEntry> entries = fileSystem.EnumerateDirectory(path);

        foreach (FileSystemEntry entry in entries)
        {
            string indent = string.Concat(Enumerable.Repeat(FormattingOptions.Indent, level));
            string prefix = entry is DirectoryEntry ? FormattingOptions.DirectoryPrefix : FormattingOptions.FilePrefix;

            builder.Append(indent);
            builder.Append(prefix);
            builder.Append(' ');
            builder.AppendLine(entry.Name);

            if (entry is DirectoryEntry directoryEntry)
                PrintDirectory(fileSystem, directoryEntry.Path, level + 1, builder);
        }
    }
}
