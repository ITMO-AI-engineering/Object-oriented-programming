using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.State;

public interface IApplicationState
{
    CommandExecutionResult Execute(
        IApplicationCommand command,
        SessionContext context,
        Action<IApplicationState> changeState);
}