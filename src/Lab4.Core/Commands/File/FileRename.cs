using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.File;

public class FileRename : IApplicationCommand
{
    public FileRename(string path, string name)
    {
        Path = path;
        Name = name;
    }

    private string Path { get; }

    private string Name { get; }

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

        if (result is not PathResolutionResult.Success success || !fileSystem.FileExists(success.Path.Value))
        {
            context.Output.WriteLine("File does not exist");
            return;
        }

        fileSystem.RenameFile(success.Path.Value, Name);
    }
}
