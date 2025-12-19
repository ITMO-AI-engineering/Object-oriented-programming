using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Rendering;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.File;

public class FileShow : IApplicationCommand
{
    private readonly IFileRenderer _renderer;

    public FileShow(string path, IFileRenderer renderer)
    {
        Path = path;
        _renderer = renderer;
    }

    private string Path { get; }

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
        PathResolutionResult result = resolver.ResolveFile(root, context.CurrentLocalPath, Path);
        var success = (PathResolutionResult.Success)result;

        string content = fileSystem.ReadAllText(success.Path.Value);
        string rendered = _renderer.Render(content);
        context.Output.WriteLine(rendered);
    }
}