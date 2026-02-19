using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Connection;

public class ConnectCommand : IApplicationCommand
{
    private readonly string _address;
    private readonly string _mode;
    private readonly IFileSystemFactoryProvider _provider;

    public ConnectCommand(string address, string mode, IFileSystemFactoryProvider provider)
    {
        _address = address;
        _mode = mode;
        _provider = provider;
    }

    public virtual CommandExecutionResult Execute(SessionContext context)
    {
        AbsolutePathResult pathResult = AbsolutePath.TryCreate(_address);

        if (pathResult is not AbsolutePathResult.Success success)
            return new CommandExecutionResult.Failure();

        IFileSystem fileSystem = _provider.Create(_mode, success.Path.Value);

        if (!fileSystem.DirectoryExists(success.Path.Value))
            return new CommandExecutionResult.Failure();

        context.Connect(fileSystem, success.Path);

        return new CommandExecutionResult.Success();
    }
}