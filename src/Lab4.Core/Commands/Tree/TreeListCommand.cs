using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Rendering;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Tree;

public class TreeListCommand : IApplicationCommand
{
    private readonly ITreeRenderer _renderer;

    public TreeListCommand(int depth, ITreeRenderer renderer)
    {
        Depth = depth > 0 ? depth : 1;
        _renderer = renderer;
    }

    private int Depth { get; }

    public void Execute(SessionContext context)
    {
        IFileSystem fileSystem = context.FileSystem ?? new LocalFileSystem();
        AbsolutePath connectionRoot = context.ConnectionRoot ?? new AbsolutePath("/");

        var resolver = new PathResolver(fileSystem);

        PathResolutionResult result =
            resolver.ResolveDirectory(connectionRoot, context.CurrentLocalPath, ".");

        if (result is not PathResolutionResult.Success success)
        {
            context.Output.WriteLine("Directory does not exist");
            return;
        }

        string output = _renderer.Render(fileSystem, success.Path.Value, Depth);
        context.Output.WriteLine(output);
    }
}
