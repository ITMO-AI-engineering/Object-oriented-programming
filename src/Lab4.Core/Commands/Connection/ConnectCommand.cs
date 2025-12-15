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
        AbsolutePathResult pathResult = AbsolutePath.TryCreate(Address);

        if (pathResult is not AbsolutePathResult.Success success)
        {
            context.Output.WriteLine("Invalid root path");
            return;
        }

        AbsolutePath root = success.Path;
        var fileSystem = new LocalFileSystem();

        context.Connect(fileSystem, root);
        context.Output.WriteLine($"Connected to {root.Value}");
    }
}