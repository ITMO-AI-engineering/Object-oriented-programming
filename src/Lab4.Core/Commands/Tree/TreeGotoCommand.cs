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
        AbsolutePath connectionRoot = context.ConnectionRoot ?? new AbsolutePath("/");

        var resolver = new PathResolver(fileSystem);

        PathResolutionResult result =
            resolver.ResolveDirectory(connectionRoot, context.CurrentLocalPath, Path);

        if (result is not PathResolutionResult.Success success)
        {
            context.Output.WriteLine("Directory does not exist");
            return;
        }

        LocalPathResult localResult = resolver.ToLocalPath(connectionRoot, success.Path);
        var localSuccess = (LocalPathResult.Success)localResult;

        context.SetLocalPath(localSuccess.Path);
        context.Output.WriteLine($"Current directory: {localSuccess.Path}");
    }
}
