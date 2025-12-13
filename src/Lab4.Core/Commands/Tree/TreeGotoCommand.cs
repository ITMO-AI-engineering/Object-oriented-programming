using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Tree;

public class TreeGotoCommand : IApplicationCommand
{
    public TreeGotoCommand(string path)
    {
        Path = path;
    }

    private string Path { get; }

    public void Execute(SessionContext context)
    {
        IFileSystem fileSystem = context.FileSystem ?? new LocalFileSystem();
        AbsolutePath connectionRoot = context.Root ?? new AbsolutePath("/");

        var resolver = new PathResolver(fileSystem);
        PathResolutionResult result = resolver.ResolveDirectory(connectionRoot, context.CurrentLocalPath, Path);

        switch (result)
        {
            case PathResolutionResult.Success success:
                LocalPathResult localResult = resolver.ToLocalPath(connectionRoot, success.Path);
                HandleLocalPathResult(context, localResult);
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

    private static void HandleLocalPathResult(SessionContext context, LocalPathResult localResult)
    {
        switch (localResult)
        {
            case LocalPathResult.Success localSuccess:
                context.SetLocalPath(localSuccess.Path);
                context.Output.WriteLine($"Current directory: {localSuccess.Path}");
                break;
            case LocalPathResult.OutsideRoot outsideRoot:
                context.Output.WriteLine($"Error: {outsideRoot.Message}");
                break;
            default:
                context.Output.WriteLine("Error: Failed to convert to local path");
                break;
        }
    }
}