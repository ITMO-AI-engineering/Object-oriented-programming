using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.File;

public class FileRenameCommand : IApplicationCommand
{
    public FileRenameCommand(string path, string name)
    {
        Path = path;
        Name = name;
    }

    private string Path { get; }

    private string Name { get; }

    public void Execute(SessionContext context)
    {
        IFileSystem fileSystem = context.FileSystem ?? new LocalFileSystem();
        AbsolutePath connectionRoot = context.ConnectionRoot ?? new AbsolutePath("/");

        var resolver = new PathResolver(fileSystem);
        PathResolutionResult result = resolver.ResolveFile(connectionRoot, context.CurrentLocalPath, Path);

        if (result is not PathResolutionResult.Success success)
        {
            context.Output.WriteLine("File does not exist");
            return;
        }

        if (!fileSystem.FileExists(success.Path.Value))
        {
            context.Output.WriteLine("File does not exist");
            return;
        }

        fileSystem.RenameFile(success.Path.Value, Name);
    }
}
