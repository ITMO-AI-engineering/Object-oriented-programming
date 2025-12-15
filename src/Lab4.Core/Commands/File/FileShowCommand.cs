using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Rendering;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.File;

public class FileShowCommand : IApplicationCommand
{
    private readonly IFileRenderer _renderer;

    public FileShowCommand(string path, IFileRenderer renderer)
    {
        Path = path;
        _renderer = renderer;
    }

    private string Path { get; }

    public void Execute(SessionContext context)
    {
        IFileSystem fileSystem = context.FileSystem ?? new LocalFileSystem();
        AbsolutePath connectionRoot = context.ConnectionRoot ?? new AbsolutePath("/");

        var resolver = new PathResolver(fileSystem);
        PathResolutionResult result = resolver.ResolveFile(connectionRoot, context.CurrentLocalPath, Path);
        var success = (PathResolutionResult.Success)result;

        string content = fileSystem.ReadAllText(success.Path.Value);
        string rendered = _renderer.Render(content);
        context.Output.WriteLine(rendered);
    }
}