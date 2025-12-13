using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Connection;

public class DisconnectCommand : IApplicationCommand
{
    public void Execute(SessionContext context)
    {
        context.Disconnect();
        context.Output.WriteLine("Disconnected");
    }
}
