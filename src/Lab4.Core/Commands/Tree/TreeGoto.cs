using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Tree;

public class TreeGoto : IApplicationCommand
{
    public TreeGoto(string path)
    {
        Path = path;
    }

    private string Path { get; }

    public void Execute(SessionContext context)
    {
        if (!context.IsConnected ||
            context.FileSystem is not { } fileSystem ||
            context.Root is not { } root)
        {
            context.Output.WriteLine("Not connected");
            return;
        }

        var resolver = new PathResolver(fileSystem);

        PathResolutionResult result =
            resolver.ResolveDirectory(root, context.CurrentLocalPath, Path);

        if (result is not PathResolutionResult.Success success)
        {
            context.Output.WriteLine("Directory does not exist");
            return;
        }

        LocalPathResult localResult = resolver.ToLocalPath(root, success.Path);
        var localSuccess = (LocalPathResult.Success)localResult;

        context.SetLocalPath(localSuccess.Path);
        context.Output.WriteLine("Current directory: " + localSuccess.Path);
    }
}
