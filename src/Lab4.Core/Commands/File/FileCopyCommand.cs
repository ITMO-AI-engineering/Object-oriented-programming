using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.File;

public class FileCopyCommand : IApplicationCommand
{
    public FileCopyCommand(string sourcePath, string destinationPath)
    {
        SourcePath = sourcePath;
        DestinationPath = destinationPath;
    }

    private string SourcePath { get; }

    private string DestinationPath { get; }

    public void Execute(SessionContext context)
    {
        IFileSystem fileSystem = context.FileSystem ?? new LocalFileSystem();
        AbsolutePath connectionRoot = context.ConnectionRoot ?? new AbsolutePath("/");

        var resolver = new PathResolver(fileSystem);

        PathResolutionResult sourceResult = resolver.ResolveFile(connectionRoot, context.CurrentLocalPath, SourcePath);
        if (sourceResult is not PathResolutionResult.Success sourceSuccess)
        {
            context.Output.WriteLine("Source file not found");
            return;
        }

        PathResolutionResult destResult = resolver.ResolveDirectory(connectionRoot, context.CurrentLocalPath, DestinationPath);
        if (destResult is not PathResolutionResult.Success destSuccess)
        {
            context.Output.WriteLine("Destination directory not found");
            return;
        }

        fileSystem.CopyFile(sourceSuccess.Path.Value, destSuccess.Path.Value);
    }
}
