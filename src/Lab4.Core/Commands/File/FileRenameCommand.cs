using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.File;

public sealed class FileRenameCommand : IApplicationCommand
{
    private readonly string _path;
    private readonly string _newName;

    public FileRenameCommand(string path, string newName)
    {
        _path = path;
        _newName = newName;
    }

    public CommandExecutionResult Execute(SessionContext context)
    {
        if (!context.IsConnected || context.FileSystem is null || context.Root is null || _newName.Contains('/', StringComparison.Ordinal) || _newName.Contains('\\', StringComparison.Ordinal))
            return new CommandExecutionResult.Failure();

        var resolver = new PathResolver(context.FileSystem);

        PathResolutionResult result =
            resolver.ResolveFile(context.Root, context.CurrentLocalPath, _path, true);

        if (result is not PathResolutionResult.Success fileSuccess || !context.FileSystem.FileExists(fileSuccess.Path.Value))
            return new CommandExecutionResult.Failure();

        context.FileSystem.RenameFile(fileSuccess.Path.Value, _newName);

        return new CommandExecutionResult.Success();
    }
}