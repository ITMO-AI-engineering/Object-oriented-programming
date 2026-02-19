using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Tree;

public class TreeGotoCommand : IApplicationCommand
{
    private readonly string _path;

    public TreeGotoCommand(string path)
    {
        _path = path;
    }

    public CommandExecutionResult Execute(SessionContext context)
    {
        if (!context.IsConnected || context.FileSystem is null || context.Root is null)
        {
            return new CommandExecutionResult.Failure();
        }

        var resolver = new PathResolver(context.FileSystem);

        PathResolutionResult result = resolver.ResolveDirectory(context.Root, context.CurrentLocalPath, _path);

        if (result is not PathResolutionResult.Success success)
            return new CommandExecutionResult.Failure();

        LocalPathResult local = resolver.ToLocalPath(context.Root, success.Path);

        if (local is not LocalPathResult.Success localSuccess)
            return new CommandExecutionResult.Failure();

        context.SetLocalPath(localSuccess.Path);

        return new CommandExecutionResult.Success();
    }
}