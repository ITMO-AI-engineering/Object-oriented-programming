using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Tree;

public class TreeNavigateCommand : IApplicationCommand
{
    public TreeNavigateCommand(string path)
    {
        Path = path;
    }

    private string Path { get; }

    public void Execute(SessionContext context)
    {
        if (context.FileSystem == null || context.Root == null)
        {
            context.Output.WriteLine("Error: File system is not connected");
            return;
        }

        var resolver = new PathResolver(context.FileSystem);
        PathResolutionResult result = resolver.ResolveDirectory(context.Root, context.CurrentLocalPath, Path);

        switch (result)
        {
            case PathResolutionResult.Success success:
                LocalPathResult localResult = resolver.ToLocalPath(context.Root, success.Path);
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
