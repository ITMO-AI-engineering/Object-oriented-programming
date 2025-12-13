using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Connection;

public class ConnectCommand : IApplicationCommand
{
    public ConnectCommand(string address)
    {
        Address = address;
    }

    private string Address { get; }

    public void Execute(SessionContext context)
    {
        var fileSystem = new LocalFileSystem();

        var pathResult = AbsolutePathResult.TryCreate(Address);

        var pathSuccess = (AbsolutePathResult.Success)pathResult;

        AbsolutePath root = pathSuccess.Path;

        context.Connect(fileSystem, root);

        context.Output.WriteLine($"Connected to {root.Value}");
    }
}
