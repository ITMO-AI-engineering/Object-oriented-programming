using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths.Results;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Rendering;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Rendering.Visitors;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Tree;

public class TreeListCommand : IApplicationCommand
{
    private readonly int _depth;
    private readonly ITreeRenderer _renderer;

    public TreeListCommand(int depth, ITreeRenderer renderer)
    {
        _depth = depth <= 0 ? 1 : depth;
        _renderer = renderer;
    }

    public CommandExecutionResult Execute(SessionContext context)
    {
        if (!context.IsConnected || context.FileSystem is null || context.Root is null)
        {
            return new CommandExecutionResult.Failure();
        }

        var resolver = new PathResolver(context.FileSystem);

        PathResolutionResult result = resolver.ResolveDirectory(context.Root, context.CurrentLocalPath, ".");

        if (result is not PathResolutionResult.Success success)
            return new CommandExecutionResult.Failure();

        var visitor = new TreeVisitor(
            _renderer.Options,
            context.FileSystem,
            _depth);

        foreach (IFileSystemEntry entry in context.FileSystem.EnumerateDirectory(success.Path.Value))
        {
            entry.Accept(visitor);
        }

        string output = _renderer.Render(context.FileSystem, success.Path.Value, _depth);

        context.Output.WriteLine(output);

        return new CommandExecutionResult.Success();
    }
}