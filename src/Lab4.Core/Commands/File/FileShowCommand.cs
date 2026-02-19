using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths.Results;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Rendering;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.File;

public class FileShowCommand : IApplicationCommand
{
    private readonly string _path;
    private readonly IFileRenderer _renderer;

    public FileShowCommand(string path, IFileRenderer renderer)
    {
        _path = path;
        _renderer = renderer;
    }

    public CommandExecutionResult Execute(SessionContext context)
    {
        if (!context.IsConnected || context.FileSystem is null || context.Root is null)
            return new CommandExecutionResult.Failure();

        var resolver = new PathResolver(context.FileSystem);

        PathResolutionResult result =
            resolver.ResolveFile(context.Root, context.CurrentLocalPath, _path, true);

        if (result is not PathResolutionResult.Success success)
            return new CommandExecutionResult.Failure();

        string content = context.FileSystem.ReadAllText(success.Path.Value);

        string rendered = _renderer.Render(content);

        context.Output.WriteLine(rendered);

        return new CommandExecutionResult.Success();
    }
}