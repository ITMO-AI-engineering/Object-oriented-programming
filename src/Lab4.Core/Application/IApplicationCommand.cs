namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Application;

public interface IApplicationCommand
{
    CommandExecutionResult Execute(SessionContext context);
}