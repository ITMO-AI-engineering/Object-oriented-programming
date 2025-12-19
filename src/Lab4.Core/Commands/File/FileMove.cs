using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.File;

public class FileMove : IApplicationCommand
{
    public FileMove(string sourcePath, string destinationPath)
    {
        SourcePath = sourcePath;
        DestinationPath = destinationPath;
    }

    private string SourcePath { get; }

    private string DestinationPath { get; }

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

        PathResolutionResult sourceResult = resolver.ResolveFile(root, context.CurrentLocalPath, SourcePath);
        if (sourceResult is not PathResolutionResult.Success sourceSuccess)
        {
            context.Output.WriteLine("Source file not found");
            return;
        }

        PathResolutionResult destResult = resolver.ResolveDirectory(root, context.CurrentLocalPath, DestinationPath);
        if (destResult is not PathResolutionResult.Success destSuccess)
        {
            context.Output.WriteLine("Destination directory not found");
            return;
        }

        fileSystem.MoveFile(sourceSuccess.Path.Value, destSuccess.Path.Value);
    }
}
