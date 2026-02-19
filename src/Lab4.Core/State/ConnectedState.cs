using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Connection;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.State;

public sealed class ConnectedState : IApplicationState
{
    public CommandExecutionResult Execute(IApplicationCommand command, SessionContext context, Action<IApplicationState> changeState)
    {
        if (command is not DisconnectCommand) return command.Execute(context);
        CommandExecutionResult result = command.Execute(context);

        if (result is CommandExecutionResult.Success)
            changeState(new DisconnectedState());

        return result;
    }
}