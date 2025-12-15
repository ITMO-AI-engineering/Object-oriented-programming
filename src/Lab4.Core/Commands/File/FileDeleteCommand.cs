using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.File;

public class FileDeleteCommand : IApplicationCommand
{
    public FileDeleteCommand(string path)
    {
        Path = path;
    }

    private string Path { get; }

    public void Execute(SessionContext context)
    {
        IFileSystem fileSystem = context.FileSystem ?? new LocalFileSystem();
        AbsolutePath connectionRoot = context.ConnectionRoot ?? new AbsolutePath("/");

        var resolver = new PathResolver(fileSystem);
        PathResolutionResult result = resolver.ResolveFile(connectionRoot, context.CurrentLocalPath, Path);
        var success = (PathResolutionResult.Success)result;
        fileSystem.DeleteFile(success.Path.Value);
    }
}