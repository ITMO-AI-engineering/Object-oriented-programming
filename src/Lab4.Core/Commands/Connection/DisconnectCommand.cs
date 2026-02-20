using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Connection;

public sealed class DisconnectCommand : IApplicationCommand
{
    public CommandExecutionResult Execute(SessionContext context)
    {
        if (!context.IsConnected)
            return new CommandExecutionResult.Failure();

        context.Disconnect();
        return new CommandExecutionResult.Success();
    }
}