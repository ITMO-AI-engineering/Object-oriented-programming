namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Application;

public interface IApplicationCommand
{
    void Execute(SessionContext context);
}
