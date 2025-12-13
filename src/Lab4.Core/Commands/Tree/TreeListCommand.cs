using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Rendering;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Tree;

public class TreeListCommand : IApplicationCommand
{
    private readonly ITreeRenderer _renderer;

    public TreeListCommand(int depth, ITreeRenderer renderer)
    {
        Depth = depth > 0 ? depth : 1;
        _renderer = renderer;
    }

    private int Depth { get; }

    public void Execute(SessionContext context)
    {
        IFileSystem fileSystem = context.FileSystem ?? new LocalFileSystem();
        AbsolutePath connectionRoot = context.Root ?? new AbsolutePath("/");

        var resolver = new PathResolver(fileSystem);
        PathResolutionResult result = resolver.ResolveDirectory(connectionRoot, context.CurrentLocalPath, ".");

        switch (result)
        {
            case PathResolutionResult.Success success:
                string output = _renderer.Render(fileSystem, success.Path.Value, Depth);
                context.Output.WriteLine(output);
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
}