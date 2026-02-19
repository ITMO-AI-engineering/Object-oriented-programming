using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.File;

public sealed class FileDeleteCommand : IApplicationCommand
{
    private readonly string _path;

    public FileDeleteCommand(string path)
    {
        _path = path;
    }

    public CommandExecutionResult Execute(SessionContext context)
    {
        if (!context.IsConnected || context.FileSystem is null || context.Root is null)
            return new CommandExecutionResult.Failure();

        var resolver = new PathResolver(context.FileSystem);

        PathResolutionResult result =
            resolver.ResolveFile(context.Root, context.CurrentLocalPath, _path, mustExist: true);

        if (result is not PathResolutionResult.Success fileSuccess)
            return new CommandExecutionResult.Failure();

        context.FileSystem.DeleteFile(fileSuccess.Path.Value);

        return new CommandExecutionResult.Success();
    }
}