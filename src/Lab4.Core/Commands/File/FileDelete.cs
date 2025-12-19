using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.File;

public class FileDelete : IApplicationCommand
{
    public FileDelete(string path)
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
        PathResolutionResult result = resolver.ResolveFile(root, context.CurrentLocalPath, Path);
        var success = (PathResolutionResult.Success)result;
        fileSystem.DeleteFile(success.Path.Value);
    }
}