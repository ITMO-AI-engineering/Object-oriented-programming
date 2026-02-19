using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.File;

public sealed class FileMoveCommand : IApplicationCommand
{
    private readonly string _sourcePath;
    private readonly string _destinationPath;

    public FileMoveCommand(string sourcePath, string destinationPath)
    {
        _sourcePath = sourcePath;
        _destinationPath = destinationPath;
    }

    public CommandExecutionResult Execute(SessionContext context)
    {
        if (!context.IsConnected || context.FileSystem is null || context.Root is null)
            return new CommandExecutionResult.Failure();

        var resolver = new PathResolver(context.FileSystem);

        PathResolutionResult result =
            resolver.ResolveFile(context.Root, context.CurrentLocalPath, _sourcePath, true);

        if (result is not PathResolutionResult.Success sourceSuccess || !context.FileSystem.FileExists(sourceSuccess.Path.Value))
            return new CommandExecutionResult.Failure();

        PathResolutionResult destinationDirResult =
            resolver.ResolveDirectory(context.Root, context.CurrentLocalPath, _destinationPath);

        if (destinationDirResult is not PathResolutionResult.Success destSuccess)
            return new CommandExecutionResult.Failure();

        context.FileSystem.MoveFile(sourceSuccess.Path.Value, destSuccess.Path.Value);

        return new CommandExecutionResult.Success();
    }
}