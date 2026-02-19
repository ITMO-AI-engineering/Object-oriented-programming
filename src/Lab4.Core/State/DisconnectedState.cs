using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Connection;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.State;

public sealed class DisconnectedState : IApplicationState
{
    public CommandExecutionResult Execute(IApplicationCommand command, SessionContext context, Action<IApplicationState> changeState)
    {
        if (command is not ConnectCommand) return new CommandExecutionResult.Failure();
        CommandExecutionResult result = command.Execute(context);

        if (result is CommandExecutionResult.Success)
            changeState(new ConnectedState());

        return result;
    }
}