using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Connection;

public sealed class ConnectCommand : IApplicationCommand
{
    private readonly AbsolutePath _rootPath;
    private readonly IFileSystem _fileSystem;

    public ConnectCommand(AbsolutePath rootPath, IFileSystem fileSystem)
    {
        _rootPath = rootPath;
        _fileSystem = fileSystem;
    }

    public CommandExecutionResult Execute(SessionContext context)
    {
        if (!_fileSystem.DirectoryExists(_rootPath.Value))
            return new CommandExecutionResult.Failure();

        context.Connect(_fileSystem, _rootPath);

        return new CommandExecutionResult.Success();
    }
}