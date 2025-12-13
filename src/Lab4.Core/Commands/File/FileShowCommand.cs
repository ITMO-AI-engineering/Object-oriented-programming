using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Rendering;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.File;

public class FileShowCommand : IApplicationCommand
{
    public FileShowCommand(string path, IFileRenderer renderer)
    {
        Path = path;
        Renderer = renderer;
    }

    private string Path { get; }

    private IFileRenderer Renderer { get; }

    public void Execute(SessionContext context)
    {
        if (context.FileSystem == null || context.Root == null)
        {
            context.Output.WriteLine("Error: File system is not connected");
            return;
        }

        var resolver = new PathResolver(context.FileSystem);
        PathResolutionResult result = resolver.ResolveFile(context.Root, context.CurrentLocalPath, Path);

        switch (result)
        {
            case PathResolutionResult.Success success:
                string content = context.FileSystem.ReadAllText(success.Path.Value);
                Renderer.Render(content);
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