using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.File;

public sealed class FileShowCommand : IApplicationCommand
{
    private readonly string _path;

    public FileShowCommand(string path)
    {
        _path = path;
    }

    public CommandExecutionResult Execute(SessionContext context)
    {
        if (!context.IsConnected || context.FileSystem is null || context.Root is null)
            return new CommandExecutionResult.Failure();

        var resolver = new PathResolver(context.FileSystem);

        PathResolutionResult result = resolver.ResolveFile(context.Root, context.CurrentLocalPath, _path, true);

        if (result is not PathResolutionResult.Success success)
            return new CommandExecutionResult.Failure();

        string content = context.FileSystem.ReadAllText(success.Path.Value);

        return new CommandExecutionResult.Success(content);
    }
}